
#nullable enable

namespace WorkBuddy.Admin
{
    public partial class ExpertsClient
    {


        private static readonly global::WorkBuddy.Admin.EndPointSecurityRequirement s_UpdateExpertSecurityRequirement0 =
            new global::WorkBuddy.Admin.EndPointSecurityRequirement
            {
                Authorizations = new global::WorkBuddy.Admin.EndPointAuthorizationRequirement[]
                {                    new global::WorkBuddy.Admin.EndPointAuthorizationRequirement
                    {
                        Type = "Http",
                        SchemeId = "BearerAuth",
                        Location = "Header",
                        Name = "Bearer",
                        FriendlyName = "Bearer",
                    },
                },
            };
        private static readonly global::WorkBuddy.Admin.EndPointSecurityRequirement[] s_UpdateExpertSecurityRequirements =
            new global::WorkBuddy.Admin.EndPointSecurityRequirement[]
            {                s_UpdateExpertSecurityRequirement0,
            };
        partial void PrepareUpdateExpertArguments(
            global::System.Net.Http.HttpClient httpClient,
            ref string enterpriseId,
            ref string expertRef,
            global::WorkBuddy.Admin.UpdateExpertRequest request);
        partial void PrepareUpdateExpertRequest(
            global::System.Net.Http.HttpClient httpClient,
            global::System.Net.Http.HttpRequestMessage httpRequestMessage,
            string enterpriseId,
            string expertRef,
            global::WorkBuddy.Admin.UpdateExpertRequest request);
        partial void ProcessUpdateExpertResponse(
            global::System.Net.Http.HttpClient httpClient,
            global::System.Net.Http.HttpResponseMessage httpResponseMessage);

        partial void ProcessUpdateExpertResponseContent(
            global::System.Net.Http.HttpClient httpClient,
            global::System.Net.Http.HttpResponseMessage httpResponseMessage,
            ref string content);

