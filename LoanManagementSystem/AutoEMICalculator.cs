using System;
using Microsoft.Xrm.Sdk;

namespace LoanManagementSystem
{
    public class EMICalculatorPlugin : IPlugin
    {
        public void Execute(IServiceProvider serviceProvider)
        {
            // Get context
            IPluginExecutionContext context = (IPluginExecutionContext)serviceProvider.GetService(typeof(IPluginExecutionContext));

            // Get tracing service for debugging
            ITracingService tracingService = (ITracingService)serviceProvider.GetService(typeof(ITracingService));
            tracingService.Trace("EMICalculatorPlugin: Start");

            // Check if Target is present
            if (context.InputParameters.Contains("Target") && context.InputParameters["Target"] is Entity)
            {
                Entity entity = (Entity)context.InputParameters["Target"];

                // Check if entity is Loan Application
                if (entity.LogicalName != "devang01_loanapplication")
                    return;

                try
                {
                    // Check if all 3 required fields are present
                    if (entity.Contains("devang01_loanammount") &&
                        entity.Contains("devang01_interestrate") &&
                        entity.Contains("devang01_tenuremonths"))
                    {
                        // Get values safely
                        Money loanAmount = entity.GetAttributeValue<Money>("devang01_loanammount");
                        decimal interestRate = entity.GetAttributeValue<decimal>("devang01_interestrate");
                        int tenure = entity.GetAttributeValue<int>("devang01_tenuremonths");

                        tracingService.Trace($"Values: Loan={loanAmount?.Value}, Rate={interestRate}, Tenure={tenure}");

                        // Validate values
                        if (loanAmount != null && loanAmount.Value > 0 && interestRate > 0 && tenure > 0)
                        {
                            // EMI Formula: P * r * (1+r)^n / ((1+r)^n - 1)
                            decimal P = loanAmount.Value;
                            decimal r = interestRate / (12 * 100); // Monthly interest rate
                            int n = tenure; // Tenure in months

                            double numerator = (double)(P * r * (decimal)Math.Pow((double)(1 + r), n));
                            double denominator = Math.Pow((double)(1 + r), n) - 1;
                            decimal emi = (decimal)(numerator / denominator);

                            decimal totalAmount = emi * n;
                            decimal totalInterest = totalAmount - P;

                            // Set EMI Amount
                            entity["devang01_emiamount"] = new Money(Math.Round(emi, 2));

                            // 👇 YAHAN TOTAL INTEREST KA SAHI LOGICAL NAME DAAL 👇
                            // Power Apps me jaake "Total Interest Payable" field ka Name check kar
                            entity["devang01_totalinterestpayable"] = new Money(Math.Round(totalInterest, 2));

                            tracingService.Trace($"SUCCESS: EMI={emi}, TotalInterest={totalInterest}");
                        }
                        else
                        {
                            tracingService.Trace("EMI Not Calculated: Invalid values or zero");
                        }
                    }
                    else
                    {
                        tracingService.Trace("EMI Not Calculated: Missing required fields");
                    }
                }
                catch (Exception ex)
                {
                    tracingService.Trace($"EXCEPTION: {ex}");
                    throw new InvalidPluginExecutionException($"EMI Error: {ex.Message}");
                }
            }
            tracingService.Trace("EMICalculatorPlugin: End");
        }
    }
}