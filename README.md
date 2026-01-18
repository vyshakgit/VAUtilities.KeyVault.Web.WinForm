# VAUtilitiesKeyVault

A shared cryptography utility library that supports **both .NET Framework (4.8)** and **modern .NET (net8.0+)** applications.

This library provides **hybrid encryption** using:

- Local **RSA public keys** (embedded) for encryption  
- **Azure Key Vault** for secure RSA private key operations during decryption  
- **Automatic authentication selection**:
  - **Managed Identity** when running in Azure App Service
  - **Certificate-based Service Principal** for on-prem / WinForms apps

This allows the same library to be reused safely across **WinForms, ASP.NET Core, Web APIs, and Azure-hosted applications**.

---

## Target Frameworks

- `net48`
- `net8.0`

The correct implementation is selected automatically at runtime.

---

## Features

- Hybrid encryption (RSA + AES)
- Embedded RSA public keys (no Key Vault access required for encryption)
- Secure decryption via Azure Key Vault
- Automatic authentication selection:
  - Managed Identity (Azure App Service)
  - Certificate-based authentication (Windows / WinForms)
- Single NuGet package for all application types
- No hard dependency on `app.config` in modern .NET

---

## Encryption & Decryption Flow

### Encrypt
1. Generates a random AES-256 key  
2. Encrypts data locally using AES  
3. Encrypts the AES key using an embedded RSA public key  
4. Returns a binary payload  

### Decrypt
1. Uses Azure Key Vault RSA private key to decrypt the AES key  
2. Decrypts the payload locally using AES  
3. Authentication is handled automatically  

---

## Public API

### Encrypt


byte[] encrypted = HybridEncryptor.Encrypt(byte[] plainData);

### Decrypt
byte[] decrypted = HybridDecryptor.Decrypt(
    encryptedPayload,
    keyVaultUrl
);

--

## Configuration
Required (All Applications)

Azure Key Vault with RSA keys

## Embedded Public Keys

va-primary-public.pem

va-secondary-public.pem

## Key Vault Keys

Default key names:

va-encryption-key-primary

va-encryption-key-secondary

These can be overridden when calling Decrypt.

## Authentication Behavior
Azure App Service (Recommended)

Uses Managed Identity.

No secrets, certificates, or credentials required in code

## Requirements:

Enable System Assigned Managed Identity

Grant Key Vault role:

Key Vault Crypto User

## Windows / WinForms (.NET 4.8)

Uses certificate-based authentication.



### Required settings (in app.config): 
<appSettings>
  <add key="VA_KV_TenantId" value="..." />
  <add key="VA_KV_ClientId" value="..." />
  <add key="VA_KV_CertThumbprint" value="..." />
  <add key="VA_KV_VaultUrl" value="https://your-vault.vault.azure.net/" />
</appSettings>

## Certificate Requirements
```
Installed in LocalMachine -> My

Contains a private key

Registered in Azure AD App Registration
```
## Key Slot Control (Optional)

### Control which RSA key is active:
<add key="VA_KV_ActiveSlot" value="Primary" />

```
Valid values:

Primary 

Secondary

This enables controlled key rotation.
```

## Environment Variable Support

In Azure App Service, configuration is read automatically from environment variables.

```
Examples:

VA_KV_VaultUrl

VA_KV_ActiveSlot

No app.config is required for modern .NET applications.
```

## Security Notes

```
Private keys never leave Azure Key Vault

Public keys are safe to embed

Managed Identity avoids secrets entirely

Certificate authentication is isolated to on-prem applications only
```
## Common Pitfalls

```
Do not configure certificate settings in Azure App Service

Do not install certificates on App Service

Ensure the Key Vault role is Key Vault Crypto User

Ensure the correct Key Vault URL is configured
```
