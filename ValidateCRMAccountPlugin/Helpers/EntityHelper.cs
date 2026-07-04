using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Microsoft.Xrm.Sdk;
using ValidateCRMAccountPlugin.Constants;
using ValidateCRMAccountPlugin.Models;

namespace ValidateCRMAccountPlugin.Helpers
{
    public class EntityHelper
    {
        public static AccountModel ToAccountModel(Entity entity)
        {
            AccountModel model = new AccountModel();

            if(entity.Contains(AccountFields.Name))
                model.Name = entity[AccountFields.Name].ToString();

            if(entity.Contains(AccountFields.Description))
                model.Description = entity[AccountFields.Description].ToString();

            return model;
        }

        public static void UpdateEntity(Entity entity, AccountModel model)
        {
            entity[AccountFields.Description] = model.Description;
        }

        // You can add more helper methods here as needed
    }
}
