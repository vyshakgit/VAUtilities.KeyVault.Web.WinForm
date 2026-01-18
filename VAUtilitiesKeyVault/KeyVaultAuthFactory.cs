using Azure.Core;
using Azure.Identity;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace VAUtilitiesKeyVault
{
    internal static class KeyVaultAuthFactory
    {
        public static TokenCredential CreateCredential()
        {
            // If running in Azure App Service: Managed Identity
            if (IsRunningInAzure())
            {
                return new DefaultAzureCredential(
    new DefaultAzureCredentialOptions
    {
        ExcludeVisualStudioCredential = true,
        ExcludeAzureCliCredential = true,
        ExcludeInteractiveBrowserCredential = true
    });
            }

            // Otherwise, Certificate-based Service Principal (WinForms)
            return CreateCertificateCredential();
        }

        private static bool IsRunningInAzure()
        {
            // Azure App Service sets these automatically
            return !string.IsNullOrEmpty(
                Environment.GetEnvironmentVariable("WEBSITE_INSTANCE_ID"));
        }

        private static TokenCredential CreateCertificateCredential()
        {
            //var tenantId = ConfigurationManager.AppSettings["VA_KV_TenantId"];
            //var clientId = ConfigurationManager.AppSettings["VA_KV_ClientId"];
            //var thumbprint = ConfigurationManager.AppSettings["VA_KV_CertThumbprint"];

            var tenantId = KeyVaultSettings.Get("VA_KV_TenantId");
            var clientId = KeyVaultSettings.Get("VA_KV_ClientId");
            var thumbprint = KeyVaultSettings.Get("VA_KV_CertThumbprint");

            if (string.IsNullOrEmpty(tenantId) ||
                string.IsNullOrEmpty(clientId) ||
                string.IsNullOrEmpty(thumbprint))
            {
                throw new InvalidOperationException(
                    "Certificate-based auth requires TenantId, ClientId, and CertThumbprint.");
            }

            var cert = FindCertificate(thumbprint);

            return new ClientCertificateCredential(
                tenantId,
                clientId,
                cert);
        }

        //private static string GetSetting(string key)
        //{
        //    // Azure App Service / Environment variables
        //    var value = Environment.GetEnvironmentVariable(key);
        //    if (!string.IsNullOrEmpty(value))
        //        return value;

        //    //.NET Framework fallback (WinForms only)
        //    #if NETFRAMEWORK
        //        return System.Configuration.ConfigurationManager.AppSettings[key];
        //    #else
        //        return null;
        //    #endif
        //}


        private static X509Certificate2 FindCertificate(string thumbprint)
        {
            using (var store = new X509Store(StoreName.My, StoreLocation.LocalMachine))
            {
                store.Open(OpenFlags.ReadOnly);

                var cert = store.Certificates
                    .Find(X509FindType.FindByThumbprint, thumbprint, false)
                    .OfType<X509Certificate2>()
                    .FirstOrDefault();

                if (cert == null)
                {
                    throw new InvalidOperationException(
                        $"Certificate with thumbprint {thumbprint} not found in LocalMachine/My");
                }

                return cert;
            }
        }
    }
}
