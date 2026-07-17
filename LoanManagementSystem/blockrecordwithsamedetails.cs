using Microsoft.Xrm.Sdk;
using Microsoft.Xrm.Sdk.Query;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LoanManagementSystem
{
    public class blockrecordwithsamedetails : IPlugin
    {
        public void Execute(IServiceProvider serviceProvider)
        {
            IPluginExecutionContext context = (
                IPluginExecutionContext)serviceProvider.GetService(typeof(IPluginExecutionContext));

            ITracingService tracingService = 
                (ITracingService)serviceProvider.GetService(typeof(ITracingService));

            IOrganizationServiceFactory serviceFactory = (
                IOrganizationServiceFactory)serviceProvider.GetService(typeof(IOrganizationServiceFactory));

            IOrganizationService service =
                serviceFactory.CreateOrganizationService(context.UserId);

            if (context.InputParameters.Contains("Target") && context.InputParameters["Target"]is Entity entity)
            {
                try
                {
                    EntityReference applicantRef = entity.GetAttributeValue<EntityReference>("devang01_applicant");
                    string email = entity.GetAttributeValue<string>("devang01_email");

                    if (applicantRef == null || string.IsNullOrWhiteSpace(email))
                    {
                        throw new InvalidPluginExecutionException("Applicant and Email are required.");
                    }


                    QueryExpression query = new QueryExpression("devang01_loanapplication");
                    query.ColumnSet = new ColumnSet("devang01_applicant", "devang01_email");
                    query.Criteria.AddCondition("devang01_applicant", ConditionOperator.Equal, applicantRef.Id);
                    query.Criteria.AddCondition("devang01_email", ConditionOperator.Equal, email);

                    EntityCollection results = service.RetrieveMultiple(query);


                    if (results.Entities.Count > 0)
                    {
                        throw new InvalidPluginExecutionException(
                            $"Duplicate loan application detected for applicant {applicantRef.Name} with email {email}."
                        );
                    }

                }
                catch (Exception ex)
                {
                    tracingService.Trace("DuplicateLoanPreventionPlugin Error: {0}", ex.ToString());
                    throw;


                }
            }
        }
    }
}
