using System;
using Microsoft.Xrm.Sdk;
using Microsoft.Xrm.Sdk.Query;

public class AutoLoanNumberPlugin : IPlugin
{
    public void Execute(IServiceProvider serviceProvider)
    {
        // Context
        IPluginExecutionContext context =
            (IPluginExecutionContext)serviceProvider.GetService(typeof(IPluginExecutionContext));

        if (context.MessageName != "Create" || !context.InputParameters.Contains("Target"))
            return;

        Entity entity = (Entity)context.InputParameters["Target"];

        if (entity.LogicalName != "devang01_loanapplication")
            return;

        // Service
        IOrganizationServiceFactory factory =
            (IOrganizationServiceFactory)serviceProvider.GetService(typeof(IOrganizationServiceFactory));

        IOrganizationService service = factory.CreateOrganizationService(context.UserId);

        // Query
        QueryExpression query = new QueryExpression("devang01_loanapplication");
        query.ColumnSet = new ColumnSet("devang01_loannumber");

        EntityCollection results = service.RetrieveMultiple(query);

        int count = results.Entities.Count + 1;

        string loanNumber = "LN-" + count.ToString("D4");

        entity["devang01_loannumber"] = loanNumber;
    }
}