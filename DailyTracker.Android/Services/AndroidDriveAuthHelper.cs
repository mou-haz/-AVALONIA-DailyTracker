using System.Threading;
using System.Threading.Tasks;
using Android.Content;
using Android.Net;
using DailyTracker.Base.Application.Services.Credentials;
using DailyTracker.Base.Application.Services.Launcher;
using DailyTracker.Core.Services.CloudBackup.DriveAuth;

namespace DailyTracker.Services;

public sealed class AndroidDriveAuthHelper(Context context, IUriLauncher uriLauncher, ICredentialService credentialService)
    : DriveAuthKeyHelper(uriLauncher, credentialService)
{
    private static TaskCompletionSource<string>? _tcs;

    protected override string GetClientId() =>
        "395922576535-n0p8c34i112v9rgcj5scvvii5q8scoqr.apps.googleusercontent.com";

    protected override string GetRedirectUri() => "com.dailytrackerapp://";

    protected override Task<string?> GetAuthCode(string authorizationUrl, string state, CancellationToken cancellationToken)
    {
        _tcs = new TaskCompletionSource<string>();

        var intent = new Intent(Intent.ActionView, Uri.Parse(authorizationUrl));
        intent.AddFlags(ActivityFlags.NewTask);

        try
        {
            //intent.SetPackage("com.android.chrome");
            context.StartActivity(intent);
        }
        catch (ActivityNotFoundException)
        {
            //intent.SetPackage(null);
            context.StartActivity(intent);
        }

        //intent.LaunchUrl(context, Android.Net.Uri.Parse(authorizationUrl));

        return _tcs.Task;
    }

    internal static void OnAuthResponseReceived(string result)
    {
        _tcs?.SetResult(result);
        _tcs = null;
    }
}