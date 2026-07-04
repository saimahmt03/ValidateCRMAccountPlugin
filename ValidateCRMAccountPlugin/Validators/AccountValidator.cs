using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Microsoft.Xrm.Sdk;
using ValidateCRMAccountPlugin.Models;


namespace ValidateCRMAccountPlugin.Validators
{
    public class AccountValidator
    {
        public void Validate(AccountModel account)
        {
            // Validate the account.Name property to ensure it is not null or empty.
            if (string.IsNullOrWhiteSpace(account.Name))
            {
                throw new InvalidPluginExecutionException("Account name cannot be empty.");
            }

            // You can add more validation logic here as needed, for example: the Description field.
        }
    }
}
