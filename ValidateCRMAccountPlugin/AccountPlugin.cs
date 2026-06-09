using System;
using Microsoft.Xrm.Sdk;

namespace ValidateCRMAccountPlugin
{
    public class AccountPlugin: IPlugin
    {
        public void Execute(IServiceProvider serviceProvider)
        {
            // Get context
            IPluginExecutionContext context = (IPluginExecutionContext)serviceProvider.GetService(typeof(IPluginExecutionContext));
        
            // Get  tracing
            ITracingService tracingService = (ITracingService)serviceProvider.GetService(typeof(ITracingService));

            tracingService.Trace("AccountPlugin started.");

            // Check if Target exists
            if (context.InputParameters.Contains("Target") && context.InputParameters["Target"] is Entity)
            {
                Entity entity = (Entity)context.InputParameters["Target"];

                // Make sure it is Account entity
                if (entity.LogicalName == "account")
                {
                    tracingService.Trace("Processing account entity.");

                    // 1. VALIDATION: Name must NOT be empty
                    if (!entity.Contains("name") || entity["name"] == null)
                    {
                        throw new InvalidPluginExecutionException("Account Name is required.");
                    }

                    // 2. AUTO-FILL FIELD
                    entity["description"] = "Created via Plugin";

                    tracingService.Trace("Description field updated.");
                }
            }

            tracingService.Trace("AccountPlugin finished.");
        }
    }
}
