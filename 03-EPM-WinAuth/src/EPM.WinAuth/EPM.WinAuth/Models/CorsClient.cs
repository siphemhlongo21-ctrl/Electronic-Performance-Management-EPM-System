using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data.SqlClient;
using System.Threading.Tasks;

namespace EPM.WinAuth.Models
{
  public class CorsClient
  {
    private readonly string _connectionString;
    public CorsClient()
    {
      _connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["EPMConnection"].ConnectionString;
    }
    public List<Client> GetAllAllowedClients()
    {
      var clients = new List<Client>();
      using(var connection = new SqlConnection(_connectionString))
      {
        var query = "SELECT ClientId, AllowedOrigin FROM Client WHERE Active = 1;";
        var command = new SqlCommand(query, connection);
        try
        {
          connection.Open();
          var reader = command.ExecuteReader();
          while (reader.Read())
          {

            var id = reader["ClientId"].ToString();
            var client = new Client
            {
              ClientId = reader["ClientId"].ToString(),
              AllowedOrigin = reader["AllowedOrigin"].ToString()
            };
            clients.Add(client);
          }
          connection.Close();
        }
        catch (Exception)
        {
          //Mute exception for now
        }
      }
      return clients;

    }

  }
}