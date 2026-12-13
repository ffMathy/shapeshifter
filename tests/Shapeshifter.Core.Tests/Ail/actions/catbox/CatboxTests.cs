// ail-derived-from: Catbox@902442d7a99ac86f
using System.Diagnostics;
using System.Net;
using Shapeshifter.Core.Ail;
using Xunit;

namespace Shapeshifter.Core.Ail.Tests;

/// <summary>Derived checks for the Catbox node: its examples, one test each.</summary>
public sealed class CatboxTests
{
    private static Func<HttpRequestMessage, CancellationToken, Task<HttpResponseMessage>> Answer(HttpStatusCode status, string body) =>
        (_, _) => Task.FromResult(new HttpResponseMessage(status) { Content = new StringContent(body) });

    private static async Task<HttpRequestException> RefusedAsync(HttpStatusCode status, string body)
    {
        using var handler = new FakeHandler(Answer(status, body));
        using var http = new HttpClient(handler, disposeHandler: false);
        return await Assert.ThrowsAsync<HttpRequestException>(
            () => Catbox.UploadAsync(http, new byte[3], "a.png", "image/png", TestContext.Current.CancellationToken));
    }

    [Fact(DisplayName = "example 1: data of 3 bytes, \"a.png\", \"image/png\"; Catbox answers 200 \"https://files.catbox.moe/abc123.png\\n\" => \"https://files.catbox.moe/abc123.png\"")]
    public async Task Example1()
    {
        using var handler = new FakeHandler(Answer(HttpStatusCode.OK, "https://files.catbox.moe/abc123.png\n"));
        using var http = new HttpClient(handler, disposeHandler: false);

        var link = await Catbox.UploadAsync(http, new byte[3], "a.png", "image/png", TestContext.Current.CancellationToken);

        Assert.Equal("https://files.catbox.moe/abc123.png", link);
    }

    [Fact(DisplayName = "example 2: \"a.txt\" with mediaType \"text/plain; charset=utf-8\" => the file's content type is sent as text/plain; charset=utf-8")]
    public async Task Example2()
    {
        using var handler = new FakeHandler(Answer(HttpStatusCode.OK, "https://files.catbox.moe/abc123.txt"));
        using var http = new HttpClient(handler, disposeHandler: false);

        await Catbox.UploadAsync(http, new byte[3], "a.txt", "text/plain; charset=utf-8", TestContext.Current.CancellationToken);

        Assert.Equal("text/plain; charset=utf-8", handler.FileContentType);
    }

    [Fact(DisplayName = "example 3: Catbox answers 412 \"File too large\" => HttpRequestException \"Catbox refused the upload (412): File too large\", with status code 412")]
    public async Task Example3()
    {
        var error = await RefusedAsync(HttpStatusCode.PreconditionFailed, "File too large");

        Assert.Equal("Catbox refused the upload (412): File too large", error.Message);
        Assert.Equal(HttpStatusCode.PreconditionFailed, error.StatusCode);
    }

    [Fact(DisplayName = "example 4: Catbox answers 500 \"https://files.catbox.moe/a.png\" => HttpRequestException \"Catbox refused the upload (500): https://files.catbox.moe/a.png\"")]
    public async Task Example4()
    {
        var error = await RefusedAsync(HttpStatusCode.InternalServerError, "https://files.catbox.moe/a.png");

        Assert.Equal("Catbox refused the upload (500): https://files.catbox.moe/a.png", error.Message);
    }

    [Fact(DisplayName = "example 5: Catbox answers 200 \"error: something\" => HttpRequestException \"Catbox did not return a link: error: something\"")]
    public async Task Example5()
    {
        var error = await RefusedAsync(HttpStatusCode.OK, "error: something");

        Assert.Equal("Catbox did not return a link: error: something", error.Message);
    }

    [Fact(DisplayName = "example 6: Catbox answers 200 \"http://files.catbox.moe/a.png\" => HttpRequestException \"Catbox did not return a link: http://files.catbox.moe/a.png\"")]
    public async Task Example6()
    {
        var error = await RefusedAsync(HttpStatusCode.OK, "http://files.catbox.moe/a.png");

        Assert.Equal("Catbox did not return a link: http://files.catbox.moe/a.png", error.Message);
    }

    [Fact(DisplayName = "example 7: Catbox answers 200 \"\" => HttpRequestException \"Catbox did not return a link: \"")]
    public async Task Example7()
    {
        var error = await RefusedAsync(HttpStatusCode.OK, "");

        Assert.Equal("Catbox did not return a link: ", error.Message);
    }

    [Fact(DisplayName = "example 8: an answer body of 250 characters in an error => the message shows its first 200 characters, then \"…\"")]
    public async Task Example8()
    {
        var body = new string('x', 250);

        var error = await RefusedAsync(HttpStatusCode.InternalServerError, body);

        Assert.Equal("Catbox refused the upload (500): " + new string('x', 200) + "…", error.Message);
    }

    [Fact(DisplayName = "example 9: data of 201 MB => InvalidOperationException \"The file is larger than the 200 MB Catbox accepts.\", and no request is sent")]
    public async Task Example9()
    {
        using var handler = new FakeHandler(Answer(HttpStatusCode.OK, "https://files.catbox.moe/abc123.png"));
        using var http = new HttpClient(handler, disposeHandler: false);
        var data = new byte[201 * 1024 * 1024];

        var error = await Assert.ThrowsAsync<InvalidOperationException>(
            () => Catbox.UploadAsync(http, data, "a.png", "image/png", TestContext.Current.CancellationToken));

        Assert.Equal("The file is larger than the 200 MB Catbox accepts.", error.Message);
        Assert.Equal(0, handler.RequestCount);
    }

    [Fact(DisplayName = "example 10: Catbox.Timeout set to 200 ms, and no answer => the upload is cancelled with OperationCanceledException after about 200 ms")]
    public async Task Example10()
    {
        var original = Catbox.Timeout;
        Catbox.Timeout = TimeSpan.FromMilliseconds(200);
        try
        {
            using var handler = new FakeHandler(async (_, ct) =>
            {
                await Task.Delay(Timeout.Infinite, ct);
                return new HttpResponseMessage(HttpStatusCode.OK);
            });
            using var http = new HttpClient(handler, disposeHandler: false);
            var watch = Stopwatch.StartNew();

            await Assert.ThrowsAnyAsync<OperationCanceledException>(
                () => Catbox.UploadAsync(http, new byte[3], "a.png", "image/png", TestContext.Current.CancellationToken));

            watch.Stop();
            Assert.InRange(watch.Elapsed, TimeSpan.FromMilliseconds(150), TimeSpan.FromSeconds(5));
        }
        finally
        {
            Catbox.Timeout = original;
        }
    }

    private sealed class FakeHandler(Func<HttpRequestMessage, CancellationToken, Task<HttpResponseMessage>> respond) : HttpMessageHandler
    {
        public int RequestCount { get; private set; }

        public string? FileContentType { get; private set; }

        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            RequestCount++;
            if (request.Content is MultipartFormDataContent multipart)
            {
                foreach (var part in multipart)
                {
                    if (part.Headers.ContentDisposition?.Name?.Trim('"') == "fileToUpload")
                    {
                        FileContentType = part.Headers.ContentType?.ToString();
                    }
                }
            }

            return await respond(request, cancellationToken);
        }
    }
}
