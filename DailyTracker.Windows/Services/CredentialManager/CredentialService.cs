using Windows.Security.Credentials;
using DailyTracker.Base.Application.Services.CloudBackup;
using System.Threading.Tasks;
using System;
using System.Threading;
using DailyTracker.Base.Application.Services.Credentials;

namespace DailyTracker.Services.CredentialManager;

/*
internal sealed class CredentialService : ICredentialService
{
    private const string ResourceName = "DailyTrackerApp";

    public async ValueTask<string> GetCredentialAsync(string key, CancellationToken cancellationToken)
    {
        return await Task.Run(() =>
        {
            var vault = new PasswordVault();
            try
            {
                var credential = vault.Retrieve(ResourceName, key);
                credential.RetrievePassword();
                return credential.Password;
            }
            catch (Exception)
            {
                // Not found or error
                return string.Empty;
            }
        }, cancellationToken);
    }

    public ValueTask SaveCredentialAsync(string key, string value, CancellationToken cancellationToken) => new(Task.Run(() =>
    {
        var vault = new PasswordVault();

        try
        {
            var existing = vault.Retrieve(ResourceName, key);
            vault.Remove(existing);
        }
        catch { /* Ignore if not found #1# }

        vault.Add(new PasswordCredential(ResourceName, key, value));
    }, cancellationToken));
}*/