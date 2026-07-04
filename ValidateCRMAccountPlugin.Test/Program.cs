using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using ValidateCRMAccountPlugin.Models;
using ValidateCRMAccountPlugin.Services;
using ValidateCRMAccountPlugin.Test.Fakes;

namespace ValidateCRMAccountPlugin.Test
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("===== Account Plugin Test =====");
            Console.WriteLine();

            // Arrange
            AccountModel account = new AccountModel();
            account.Name = "OpenAI";

            FakeTracingService tracingService = new FakeTracingService();

            AccountService service = new AccountService();

            try
            {
                // Act
                service.Process(account, tracingService);

                // Assert
                Console.WriteLine();
                Console.WriteLine("Processing completed successfully.");
                Console.WriteLine("Name: " + account.Name);
                Console.WriteLine("Description: " + account.Description);
            }
            catch (Exception ex)
            {
                Console.WriteLine();
                Console.WriteLine("ERROR:");
                Console.WriteLine(ex.Message);
            }

            Console.WriteLine();
            Console.WriteLine("Press any key to exit...");
            Console.ReadKey();
        }
    }
}
