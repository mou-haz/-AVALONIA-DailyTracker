using System;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Android.Content;
using Android.Security.Keystore;
using DailyTracker.Base.Application.Services.CloudBackup;
using DailyTracker.Base.Application.Services.Credentials;
using Java.Security;
using Javax.Crypto;
using Javax.Crypto.Spec;

namespace DailyTracker.Services.CredentialManager
{
    internal sealed class CredentialService(Context context) : ICredentialService
    {
        private const string SharedPrefsFile = "DailyTrackerSecurePrefs";
        private const string KeystoreAlias = "DailyTrackerKey";

        // Generate or retrieve AES key from Android Keystore
        private IKey? GetOrCreateAesKey()
        {
            var keyStore = KeyStore.GetInstance("AndroidKeyStore");
            keyStore?.Load(null);

            if (keyStore?.ContainsAlias(KeystoreAlias) is true)
            {
                return keyStore?.GetKey(KeystoreAlias, null);
            }

            var keyGenerator = KeyGenerator.GetInstance(KeyProperties.KeyAlgorithmAes, "AndroidKeyStore");
            var keyGenSpec = new KeyGenParameterSpec.Builder(KeystoreAlias,
                KeyStorePurpose.Encrypt | KeyStorePurpose.Decrypt)
                .SetBlockModes(KeyProperties.BlockModeCbc)
                .SetEncryptionPaddings(KeyProperties.EncryptionPaddingPkcs7)
                .SetRandomizedEncryptionRequired(true)
                .Build();

            keyGenerator?.Init(keyGenSpec);
            return keyGenerator?.GenerateKey();
        }

        private (byte[] IV, byte[] EncryptedData) Encrypt(string plaintext)
        {
            var key = GetOrCreateAesKey();
            var cipher = Cipher.GetInstance("AES/CBC/PKCS7Padding");
            cipher.Init(CipherMode.EncryptMode, key);
            var iv = cipher.GetIV();
            var encrypted = cipher.DoFinal(Encoding.UTF8.GetBytes(plaintext));
            return (iv, encrypted);
        }

        private string Decrypt(byte[] iv, byte[] encryptedData)
        {
            var key = GetOrCreateAesKey();
            var cipher = Cipher.GetInstance("AES/CBC/PKCS7Padding");
            var ivSpec = new IvParameterSpec(iv);
            cipher.Init(CipherMode.DecryptMode, key, ivSpec);
            var decrypted = cipher.DoFinal(encryptedData);
            return Encoding.UTF8.GetString(decrypted);
        }

        private ISharedPreferences? GetPreferences() => context.GetSharedPreferences(SharedPrefsFile, FileCreationMode.Private);

        public async ValueTask<string> GetCredentialAsync(string key, CancellationToken cancellationToken)
        {
            return await Task.Run(() =>
            {
                var prefs = GetPreferences();
                var combined = prefs.GetString(key, null);
                if (string.IsNullOrEmpty(combined))
                    return string.Empty;

                var parts = combined.Split(':');
                if (parts.Length != 2)
                    return string.Empty;

                try
                {
                    var iv = Convert.FromBase64String(parts[0]);
                    var encrypted = Convert.FromBase64String(parts[1]);
                    return Decrypt(iv, encrypted);
                }
                catch
                {
                    return string.Empty; // failed to decrypt
                }
            }, cancellationToken);
        }

        public ValueTask SaveCredentialAsync(string key, string value, CancellationToken cancellationToken)
        {
            return new ValueTask(Task.Run(() =>
            {
                var prefs = GetPreferences();
                var editor = prefs.Edit();

                var (iv, encrypted) = Encrypt(value);
                var combined = $"{Convert.ToBase64String(iv)}:{Convert.ToBase64String(encrypted)}";

                editor.PutString(key, combined);
                editor.Apply();
            }, cancellationToken));
        }

        public async ValueTask DeleteCredentialAsync(string key, CancellationToken cancellationToken)
        {
            await Task.Run(() =>
            {
                var prefs = GetPreferences();
                var combined = prefs.Edit();

                try
                {
                    combined.Remove(key);
                }
                catch
                {
                    // failed to decrypt
                }
            }, cancellationToken);
        }
    }
}