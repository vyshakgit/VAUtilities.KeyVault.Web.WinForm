using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Text;
using VAUtilitiesKeyVault;

namespace VAUtilitiesWebTest.Pages
{
    public class IndexModel : PageModel
    {
        private readonly ILogger<IndexModel> _logger;
        private readonly IConfiguration _config;

        public IndexModel(ILogger<IndexModel> logger, IConfiguration config)
        {
            _logger = logger;
            _config = config;
        }

        [BindProperty]
        public string PlainText { get; set; }

        public string EncryptedText { get; set; }
        public string DecryptedText { get; set; }
        public string ErrorMessage { get; set; }

        public void OnGet()
        {
        }

        public void OnPost()
        {
            try
            {
                string vaultUrl = _config["VA_KV_VaultUrl"];

                if (string.IsNullOrWhiteSpace(vaultUrl))
                    throw new InvalidOperationException("VA_KV_VaultUrl is not configured");

                // 1. Input
                byte[] inputBytes = Encoding.UTF8.GetBytes(PlainText);

                // 2. Encrypt (local RSA public key)
                byte[] encrypted = HybridEncryptor.Encrypt(inputBytes);
                EncryptedText = Convert.ToBase64String(encrypted);

                // 3. Decrypt (Key Vault via Managed Identity)
                byte[] decrypted = HybridDecryptor.Decrypt(encrypted, vaultUrl);
                DecryptedText = Encoding.UTF8.GetString(decrypted);
            }
            catch (Exception ex)
            {
                ErrorMessage = ex.Message;
                Console.WriteLine(ex); // shows in App Service logs
            }
        }
    }
}
