using Shapeshifter.Core.Actions;
using Shapeshifter.Core.Clipboard;
using Shapeshifter.Core.Localization;

namespace Shapeshifter.Core.Ail;

/// <summary>
/// Uploads an image or a text to Catbox anonymously and returns the public link to it.
/// </summary>
public static class Catbox
{
    /// <summary>The name of the upload host.</summary>
    public const string Name = "Catbox";

    /// <summary>The largest upload Catbox accepts, in bytes (200 MB).</summary>
    public const int MaxBytes = 200 * 1024 * 1024;

    /// <summary>The address every upload is posted to.</summary>
    public const string Endpoint = "https://catbox.moe/user/api.php";

    /// <summary>How long an upload may take before it is cancelled; a check may set it shorter, and sets it back after.</summary>
    public static TimeSpan Timeout { get; set; } = TimeSpan.FromMinutes(2);

    /// <summary>
    /// Uploads the data as a file to Catbox and returns the public link, an absolute https address.
    /// </summary>
    /// <param name="http">The shared HTTP client that sends the request.</param>
    /// <param name="data">The file's contents.</param>
    /// <param name="fileName">The name the file is sent under.</param>
    /// <param name="mediaType">The file's content type, sent exactly as given.</param>
    /// <param name="cancellationToken">Cancels the upload.</param>
    /// <returns>The public link to the uploaded file.</returns>
    public static async Task<string> UploadAsync(
        HttpClient http,
        byte[] data,
        string fileName,
        string mediaType,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(http);
        ArgumentNullException.ThrowIfNull(data);
        ArgumentNullException.ThrowIfNull(fileName);
        ArgumentNullException.ThrowIfNull(mediaType);

        if (data.Length > MaxBytes)
        {
            throw new InvalidOperationException("The file is larger than the 200 MB Catbox accepts.");
        }

        using var timeout = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        timeout.CancelAfter(Timeout);

        using var form = new MultipartFormDataContent();
        form.Add(new StringContent("fileupload"), "reqtype");
        var file = new ByteArrayContent(data);
        file.Headers.TryAddWithoutValidation("Content-Type", mediaType);
        form.Add(file, "fileToUpload", fileName);

        using var response = await http.PostAsync(new Uri(Endpoint), form, timeout.Token).ConfigureAwait(false);
        var body = (await response.Content.ReadAsStringAsync(timeout.Token).ConfigureAwait(false)).Trim();

        if (!response.IsSuccessStatusCode)
        {
            throw new HttpRequestException(
                $"Catbox refused the upload ({(int)response.StatusCode}): {Shorten(body)}",
                null,
                response.StatusCode);
        }

        if (!Uri.TryCreate(body, UriKind.Absolute, out var link) || link.Scheme != Uri.UriSchemeHttps)
        {
            throw new HttpRequestException($"Catbox did not return a link: {Shorten(body)}");
        }

        return body;
    }

    private static string Shorten(string body) =>
        body.Length > 200 ? body[..200] + "…" : body;
}
