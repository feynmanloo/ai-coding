using System.Net.Http.Headers;

namespace Qoder.Admin;

/// <summary>
/// Fixes the multipart part Content-Types of the generated upload methods. The spec's <c>encoding</c> requires
/// <c>file: application/zip</c> and <c>metadata: application/json</c>, but AutoSDK emits <c>application/octet-stream</c>
/// for <c>.zip</c> and <c>text/plain</c> for the metadata string, which the server may reject. Implemented through the
/// generated partial hooks so <c>Sdk/</c> stays untouched.
/// </summary>
public sealed partial class EnterpriseMarketClient
{
    partial void PrepareCreateExtensionInCollectionRequest(
        HttpClient httpClient,
        HttpRequestMessage httpRequestMessage,
        string organizationId,
        string collectionId,
        CreateExtensionInCollectionMultipartRequest request) => FixMultipartContentTypes(httpRequestMessage);

    partial void PrepareUpdateExtensionPackageRequest(
        HttpClient httpClient,
        HttpRequestMessage httpRequestMessage,
        string organizationId,
        string extensionId,
        UpdateExtensionPackageMultipartRequest request) => FixMultipartContentTypes(httpRequestMessage);

    private static void FixMultipartContentTypes(HttpRequestMessage message)
    {
        if (message.Content is not MultipartFormDataContent multipart)
        {
            return;
        }
        foreach (var part in multipart)
        {
            switch (part.Headers.ContentDisposition?.Name?.Trim('"'))
            {
                case "file":
                    part.Headers.ContentType = new MediaTypeHeaderValue("application/zip");
                    break;
                case "metadata":
                    part.Headers.ContentType = new MediaTypeHeaderValue("application/json") { CharSet = "utf-8" };
                    break;
            }
        }
    }
}
