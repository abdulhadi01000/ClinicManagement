using System.Configuration;

namespace SimpleClinic.DataAccess
{
    internal static class ConnectionConfig
    {
        public static string ConnectionString { get; } =
            ConfigurationManager.ConnectionStrings["ClinicDbConnection"]?.ConnectionString ??
            throw new InvalidOperationException("Connection string 'ClinicDbConnection' was not found in App.config.");
    }
}
