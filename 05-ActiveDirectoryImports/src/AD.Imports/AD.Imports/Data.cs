using NLog;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.DirectoryServices;
using System.DirectoryServices.AccountManagement;
using System.Linq;
using System.Configuration;
namespace AD.Imports
{
    internal class Data
    {

        private readonly string _paySpaceExtractConnection;
        private readonly string _userName;
        private readonly string _password;
        private readonly string _domain;
        private readonly int _numberOfReocordsPerImport;
        private readonly ILogger _logger;
        public int NumberOfRecordsPerImport => _numberOfReocordsPerImport;

        public Data()
        {
            _logger = LogManager.GetCurrentClassLogger();
            _paySpaceExtractConnection = ConfigurationManager.ConnectionStrings["paySpaceExtract"].ConnectionString;
            _userName = ConfigurationManager.AppSettings["adUsername"];
            _password = ConfigurationManager.AppSettings["adPassword"];
            _domain = ConfigurationManager.AppSettings["domain"];
            _numberOfReocordsPerImport = int.Parse(ConfigurationManager.AppSettings["numberOfRecordsPerImport"]);
        }
        private string usernameAttr = "samAccountName";
        private string serviceNumberAttr = "EmployeeID";
        private string emailAttr = "mail";
        public List<ActiveDirectoryUser> GetActiveDirectoryUsers()
        {
            _logger.Info($"Retrieving users from AD.");

            var users = new List<ActiveDirectoryUser>();
            using (var context = new PrincipalContext(ContextType.Domain, _domain, _userName, _password))
            {
                using (var searcher = new PrincipalSearcher(new UserPrincipal(context)))
                {
                    var results = searcher.FindAll().ToList();

                    foreach (var result in results)
                    {
                        DirectoryEntry entry = result.GetUnderlyingObject() as DirectoryEntry;
                        if (!ValidData(entry)) continue;
                        var user = new ActiveDirectoryUser
                        {
                            ServiceNumber = entry.Properties[serviceNumberAttr].Value?.ToString(),
                            UserName = entry.Properties[usernameAttr].Value?.ToString(),
                            Email = entry.Properties[emailAttr].Value?.ToString()
                        };
                        users.Add(user);
                    }
                }
            }
            _logger.Info($"Retrieved {users.Count} user from AD.");
            return users;
        }
        private bool ValidData(DirectoryEntry entry)
        {
            if (entry == null
                || entry.Properties[serviceNumberAttr].Value == null
                            || entry.Properties[usernameAttr].Value == null
                            || entry.Properties[emailAttr].Value == null) return false;
            return true;
        }
        public int GetNumberOfIterations(int numberOfUsers)
        {
            if (numberOfUsers == 0) return 0;
            if (numberOfUsers < _numberOfReocordsPerImport) return 1;
            return numberOfUsers % _numberOfReocordsPerImport == 0
                ? numberOfUsers / _numberOfReocordsPerImport
                : numberOfUsers / _numberOfReocordsPerImport + 1;
        }


        public void ImportADInformation(List<ActiveDirectoryUser> users)
        {
            _logger.Info("Importing Users.");
            DataTable dt = ToDataTable(users);

            using (SqlConnection conn = new SqlConnection(_paySpaceExtractConnection))
            {
                using (SqlCommand command = new SqlCommand("", conn))
                {
                    try
                    {
                        string tempTable = "#tmpActiveDirectoryInformation";
                        conn.Open();

                        //Creating temp table on database
                        command.CommandText = $"CREATE TABLE {tempTable}(EmployeeNo VARCHAR(100), UserID VARCHAR(255), Email VARCHAR(80))";
                        command.ExecuteNonQuery();
                        //Bulk insert into temp table
                        using (SqlBulkCopy bulkcopy = new SqlBulkCopy(conn))
                        {
                            bulkcopy.BulkCopyTimeout = 660;
                            bulkcopy.DestinationTableName = tempTable;
                            bulkcopy.WriteToServer(dt);
                            bulkcopy.Close();
                        }
                        // Updating destination table, and dropping temp table
                        command.CommandTimeout = 300;
                        command.CommandText = $"UPDATE T SET UserID = Temp.UserID, Email = Temp.Email FROM UST_EMPLOYEEDETAILSOPERATIONAL T INNER JOIN {tempTable} Temp ON T.EmployeeNo = Temp.EmployeeNo COLLATE SQL_Latin1_General_CP1_CI_AS; DROP TABLE {tempTable};";
                        command.ExecuteNonQuery();
                    }
                    catch (Exception ex)
                    {
                        _logger.Error(ex, $"An error occured.");
                    }
                    finally
                    {
                        conn.Close();
                        dt.Dispose();
                    }
                }
            }
        }

        private DataTable ToDataTable(List<ActiveDirectoryUser> users)
        {
            var dt = new DataTable("ActiveDirectoryInformation");
            dt.Columns.Add(new DataColumn("EmployeeNo", Type.GetType("System.String")
                ));
            dt.Columns.Add(new DataColumn("UserID", Type.GetType("System.String")));
            dt.Columns.Add(new DataColumn("Email", Type.GetType("System.String")));
            foreach (var user in users)
            {
                DataRow row = dt.NewRow();
                row["EmployeeNo"] = user.ServiceNumber;
                row["UserID"] = user.UserName;
                row["Email"] = user.Email;
                dt.Rows.Add(row);
                _logger.Info($"Importing user {user.UserName} - {user.Email} - {user.ServiceNumber} to PaySpace.");
            }
            dt.AcceptChanges();
            return dt;
        }

    }
}
