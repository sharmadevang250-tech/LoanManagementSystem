using System;
using Microsoft.Xrm.Sdk;

namespace LoanPlugins
{
    public class CalculateTotalPayable : IPlugin
    {
        public void Execute(IServiceProvider serviceProvider)
        {
            ITracingService tracingService =
                (ITracingService)serviceProvider.GetService(typeof(ITracingService));

            IPluginExecutionContext context =
                (IPluginExecutionContext)serviceProvider.GetService(typeof(IPluginExecutionContext));

            if (context.InputParameters.Contains("Target") &&
                context.InputParameters["Target"] is Entity)
            {
                Entity entity = (Entity)context.InputParameters["Target"];

                if (entity.LogicalName != "devang01_loanapplication")
                    return;

                try
                {
                    decimal emiAmount = 0;
                    int tenure = 0;

                    // EMI Amount
                    if (entity.Contains("devang01_emiamount"))
                    {
                        emiAmount = ((Money)entity["devang01_emiamount"]).Value;
                    }

                    // Tenure Months
                    if (entity.Contains("devang01_tenuremonths"))
                    {
                        tenure = (int)entity["devang01_tenuremonths"];
                    }

                    if (emiAmount > 0 && tenure > 0)
                    {
                        decimal totalPayable = emiAmount * tenure;

                        entity["devang01_totalinterestpayble"] =
                            new Money(totalPayable);

                        tracingService.Trace(
                            $"EMI={emiAmount}, Tenure={tenure}, Total={totalPayable}");
                    }
                }
                catch (Exception ex)
                {
                    throw new InvalidPluginExecutionException(
                        "Error in Total Payable Plugin: " + ex.Message);
                }
            }
        }
    }
}