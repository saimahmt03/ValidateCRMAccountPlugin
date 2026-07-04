using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Microsoft.Xrm.Sdk;
using ValidateCRMAccountPlugin.Models;
using ValidateCRMAccountPlugin.Validators;

namespace ValidateCRMAccountPlugin.Services
{
    public class AccountService
    {
        // Declare a private readonly field for the AccountValidator instance.
        private readonly AccountValidator validator = new AccountValidator();

        // You can add more declaration and methods here to handle other business logic.

        public void Process(AccountModel account, ITracingService trace)
        {
            trace.Trace("Business Logic Started");

            validator.Validate(account);

            account.Description = "Created via Plugin";

            trace.Trace("Business Logic Finished");

            // You can add additional business logic here, such as saving the account to the database or performing other operations.
        }
    }
}
