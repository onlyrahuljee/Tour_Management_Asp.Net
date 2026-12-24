using Microsoft.Extensions.Configuration;

namespace Tour_Management
{
    /// <summary>
    /// Reads the "dbconnection" connection string (web.config connectionStrings in the Web Forms application)
    /// from appsettings.json through IConfiguration.
    /// </summary>
    public static class Database
    {
        public static string GetConnectionString(IConfiguration configuration)
        {
            var connectionString = configuration.GetConnectionString("dbconnection");
            if (string.IsNullOrWhiteSpace(connectionString))
            {
                throw new InvalidOperationException("The connection string 'dbconnection' is not set in the configuration.");
            }

            return connectionString;
        }
    }
}
