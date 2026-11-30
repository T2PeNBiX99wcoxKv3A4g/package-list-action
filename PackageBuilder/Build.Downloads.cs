using System;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using ICSharpCode.SharpZipLib.Zip;
using Serilog;
using VRC.PackageManagement.Automation.Vpm;

namespace VRC.PackageManagement.Automation;

public partial class Build
{
    private static HttpClient Http
    {
        get
        {
            if (_http != null)
                return _http;

            _http = new();
            _http.DefaultRequestHeaders.UserAgent.ParseAdd(VRCAgent);
            return _http;
        }
    }
    private async Task<VrcPackageManifest> HashZipAndReturnManifest(string url)
    {
        using var response = await GetZipResponse(url);
        // Get manifest or return null
        var bytes = await response.Content.ReadAsByteArrayAsync();
        var manifestBytes = GetFileFromZip(bytes, PackageManifestFilename);
        if (manifestBytes == null) return null;

        var manifestString = Encoding.UTF8.GetString(manifestBytes);
        var manifest = VrcPackageManifest.FromJson(manifestString);
        var hash = GetHashForBytes(bytes);
        manifest.zipSHA256 = hash; // putting the hash in here for now
        // Point manifest towards release
        manifest.url = url;
        return manifest;
    }
    private async Task<HttpResponseMessage> GetZipResponse(string url)
    {
        for (var attempt = 1;; attempt++)
        {
            var response = await GetAuthenticatedResponse(url);
            if (response.IsSuccessStatusCode) return response;

            var status = $"{(int)response.StatusCode} {response.ReasonPhrase}";
            var retryable = IsTransientStatusCode(response.StatusCode) ||
                            response.StatusCode == HttpStatusCode.Forbidden && IsRateLimited(response);
            response.Dispose();

            if (!retryable || attempt >= DownloadAttempts)
                throw new InvalidOperationException($"Could not download {url} ({status}) after {attempt} attempt(s)");

            var delay = TimeSpan.FromSeconds(DownloadRetryBaseSeconds * Math.Pow(3, attempt - 1));
            Log.Warning(
                $"Download of {url} returned {status}, retrying in {delay.TotalSeconds:0}s (attempt {attempt}/{DownloadAttempts}).");
            await Task.Delay(delay);
        }
    }
    private static bool IsTransientStatusCode(HttpStatusCode statusCode)
    {
        switch (statusCode)
        {
            case HttpStatusCode.RequestTimeout:
            case HttpStatusCode.TooManyRequests:
            case HttpStatusCode.InternalServerError:
            case HttpStatusCode.BadGateway:
            case HttpStatusCode.ServiceUnavailable:
            case HttpStatusCode.GatewayTimeout:
                return true;
            default:
                return false;
        }
    }
    private static bool IsRateLimited(HttpResponseMessage response)
    {
        if (response.Headers.RetryAfter != null) return true;
        if (response.Headers.TryGetValues("X-RateLimit-Remaining", out var remaining))
            return remaining.Any(value => value == "0");

        return false;
    }
    private static byte[] GetFileFromZip(byte[] bytes, string fileName)
    {
        byte[] ret = null;
        var stream = new MemoryStream(bytes);
        var zf = new ZipFile(stream);
        var ze = zf.GetEntry(fileName);

        if (ze != null)
        {
            var s = zf.GetInputStream(ze);
            ret = new byte[ze.Size];
            s.ReadExactly(ret, 0, ret.Length);
        }

        return ret;
    }
    private static string GetHashForBytes(byte[] bytes)
    {
        return string.Concat(SHA256.HashData(bytes).Select(item => item.ToString("x2")));
    }
    private async Task<HttpResponseMessage> GetAuthenticatedResponse(string url)
    {
        using var requestMessage =
            new HttpRequestMessage(HttpMethod.Get, url);
        requestMessage.Headers.Accept.ParseAdd("application/octet-stream");
        if (IsServerBuild)
            requestMessage.Headers.Authorization =
                new("Bearer", Settings.GitHubToken);

        return await Http.SendAsync(requestMessage);
    }
    private async Task<string> GetAuthenticatedString(string url)
    {
        var result = await GetAuthenticatedResponse(url);
        if (result.IsSuccessStatusCode)
            return await result.Content.ReadAsStringAsync();

        Log.Error($"Could not download manifest from {url}");
        return null;
    }
}
