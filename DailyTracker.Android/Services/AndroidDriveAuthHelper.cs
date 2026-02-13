using System.Threading;
using System.Threading.Tasks;
using Android.Content;
using Android.Net;
using DailyTracker.Core.Services.CloudBackup.DriveAuth;

namespace DailyTracker.Services;

public sealed class AndroidDriveAuthHelper(Context context) : IDriveAuthCodeProvider
{
    private static TaskCompletionSource<string?>? _tcs;

    public Task<string?> GetAuthCode(string authorizationUrl, string state, CancellationToken cancellationToken)
    {
        _tcs = new TaskCompletionSource<string?>();

        var intent = new Intent(Intent.ActionView, Uri.Parse(authorizationUrl));
        intent.AddFlags(ActivityFlags.NewTask);

        try
        {
            context.StartActivity(intent);
        }
        catch (ActivityNotFoundException)
        {
            context.StartActivity(intent);
        }

        return _tcs.Task;
    }

    internal static void OnAuthResponseReceived(string result)
    {
        _tcs?.SetResult(result);
        _tcs = null;
    }
}