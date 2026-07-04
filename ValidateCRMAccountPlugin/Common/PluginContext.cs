using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Microsoft.Xrm.Sdk;

namespace ValidateCRMAccountPlugin.Common
{
    public class PluginContext
    {
        // Declare IPluginExecutionContext and ITracingService properties to hold the execution context and tracing service instances.
        public IPluginExecutionContext ExecutionContext { get; private set; }

        public ITracingService TracingService { get; private set; }

        // You can declare more services here as needed, for example: IOrganizationService, IOrganizationServiceFactory, etc.

        public PluginContext(IServiceProvider provider)
        {
            ExecutionContext = (IPluginExecutionContext)provider.GetService(typeof(IPluginExecutionContext));

            TracingService = (ITracingService)provider.GetService(typeof(ITracingService));

            // You can initialize more services here as needed, for example: IOrganizationService, IOrganizationServiceFactory, etc.
        }
    }
}
