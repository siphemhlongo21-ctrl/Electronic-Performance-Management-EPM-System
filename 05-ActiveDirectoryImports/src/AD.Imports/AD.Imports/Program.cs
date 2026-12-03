using System;
using System.Linq;
using System.Collections.Generic;
using NLog;

namespace AD.Imports
{
    public class Program
    {
        public static void Main(string[] args)
        {
            ILogger logger = LogManager.GetCurrentClassLogger();
            var data = new Data();
            try
            {
                List<ActiveDirectoryUser> users = data.GetActiveDirectoryUsers();
                int iterations = data.GetNumberOfIterations(users.Count);
                logger.Info($"Retreived {users} from Active Directory.");
                int recordsImported = 0;
                logger.Info($"Importing users to Payspace extract.");
                for (int i = 0; i < iterations; i++)
                {
                    List<ActiveDirectoryUser> usersToImport = users.OrderBy(u => u.UserName).Skip(recordsImported).Take(data.NumberOfRecordsPerImport).ToList();
                    recordsImported += data.NumberOfRecordsPerImport;
                    logger.Info($"Importing batch number: {i + 1}");
                    data.ImportADInformation(usersToImport);                    
                }
                logger.Info($"Completed importing {users.Count} users to Payspace extract.");
            }
            catch (Exception ex)
            {
                logger.Error(ex, $"An error occured.");
            }
        }
    }
}