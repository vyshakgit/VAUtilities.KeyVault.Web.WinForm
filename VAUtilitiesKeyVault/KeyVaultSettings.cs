using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VAUtilitiesKeyVault
{
    internal static class KeyVaultSettings
    {
        public static string? Get(string key)
        {
            // Azure App Service / environment variables
            var value = Environment.GetEnvironmentVariable(key);
            if (!string.IsNullOrWhiteSpace(value))
                return value;

            #if NETFRAMEWORK
            // .NET Framework fallback (WinForms / app.config)
            return ConfigurationManager.AppSettings[key];
            #else
                // .NET 6+ has NO app.config
                return null;
            #endif
        }
    }
}
