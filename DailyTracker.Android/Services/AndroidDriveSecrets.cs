using DailyTracker.Core.Services.CloudBackup.DriveAuth;

namespace DailyTracker.Services;

public sealed class AndroidDriveSecrets : IDriveSecretsProvider
{
    public string ClientId =>
        "395922576535-n0p8c34i112v9rgcj5scvvii5q8scoqr.apps.googleusercontent.com";
    public string ClientSecret => string.Empty;
    public string RedirectUri  => "com.dailytrackerapp://";
}