        /// <summary>
        /// 更新自建专家（multipart，可选新包）<br/>
        /// **适用版本**<br/>
        /// | 企业类型 | 版本支持 | 域名 |<br/>
        /// |---|---|---|<br/>
        /// | SAAS 旗舰版 | v5.10.0 起支持 | https://api.copilot.tencent.com |<br/>
        /// | VPC 专享版 | v5.10.0 起支持 | {enterpriseId}.copilot.qq.com |<br/>
        /// | 私有化 | v5.10.0 起支持 | 私有化域名 |<br/>
        /// 仅自建（custom）；patch 语义。带 package 文件则替换包。publishStatus 改为 published 时按发布必填集 finalize。
        /// </summary>
        /// <param name="enterpriseId">
        /// Example: 1234567890
        /// </param>
        /// <param name="expertRef">
        /// Example: ex-123
        /// </param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::WorkBuddy.Admin.ApiException"></exception>
        public async global::System.Threading.Tasks.Task<global::WorkBuddy.Admin.AllOf<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.UpdateExpertResponse2>> UpdateExpertAsync(
            string enterpriseId,
            string expertRef,

            global::WorkBuddy.Admin.UpdateExpertRequest request,
            global::WorkBuddy.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default)
        {
            var __response = await UpdateExpertAsResponseAsync(
                enterpriseId: enterpriseId,
                expertRef: expertRef,

                request: request,
                requestOptions: requestOptions,
                cancellationToken: cancellationToken
            ).ConfigureAwait(false);

            return __response.Body;
        }
        /// <summary>
        /// 更新自建专家（multipart，可选新包）<br/>
        /// **适用版本**<br/>
        /// | 企业类型 | 版本支持 | 域名 |<br/>
        /// |---|---|---|<br/>
        /// | SAAS 旗舰版 | v5.10.0 起支持 | https://api.copilot.tencent.com |<br/>
        /// | VPC 专享版 | v5.10.0 起支持 | {enterpriseId}.copilot.qq.com |<br/>
        /// | 私有化 | v5.10.0 起支持 | 私有化域名 |<br/>
        /// 仅自建（custom）；patch 语义。带 package 文件则替换包。publishStatus 改为 published 时按发布必填集 finalize。
        /// </summary>
        /// <param name="enterpriseId">
        /// Example: 1234567890
        /// </param>
        /// <param name="expertRef">
        /// Example: ex-123
        /// </param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::WorkBuddy.Admin.ApiException"></exception>
        public async global::System.Threading.Tasks.Task<global::WorkBuddy.Admin.AutoSDKHttpResponse<global::WorkBuddy.Admin.AllOf<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.UpdateExpertResponse2>>> UpdateExpertAsResponseAsync(
            string enterpriseId,
            string expertRef,

            global::WorkBuddy.Admin.UpdateExpertRequest request,
            global::WorkBuddy.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default)
        {
            request = request ?? throw new global::System.ArgumentNullException(nameof(request));

            PrepareArguments(
                client: HttpClient);
            PrepareUpdateExpertArguments(
                httpClient: HttpClient,
                enterpriseId: ref enterpriseId,
                expertRef: ref expertRef,
                request: request);


            var __authorizations = global::WorkBuddy.Admin.EndPointSecurityResolver.ResolveAuthorizations(
                availableAuthorizations: Authorizations,
                securityRequirements: s_UpdateExpertSecurityRequirements,
                operationName: "UpdateExpertAsync");

            using var __timeoutCancellationTokenSource = global::WorkBuddy.Admin.AutoSDKRequestOptionsSupport.CreateTimeoutCancellationTokenSource(
                clientOptions: Options,
                requestOptions: requestOptions,
                cancellationToken: cancellationToken);
            var __effectiveCancellationToken = __timeoutCancellationTokenSource?.Token ?? cancellationToken;
            var __effectiveReadResponseAsString = global::WorkBuddy.Admin.AutoSDKRequestOptionsSupport.GetReadResponseAsString(
                clientOptions: Options,
                requestOptions: requestOptions,
                fallbackValue: ReadResponseAsString);
            var __maxAttempts = global::WorkBuddy.Admin.AutoSDKRequestOptionsSupport.GetMaxAttempts(
                clientOptions: Options,
                requestOptions: requestOptions,
                supportsRetry: false);

            global::System.Net.Http.HttpRequestMessage __CreateHttpRequest()
            {

                            var __pathBuilder = new global::WorkBuddy.Admin.PathBuilder(
                                path: $"/enterprises/{(global::AdminCli.Core.Http.PathSegment.Escape(enterpriseId))}/openapi/experts/{(global::AdminCli.Core.Http.PathSegment.Escape(expertRef))}/update",
                                baseUri: HttpClient.BaseAddress);
                            var __path = __pathBuilder.ToString();
                __path = global::WorkBuddy.Admin.AutoSDKRequestOptionsSupport.AppendQueryParameters(
                    path: __path,
                    clientParameters: Options.QueryParameters,
                    requestParameters: requestOptions?.QueryParameters);
                var __httpRequest = new global::System.Net.Http.HttpRequestMessage(
                    method: global::System.Net.Http.HttpMethod.Post,
                    requestUri: new global::System.Uri(__path, global::System.UriKind.RelativeOrAbsolute));
#if NET6_0_OR_GREATER
                __httpRequest.Version = global::System.Net.HttpVersion.Version11;
                __httpRequest.VersionPolicy = global::System.Net.Http.HttpVersionPolicy.RequestVersionOrHigher;
#endif

            foreach (var __authorization in __authorizations)
            {
                if (__authorization.Type == "Http" ||
                    __authorization.Type == "OAuth2" ||
                    __authorization.Type == "OpenIdConnect")
                {
                    __httpRequest.Headers.Authorization = new global::System.Net.Http.Headers.AuthenticationHeaderValue(
                        scheme: __authorization.Name,
                        parameter: __authorization.Value);
                }
                else if (__authorization.Type == "ApiKey" &&
                         __authorization.Location == "Header")
                {
                    __httpRequest.Headers.Add(__authorization.Name, __authorization.Value);
                }
            }

                            var __httpRequestContent = new global::System.Net.Http.MultipartFormDataContent();
                            if (request.Package != default)
                            {

                                var __contentPackage = new global::System.Net.Http.ByteArrayContent(request.Package ?? global::System.Array.Empty<byte>());
                                __contentPackage.Headers.ContentType = new global::System.Net.Http.Headers.MediaTypeHeaderValue(
                                    request.Packagename is null
                                        ? "application/octet-stream"
                                        : (global::System.IO.Path.GetExtension(request.Packagename) ?? string.Empty).ToLowerInvariant() switch
                                        {
                                            ".aac" => "audio/aac",
                                            ".flac" => "audio/flac",
                                            ".gif" => "image/gif",
                                            ".jpeg" => "image/jpeg",
                                            ".jpg" => "image/jpeg",
                                            ".json" => "application/json",
                                            ".m4a" => "audio/mp4",
                                            ".mp3" => "audio/mpeg",
                                            ".mp4" => "video/mp4",
                                            ".mpeg" => "audio/mpeg",
                                            ".mpga" => "audio/mpeg",
                                            ".oga" => "audio/ogg",
                                            ".ogg" => "audio/ogg",
                                            ".opus" => "audio/ogg",
                                            ".pdf" => "application/pdf",
                                            ".png" => "image/png",
                                            ".txt" => "text/plain",
                                            ".wav" => "audio/wav",
                                            ".weba" => "audio/webm",
                                            ".webm" => "video/webm",
                                            ".webp" => "image/webp",
                                            _ => "application/octet-stream",
                                        });
                                __httpRequestContent.Add(
                                    content: __contentPackage,
                                    name: "\"package\"",
                                    fileName: request.Packagename != null ? $"\"{request.Packagename}\"" : string.Empty);
                                if (__contentPackage.Headers.ContentDisposition != null)
                                {
                                    __contentPackage.Headers.ContentDisposition.FileNameStar = null;
                                }

                            }
                            if (request.Name != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent(request.Name ?? string.Empty),
                                    name: "\"name\"");

                            }
                            if (request.DisplayName != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent(request.DisplayName ?? string.Empty),
                                    name: "\"displayName\"");

                            }
                            if (request.DisplayNameEn != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent(request.DisplayNameEn ?? string.Empty),
                                    name: "\"displayNameEn\"");

                            }
                            if (request.ProfessionZh != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent(request.ProfessionZh ?? string.Empty),
                                    name: "\"professionZh\"");

                            }
                            if (request.ProfessionEn != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent(request.ProfessionEn ?? string.Empty),
                                    name: "\"professionEn\"");

                            }
                            if (request.AgentName != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent(request.AgentName ?? string.Empty),
                                    name: "\"agentName\"");

                            }
                            if (request.DescriptionZh != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent(request.DescriptionZh ?? string.Empty),
                                    name: "\"descriptionZh\"");

                            }
                            if (request.DescriptionEn != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent(request.DescriptionEn ?? string.Empty),
                                    name: "\"descriptionEn\"");

                            }
                            if (request.Icon != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent(request.Icon ?? string.Empty),
                                    name: "\"icon\"");

                            }
                            if (request.Version != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent(request.Version ?? string.Empty),
                                    name: "\"version\"");

                            }
                            if (request.PublishStatus != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent((request.PublishStatus).HasValue ? (request.PublishStatus).GetValueOrDefault().ToValueString() : string.Empty),
                                    name: "\"publishStatus\"");

                            }
                            if (request.Status != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent((request.Status).HasValue ? (request.Status).GetValueOrDefault().ToValueString() : string.Empty),
                                    name: "\"status\"");

                            }
                            if (request.DisabledReason != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent(request.DisabledReason ?? string.Empty),
                                    name: "\"disabledReason\"");

                            }
                            if (request.CategoryId != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent(global::System.Convert.ToString(request.CategoryId, global::System.Globalization.CultureInfo.InvariantCulture) ?? string.Empty),
                                    name: "\"categoryId\"");

                            }
                            if (request.ExpectedMd5 != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent(request.ExpectedMd5 ?? string.Empty),
                                    name: "\"expectedMd5\"");

                            }
                            if (request.ExpectedSha256 != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent(request.ExpectedSha256 ?? string.Empty),
                                    name: "\"expectedSha256\"");

                            }

                            __httpRequest.Content = __httpRequestContent;

                global::WorkBuddy.Admin.AutoSDKRequestOptionsSupport.ApplyHeaders(
                    request: __httpRequest,
                    clientHeaders: Options.Headers,
                    requestHeaders: requestOptions?.Headers);

                PrepareRequest(
                    client: HttpClient,
                    request: __httpRequest);
                PrepareUpdateExpertRequest(
                    httpClient: HttpClient,
                    httpRequestMessage: __httpRequest,
                    enterpriseId: enterpriseId!,
                    expertRef: expertRef!,
                    request: request);

                return __httpRequest;
            }

            global::System.Net.Http.HttpRequestMessage? __httpRequest = null;
            global::System.Net.Http.HttpResponseMessage? __response = null;
            var __attemptNumber = 0;
            try
            {
                for (var __attempt = 1; __attempt <= __maxAttempts; __attempt++)
                {
                    __attemptNumber = __attempt;
                    __httpRequest = __CreateHttpRequest();
                    await global::WorkBuddy.Admin.AutoSDKRequestOptionsSupport.OnBeforeRequestAsync(
                            clientOptions: Options,
                            context: global::WorkBuddy.Admin.AutoSDKRequestOptionsSupport.CreateHookContext(
                                operationId: "UpdateExpert",
                                methodName: "UpdateExpertAsync",
                                pathTemplate: "$\"/enterprises/{enterpriseId}/openapi/experts/{expertRef}/update\"",
                                httpMethod: "POST",
                                baseUri: BaseUri,
                                request: __httpRequest!,
                                response: null,
                                exception: null,
                                clientOptions: Options,
                                requestOptions: requestOptions,
                                attempt: __attempt,
                                maxAttempts: __maxAttempts,
                                willRetry: false,
                                retryDelay: null,
                                retryReason: global::System.String.Empty,
                                cancellationToken: __effectiveCancellationToken)).ConfigureAwait(false);
                    try
                    {
                        __response = await HttpClient.SendAsync(
                request: __httpRequest,
                completionOption: global::System.Net.Http.HttpCompletionOption.ResponseContentRead,
                cancellationToken: __effectiveCancellationToken).ConfigureAwait(false);
                    }
                    catch (global::System.Net.Http.HttpRequestException __exception)
                    {
                        var __retryDelay = global::WorkBuddy.Admin.AutoSDKRequestOptionsSupport.GetRetryDelay(
                            clientOptions: Options,
                            requestOptions: requestOptions,
                            response: null,
                            attempt: __attempt);
                        var __willRetry = __attempt < __maxAttempts && !__effectiveCancellationToken.IsCancellationRequested;
                        await global::WorkBuddy.Admin.AutoSDKRequestOptionsSupport.OnAfterErrorAsync(
                            clientOptions: Options,
                            context: global::WorkBuddy.Admin.AutoSDKRequestOptionsSupport.CreateHookContext(
                                operationId: "UpdateExpert",
                                methodName: "UpdateExpertAsync",
                                pathTemplate: "$\"/enterprises/{enterpriseId}/openapi/experts/{expertRef}/update\"",
                                httpMethod: "POST",
                                baseUri: BaseUri,
                                request: __httpRequest!,
                                response: null,
                                exception: __exception,
                                clientOptions: Options,
                                requestOptions: requestOptions,
                                attempt: __attempt,
                                maxAttempts: __maxAttempts,
                                willRetry: __willRetry,
                                retryDelay: __willRetry ? __retryDelay : (global::System.TimeSpan?)null,
                                retryReason: "exception",
                                cancellationToken: __effectiveCancellationToken)).ConfigureAwait(false);
                        if (!__willRetry)
                        {
                            throw;
                        }

                        __httpRequest.Dispose();
                        __httpRequest = null;
                        await global::WorkBuddy.Admin.AutoSDKRequestOptionsSupport.DelayBeforeRetryAsync(
                            retryDelay: __retryDelay,
                            cancellationToken: __effectiveCancellationToken).ConfigureAwait(false);
                        continue;
                    }

                    if (__response != null &&
                        __attempt < __maxAttempts &&
                        global::WorkBuddy.Admin.AutoSDKRequestOptionsSupport.ShouldRetryStatusCode(__response.StatusCode))
                    {
                        var __retryDelay = global::WorkBuddy.Admin.AutoSDKRequestOptionsSupport.GetRetryDelay(
                            clientOptions: Options,
                            requestOptions: requestOptions,
                            response: __response,
                            attempt: __attempt);
                        await global::WorkBuddy.Admin.AutoSDKRequestOptionsSupport.OnAfterErrorAsync(
                            clientOptions: Options,
                            context: global::WorkBuddy.Admin.AutoSDKRequestOptionsSupport.CreateHookContext(
                                operationId: "UpdateExpert",
                                methodName: "UpdateExpertAsync",
                                pathTemplate: "$\"/enterprises/{enterpriseId}/openapi/experts/{expertRef}/update\"",
                                httpMethod: "POST",
                                baseUri: BaseUri,
                                request: __httpRequest!,
                                response: __response,
                                exception: null,
                                clientOptions: Options,
                                requestOptions: requestOptions,
                                attempt: __attempt,
                                maxAttempts: __maxAttempts,
                                willRetry: true,
                                retryDelay: __retryDelay,
                                retryReason: "status:" + ((int)__response.StatusCode).ToString(global::System.Globalization.CultureInfo.InvariantCulture),
                                cancellationToken: __effectiveCancellationToken)).ConfigureAwait(false);
                        __response.Dispose();
                        __response = null;
                        __httpRequest.Dispose();
                        __httpRequest = null;
                        await global::WorkBuddy.Admin.AutoSDKRequestOptionsSupport.DelayBeforeRetryAsync(
                            retryDelay: __retryDelay,
                            cancellationToken: __effectiveCancellationToken).ConfigureAwait(false);
                        continue;
                    }

                    break;
                }

                if (__response == null)
                {
                    throw new global::System.InvalidOperationException("No response received.");
                }

                using (__response)
                {

                ProcessResponse(
                    client: HttpClient,
                    response: __response);
                ProcessUpdateExpertResponse(
                    httpClient: HttpClient,
                    httpResponseMessage: __response);
                if (__response.IsSuccessStatusCode)
                {
                    await global::WorkBuddy.Admin.AutoSDKRequestOptionsSupport.OnAfterSuccessAsync(
                            clientOptions: Options,
                            context: global::WorkBuddy.Admin.AutoSDKRequestOptionsSupport.CreateHookContext(
                                operationId: "UpdateExpert",
                                methodName: "UpdateExpertAsync",
                                pathTemplate: "$\"/enterprises/{enterpriseId}/openapi/experts/{expertRef}/update\"",
                                httpMethod: "POST",
                                baseUri: BaseUri,
                                request: __httpRequest!,
                                response: __response,
                                exception: null,
                                clientOptions: Options,
                                requestOptions: requestOptions,
                                attempt: __attemptNumber,
                                maxAttempts: __maxAttempts,
                                willRetry: false,
                                retryDelay: null,
                                retryReason: global::System.String.Empty,
                                cancellationToken: __effectiveCancellationToken)).ConfigureAwait(false);
                }
                else
                {
                    await global::WorkBuddy.Admin.AutoSDKRequestOptionsSupport.OnAfterErrorAsync(
                            clientOptions: Options,
                            context: global::WorkBuddy.Admin.AutoSDKRequestOptionsSupport.CreateHookContext(
                                operationId: "UpdateExpert",
                                methodName: "UpdateExpertAsync",
                                pathTemplate: "$\"/enterprises/{enterpriseId}/openapi/experts/{expertRef}/update\"",
                                httpMethod: "POST",
                                baseUri: BaseUri,
                                request: __httpRequest!,
                                response: __response,
                                exception: null,
                                clientOptions: Options,
                                requestOptions: requestOptions,
                                attempt: __attemptNumber,
                                maxAttempts: __maxAttempts,
                                willRetry: false,
                                retryDelay: null,
                                retryReason: global::System.String.Empty,
                                cancellationToken: __effectiveCancellationToken)).ConfigureAwait(false);
                }

                            if (__effectiveReadResponseAsString)
                            {
                                var __content = await __response.Content.ReadAsStringAsync(
                #if NET5_0_OR_GREATER
                                    __effectiveCancellationToken
                #endif
                                ).ConfigureAwait(false);

                                ProcessResponseContent(
                                    client: HttpClient,
                                    response: __response,
                                    content: ref __content);
                                ProcessUpdateExpertResponseContent(
                                    httpClient: HttpClient,
                                    httpResponseMessage: __response,
                                    content: ref __content);

                                try
                                {
                                    __response.EnsureSuccessStatusCode();

                                    var __value = global::WorkBuddy.Admin.AllOf<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.UpdateExpertResponse2>.FromJson(__content, JsonSerializerContext) ??
                                        throw new global::System.InvalidOperationException($"Response deserialization failed for \"{__content}\" ");
                                    return new global::WorkBuddy.Admin.AutoSDKHttpResponse<global::WorkBuddy.Admin.AllOf<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.UpdateExpertResponse2>>(
                                        statusCode: __response.StatusCode,
                                        headers: global::WorkBuddy.Admin.AutoSDKHttpResponse.CreateHeaders(__response),
                                        requestUri: __response.RequestMessage?.RequestUri,
                                        body: __value);
                                }
                                catch (global::System.Exception __ex)
                                {
                                    throw global::WorkBuddy.Admin.ApiException.Create(
                                        statusCode: __response.StatusCode,
                                        message: __content ?? __response.ReasonPhrase ?? string.Empty,
                                        innerException: __ex,
                                        responseBody: __content,
                                        responseHeaders: global::System.Linq.Enumerable.ToDictionary(
                                            __response.Headers,
                                            h => h.Key,
                                            h => h.Value));
                                }
                            }
                            else
                            {
                                try
                                {
                                    __response.EnsureSuccessStatusCode();
                                    using var __content = await __response.Content.ReadAsStreamAsync(
                #if NET5_0_OR_GREATER
                                        __effectiveCancellationToken
                #endif
                                    ).ConfigureAwait(false);

                                    var __value = await global::WorkBuddy.Admin.AllOf<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.UpdateExpertResponse2>.FromJsonStreamAsync(__content, JsonSerializerContext).ConfigureAwait(false) ??
                                        throw new global::System.InvalidOperationException("Response deserialization failed.");
                                    return new global::WorkBuddy.Admin.AutoSDKHttpResponse<global::WorkBuddy.Admin.AllOf<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.UpdateExpertResponse2>>(
                                        statusCode: __response.StatusCode,
                                        headers: global::WorkBuddy.Admin.AutoSDKHttpResponse.CreateHeaders(__response),
                                        requestUri: __response.RequestMessage?.RequestUri,
                                        body: __value);
                                }
                                catch (global::System.Exception __ex)
                                {
                                    string? __content = null;
                                    try
                                    {
                                        __content = await __response.Content.ReadAsStringAsync(
                #if NET5_0_OR_GREATER
                                            __effectiveCancellationToken
                #endif
                                        ).ConfigureAwait(false);
                                    }
                                    catch (global::System.Exception)
                                    {
                                    }

                                    throw global::WorkBuddy.Admin.ApiException.Create(
                                        statusCode: __response.StatusCode,
                                        message: __content ?? __response.ReasonPhrase ?? string.Empty,
                                        innerException: __ex,
                                        responseBody: __content,
                                        responseHeaders: global::System.Linq.Enumerable.ToDictionary(
                                            __response.Headers,
                                            h => h.Key,
                                            h => h.Value));
                                }
                            }

                }
            }
            finally
            {
                __httpRequest?.Dispose();
            }
        }
        /// <summary>
        /// 更新自建专家（multipart，可选新包）<br/>
        /// **适用版本**<br/>
        /// | 企业类型 | 版本支持 | 域名 |<br/>
        /// |---|---|---|<br/>
        /// | SAAS 旗舰版 | v5.10.0 起支持 | https://api.copilot.tencent.com |<br/>
        /// | VPC 专享版 | v5.10.0 起支持 | {enterpriseId}.copilot.qq.com |<br/>
        /// | 私有化 | v5.10.0 起支持 | 私有化域名 |<br/>
        /// 仅自建（custom）；patch 语义。带 package 文件则替换包。publishStatus 改为 published 时按发布必填集 finalize。
        /// </summary>
        /// <param name="enterpriseId">
        /// Example: 1234567890
        /// </param>
        /// <param name="expertRef">
        /// Example: ex-123
        /// </param>
        /// <param name="package">
        /// 新专家包 zip（可选）
        /// </param>
        /// <param name="packagename">
        /// 新专家包 zip（可选）
        /// </param>
        /// <param name="name"></param>
        /// <param name="displayName"></param>
        /// <param name="displayNameEn"></param>
        /// <param name="professionZh"></param>
        /// <param name="professionEn"></param>
        /// <param name="agentName"></param>
        /// <param name="descriptionZh"></param>
        /// <param name="descriptionEn"></param>
        /// <param name="icon"></param>
        /// <param name="version"></param>
        /// <param name="publishStatus"></param>
        /// <param name="status">
        /// 禁用时须同时传 disabledReason
        /// </param>
        /// <param name="disabledReason"></param>
        /// <param name="categoryId"></param>
        /// <param name="expectedMd5"></param>
        /// <param name="expectedSha256"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        public async global::System.Threading.Tasks.Task<global::WorkBuddy.Admin.AllOf<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.UpdateExpertResponse2>> UpdateExpertAsync(
            string enterpriseId,
            string expertRef,
            byte[]? package = default,
            string? packagename = default,
            string? name = default,
            string? displayName = default,
            string? displayNameEn = default,
            string? professionZh = default,
            string? professionEn = default,
            string? agentName = default,
            string? descriptionZh = default,
            string? descriptionEn = default,
            string? icon = default,
            string? version = default,
            global::WorkBuddy.Admin.UpdateExpertRequestPublishStatus? publishStatus = default,
            global::WorkBuddy.Admin.UpdateExpertRequestStatus? status = default,
            string? disabledReason = default,
            long? categoryId = default,
            string? expectedMd5 = default,
            string? expectedSha256 = default,
            global::WorkBuddy.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default)
        {
            var __request = new global::WorkBuddy.Admin.UpdateExpertRequest
            {
                Package = package,
                Packagename = packagename,
                Name = name,
                DisplayName = displayName,
                DisplayNameEn = displayNameEn,
                ProfessionZh = professionZh,
                ProfessionEn = professionEn,
                AgentName = agentName,
                DescriptionZh = descriptionZh,
                DescriptionEn = descriptionEn,
                Icon = icon,
                Version = version,
                PublishStatus = publishStatus,
                Status = status,
                DisabledReason = disabledReason,
                CategoryId = categoryId,
                ExpectedMd5 = expectedMd5,
                ExpectedSha256 = expectedSha256,
            };

            return await UpdateExpertAsync(
                enterpriseId: enterpriseId,
                expertRef: expertRef,
                request: __request,
                requestOptions: requestOptions,
                cancellationToken: cancellationToken).ConfigureAwait(false);
        }
    }
}