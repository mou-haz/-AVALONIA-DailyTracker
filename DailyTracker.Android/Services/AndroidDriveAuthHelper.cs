using System;
using System.Buffers.Text;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Android.Content;
using DailyTracker.Base.Application.Services.Credentials;
using DailyTracker.Base.Application.Services.Launcher;
using DailyTracker.Core.Services.CloudBackup;
using DailyTracker.Core.Services.CloudBackup.DriveAuth;
using DailyTracker.Core.Services.CloudBackup.DriveService;
using Google.Apis.Auth.OAuth2;
using Google.Apis.Drive.v3;
using Google.Apis.Services;

namespace DailyTracker.Android.Services;

public sealed class AndroidGoogleDriveService(Context context) : IGoogleDriveService
{
    public async ValueTask<Google.Apis.Drive.v3.DriveService> GetDriveServiceAsync(CancellationToken cancellationToken)
    {
        //var signInOptions = new GoogleSignInOptions.Builder(GoogleSignInOptions.DefaultSignIn)
        //    .RequestEmail()
        //    .RequestScopes(new Scope(DriveService.Scope.Drive))
        //    .RequestServerAuthCode("395922576535-iumh3jm7huislbeb7bdtddhrf8ugcr5v.apps.googleusercontent.com", true)
        //    .Build();
        
        //GoogleSignInAccount account = GoogleSignIn.GetLastSignedInAccount(context);

        //var accessToken = account.IdToken;
        //var credential = GoogleCredential
        //    .FromAccessToken(accessToken)
        //    .CreateScoped(DriveService.Scope.Drive);
        
        return new Google.Apis.Drive.v3.DriveService(new BaseClientService.Initializer
        {
            HttpClientInitializer = null
        });
    }
}

//public sealed class AndroidDriveAuthHelper(IUriLauncher uriLauncher, ICredentialService credentialService)
//    : DriveAuthKeyHelper(uriLauncher, credentialService)
//{
//    protected override string GetClientId() =>
//        "395922576535-n0p8c34i112v9rgcj5scvvii5q8scoqr.apps.googleusercontent.com";

//    protected override string GetRedirectUri() => "dailytracker://auth";

//    protected override async Task<Dictionary<string, string>> GetOAuthRequestBodyAsync(
//        CancellationToken cancellationToken)
//    {
//        var state = Guid.NewGuid().ToString("N");
//        var codeVerifier = Base64Url.EncodeToString(RandomNumberGenerator.GetBytes(48));
//        var codeChallenge = Base64Url.EncodeToString(SHA256.HashData(Encoding.ASCII.GetBytes(codeVerifier)));

//        var authorizationUrl = BuildAuthUrl(state);
//        authorizationUrl = await CheckAndAddUserHint(authorizationUrl, cancellationToken);
//        authorizationUrl += $"&code_challenge={codeChallenge}&code_challenge_method=S256";
        
//        var code = await GetAuthCode(cancellationToken, authorizationUrl, state);
//        ArgumentException.ThrowIfNullOrEmpty(code, "Authorization code not received.");

//        var request = BuildOAuthRequest(code);
//        request["code_verifier"] = codeVerifier;
        
//        return request;
//    }
//}