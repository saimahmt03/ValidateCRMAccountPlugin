using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Microsoft.Xrm.Sdk;

namespace ValidateCRMAccountPlugin.Test.Fakes
{
    public class FakeTracingService : ITracingService
    {
        public void Trace(string format, params object[] args)
        {
            if (args != null && args.Length > 0)
            {
                Console.WriteLine(format, args);
            }
            else
            {
                Console.WriteLine(format);
            }
        }
    }
}
