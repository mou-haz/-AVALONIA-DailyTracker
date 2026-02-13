using System;
using System.Collections.Generic;
using Android.App;
using Android.Content;
using Android.Content.PM;
using Android.Hardware.Biometrics;
using Android.OS;
using AndroidX.Core.Content;
using Avalonia.Android;
using DailyTracker.Base.Domain.Common.Extensions;
using DailyTracker.Services;
using Java.Lang;

namespace DailyTracker;

[Activity(
    Label = "DailyTracker",
    Theme = "@style/MyTheme.NoActionBar",
    Icon = "@drawable/icon",
    Exported = true,
    MainLauncher = true,
    LaunchMode = LaunchMode.SingleTask,
    ConfigurationChanges = ConfigChanges.Orientation | ConfigChanges.ScreenSize | ConfigChanges.UiMode |
                           ConfigChanges.Keyboard | ConfigChanges.KeyboardHidden | ConfigChanges.Navigation)]
[IntentFilter([Intent.ActionView],
    Categories = new[] { Intent.CategoryDefault, Intent.CategoryBrowsable },
    DataScheme = "com.dailytrackerapp")]
public class MainActivity : AvaloniaMainActivity
{
    protected override void OnNewIntent(Intent? intent)
    {
        base.OnNewIntent(intent);

        var code = intent?.Data?.GetQueryParameter("code");
        if (code is not null)
        {
            AndroidDriveAuthHelper.OnAuthResponseReceived(code);
        }
    }

    protected override void OnDestroy()
    {
        base.OnDestroy();
    }

    protected override void OnResume()
    {
        //PromptBiometricAndRestore();
        base.OnResume();
    }
    
    private void PromptBiometricAndRestore()
    {
        try
        {
            var prompt = new BiometricPrompt.Builder(this);
            prompt.SetTitle("Unlock App")
                .SetSubtitle("Unlock App");

            prompt
                .Build()
                .Authenticate(new CancellationSignal(), ContextCompat.GetMainExecutor(this), new DefaultAuthCallback());
        }
        catch (System.Exception ex)
        {
            Console.WriteLine($"Biometric authentication failed: {ex.Message}\n{ex.GetExceptionDescription()}");
        }
    }
}

public sealed record NavState(object currentArg, IList<Type> pageHistory);

public sealed class DefaultAuthCallback() : BiometricPrompt.AuthenticationCallback
{
    public override async void OnAuthenticationSucceeded(BiometricPrompt.AuthenticationResult? result)
    {
        base.OnAuthenticationSucceeded(result);
    }

    public override void OnAuthenticationError(BiometricErrorCode errorCode, ICharSequence? errString)
    {
        base.OnAuthenticationError(errorCode, errString);
        System.Environment.Exit(0);
    }

    public override void OnAuthenticationFailed()
    {
        base.OnAuthenticationFailed();
        System.Environment.Exit(0);
    }
}