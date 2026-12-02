
#nullable enable

namespace Qoder.Admin
{
    public partial class AiCodeMetricsClient
    {


        private static readonly global::Qoder.Admin.EndPointSecurityRequirement s_GetAiCodeStatsDailyTrendSecurityRequirement0 =
            new global::Qoder.Admin.EndPointSecurityRequirement
            {
                Authorizations = new global::Qoder.Admin.EndPointAuthorizationRequirement[]
                {                    new global::Qoder.Admin.EndPointAuthorizationRequirement
                    {
                        Type = "Http",
                        SchemeId = "BearerAuth",
                        Location = "Header",
                        Name = "Bearer",
                        FriendlyName = "Bearer",
                    },
                },
            };
        private static readonly global::Qoder.Admin.EndPointSecurityRequirement[] s_GetAiCodeStatsDailyTrendSecurityRequirements =
            new global::Qoder.Admin.EndPointSecurityRequirement[]
            {                s_GetAiCodeStatsDailyTrendSecurityRequirement0,
            };
        partial void PrepareGetAiCodeStatsDailyTrendArguments(
            global::System.Net.Http.HttpClient httpClient,
            ref string organizationId,
            ref string startDate,
            ref string endDate,
            ref string? repoName,
            ref string? primaryBranchOnly,
            ref string? userId,
            ref string? fileExtensions);
        partial void PrepareGetAiCodeStatsDailyTrendRequest(
            global::System.Net.Http.HttpClient httpClient,
            global::System.Net.Http.HttpRequestMessage httpRequestMessage,
            string organizationId,
            string startDate,
            string endDate,
            string? repoName,
            string? primaryBranchOnly,
            string? userId,
            string? fileExtensions);
        partial void ProcessGetAiCodeStatsDailyTrendResponse(
            global::System.Net.Http.HttpClient httpClient,
            global::System.Net.Http.HttpResponseMessage httpResponseMessage);

        partial void ProcessGetAiCodeStatsDailyTrendResponseContent(
            global::System.Net.Http.HttpClient httpClient,
            global::System.Net.Http.HttpResponseMessage httpResponseMessage,
            ref string content);

        /// <summary>
        /// 获取 AI 代码每日趋势<br/>
        /// 获取 AI 代码的每日趋势数据，包含三组数据：AI 代码占比趋势（`items`）、Agent 代码按语言分布趋势（`extItems`）、Tab 补全接受率趋势（`nextItems`）。<br/>
        /// - `start_date` 和 `end_date` 均为必填，且时间范围不超过 90 天。<br/>
        /// - 400 `BadRequest` 常见原因：`start_date` / `end_date` 缺失、时间范围超过 90 天。
        /// </summary>
        /// <param name="organizationId"></param>
        /// <param name="startDate"></param>
        /// <param name="endDate"></param>
        /// <param name="repoName"></param>
        /// <param name="primaryBranchOnly"></param>
        /// <param name="userId"></param>
        /// <param name="fileExtensions"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Qoder.Admin.ApiException"></exception>
        public async global::System.Threading.Tasks.Task<global::Qoder.Admin.GetAiCodeStatsDailyTrendResponse> GetAiCodeStatsDailyTrendAsync(
            string organizationId,
            string startDate,
            string endDate,
            string? repoName = default,
            string? primaryBranchOnly = default,
            string? userId = default,
            string? fileExtensions = default,
            global::Qoder.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default)
        {
            var __response = await GetAiCodeStatsDailyTrendAsResponseAsync(
                organizationId: organizationId,
                startDate: startDate,
                endDate: endDate,
                repoName: repoName,
                primaryBranchOnly: primaryBranchOnly,
                userId: userId,
                fileExtensions: fileExtensions,
                requestOptions: requestOptions,
                cancellationToken: cancellationToken
            ).ConfigureAwait(false);

            return __response.Body;
        }
        /// <summary>
        /// 获取 AI 代码每日趋势<br/>
        /// 获取 AI 代码的每日趋势数据，包含三组数据：AI 代码占比趋势（`items`）、Agent 代码按语言分布趋势（`extItems`）、Tab 补全接受率趋势（`nextItems`）。<br/>
        /// - `start_date` 和 `end_date` 均为必填，且时间范围不超过 90 天。<br/>
        /// - 400 `BadRequest` 常见原因：`start_date` / `end_date` 缺失、时间范围超过 90 天。
        /// </summary>
        /// <param name="organizationId"></param>
        /// <param name="startDate"></param>
        /// <param name="endDate"></param>
        /// <param name="repoName"></param>
        /// <param name="primaryBranchOnly"></param>
        /// <param name="userId"></param>
        /// <param name="fileExtensions"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Qoder.Admin.ApiException"></exception>
        public async global::System.Threading.Tasks.Task<global::Qoder.Admin.AutoSDKHttpResponse<global::Qoder.Admin.GetAiCodeStatsDailyTrendResponse>> GetAiCodeStatsDailyTrendAsResponseAsync(
            string organizationId,
            string startDate,
            string endDate,
            string? repoName = default,
            string? primaryBranchOnly = default,
            string? userId = default,
            string? fileExtensions = default,
            global::Qoder.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default)
        {
            PrepareArguments(
                client: HttpClient);
            PrepareGetAiCodeStatsDailyTrendArguments(
                httpClient: HttpClient,
                organizationId: ref organizationId,
                startDate: ref startDate,
                endDate: ref endDate,
                repoName: ref repoName,
                primaryBranchOnly: ref primaryBranchOnly,
                userId: ref userId,
                fileExtensions: ref fileExtensions);


            var __authorizations = global::Qoder.Admin.EndPointSecurityResolver.ResolveAuthorizations(
                availableAuthorizations: Authorizations,
                securityRequirements: s_GetAiCodeStatsDailyTrendSecurityRequirements,
                operationName: "GetAiCodeStatsDailyTrendAsync");

            using var __timeoutCancellationTokenSource = global::Qoder.Admin.AutoSDKRequestOptionsSupport.CreateTimeoutCancellationTokenSource(
                clientOptions: Options,
                requestOptions: requestOptions,
                cancellationToken: cancellationToken);
            var __effectiveCancellationToken = __timeoutCancellationTokenSource?.Token ?? cancellationToken;
            var __effectiveReadResponseAsString = global::Qoder.Admin.AutoSDKRequestOptionsSupport.GetReadResponseAsString(
                clientOptions: Options,
                requestOptions: requestOptions,
                fallbackValue: ReadResponseAsString);
            var __maxAttempts = global::Qoder.Admin.AutoSDKRequestOptionsSupport.GetMaxAttempts(
                clientOptions: Options,
                requestOptions: requestOptions,
                supportsRetry: true);

            global::System.Net.Http.HttpRequestMessage __CreateHttpRequest()
            {

                            var __pathBuilder = new global::Qoder.Admin.PathBuilder(
                                path: $"/v1/organizations/{(global::AdminCli.Core.Http.PathSegment.Escape(organizationId))}/ai-code/stats/daily-trend",
                                baseUri: HttpClient.BaseAddress);
                            __pathBuilder
                                .AddRequiredParameter("start_date", startDate)
                                .AddRequiredParameter("end_date", endDate)
                                .AddOptionalParameter("repo_name", repoName)
                                .AddOptionalParameter("primary_branch_only", primaryBranchOnly)
                                .AddOptionalParameter("user_id", userId)
                                .AddOptionalParameter("file_extensions", fileExtensions)
                                ;
                            var __path = __pathBuilder.ToString();
                __path = global::Qoder.Admin.AutoSDKRequestOptionsSupport.AppendQueryParameters(
                    path: __path,
                    clientParameters: Options.QueryParameters,
                    requestParameters: requestOptions?.QueryParameters);
                var __httpRequest = new global::System.Net.Http.HttpRequestMessage(
                    method: global::System.Net.Http.HttpMethod.Get,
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
                global::Qoder.Admin.AutoSDKRequestOptionsSupport.ApplyHeaders(
                    request: __httpRequest,
                    clientHeaders: Options.Headers,
                    requestHeaders: requestOptions?.Headers);

                PrepareRequest(
                    client: HttpClient,
                    request: __httpRequest);
                PrepareGetAiCodeStatsDailyTrendRequest(
                    httpClient: HttpClient,
                    httpRequestMessage: __httpRequest,
                    organizationId: organizationId!,
                    startDate: startDate!,
                    endDate: endDate!,
                    repoName: repoName,
                    primaryBranchOnly: primaryBranchOnly,
                    userId: userId,
                    fileExtensions: fileExtensions);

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
                    await global::Qoder.Admin.AutoSDKRequestOptionsSupport.OnBeforeRequestAsync(
                            clientOptions: Options,
                            context: global::Qoder.Admin.AutoSDKRequestOptionsSupport.CreateHookContext(
                                operationId: "GetAiCodeStatsDailyTrend",
                                methodName: "GetAiCodeStatsDailyTrendAsync",
                                pathTemplate: "$\"/v1/organizations/{organizationId}/ai-code/stats/daily-trend\"",
                                httpMethod: "GET",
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
                        var __retryDelay = global::Qoder.Admin.AutoSDKRequestOptionsSupport.GetRetryDelay(
                            clientOptions: Options,
                            requestOptions: requestOptions,
                            response: null,
                            attempt: __attempt);
                        var __willRetry = __attempt < __maxAttempts && !__effectiveCancellationToken.IsCancellationRequested;
                        await global::Qoder.Admin.AutoSDKRequestOptionsSupport.OnAfterErrorAsync(
                            clientOptions: Options,
                            context: global::Qoder.Admin.AutoSDKRequestOptionsSupport.CreateHookContext(
                                operationId: "GetAiCodeStatsDailyTrend",
                                methodName: "GetAiCodeStatsDailyTrendAsync",
                                pathTemplate: "$\"/v1/organizations/{organizationId}/ai-code/stats/daily-trend\"",
                                httpMethod: "GET",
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
                        await global::Qoder.Admin.AutoSDKRequestOptionsSupport.DelayBeforeRetryAsync(
                            retryDelay: __retryDelay,
                            cancellationToken: __effectiveCancellationToken).ConfigureAwait(false);
                        continue;
                    }

                    if (__response != null &&
                        __attempt < __maxAttempts &&
                        global::Qoder.Admin.AutoSDKRequestOptionsSupport.ShouldRetryStatusCode(__response.StatusCode))
                    {
                        var __retryDelay = global::Qoder.Admin.AutoSDKRequestOptionsSupport.GetRetryDelay(
                            clientOptions: Options,
                            requestOptions: requestOptions,
                            response: __response,
                            attempt: __attempt);
                        await global::Qoder.Admin.AutoSDKRequestOptionsSupport.OnAfterErrorAsync(
                            clientOptions: Options,
                            context: global::Qoder.Admin.AutoSDKRequestOptionsSupport.CreateHookContext(
                                operationId: "GetAiCodeStatsDailyTrend",
                                methodName: "GetAiCodeStatsDailyTrendAsync",
                                pathTemplate: "$\"/v1/organizations/{organizationId}/ai-code/stats/daily-trend\"",
                                httpMethod: "GET",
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
                        await global::Qoder.Admin.AutoSDKRequestOptionsSupport.DelayBeforeRetryAsync(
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
                ProcessGetAiCodeStatsDailyTrendResponse(
                    httpClient: HttpClient,
                    httpResponseMessage: __response);
                if (__response.IsSuccessStatusCode)
                {
                    await global::Qoder.Admin.AutoSDKRequestOptionsSupport.OnAfterSuccessAsync(
                            clientOptions: Options,
                            context: global::Qoder.Admin.AutoSDKRequestOptionsSupport.CreateHookContext(
                                operationId: "GetAiCodeStatsDailyTrend",
                                methodName: "GetAiCodeStatsDailyTrendAsync",
                                pathTemplate: "$\"/v1/organizations/{organizationId}/ai-code/stats/daily-trend\"",
                                httpMethod: "GET",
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
                    await global::Qoder.Admin.AutoSDKRequestOptionsSupport.OnAfterErrorAsync(
                            clientOptions: Options,
                            context: global::Qoder.Admin.AutoSDKRequestOptionsSupport.CreateHookContext(
                                operationId: "GetAiCodeStatsDailyTrend",
                                methodName: "GetAiCodeStatsDailyTrendAsync",
                                pathTemplate: "$\"/v1/organizations/{organizationId}/ai-code/stats/daily-trend\"",
                                httpMethod: "GET",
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
                            // 参数不合法（BadRequest）。
                            if ((int)__response.StatusCode == 400)
                            {
                                string? __content_400 = null;
                                global::System.Exception? __exception_400 = null;
                                global::Qoder.Admin.Error? __value_400 = null;
                                try
                                {
                                    if (__effectiveReadResponseAsString)
                                    {
                                        __content_400 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);
                                        __value_400 = global::Qoder.Admin.Error.FromJson(__content_400, JsonSerializerContext);
                                    }
                                    else
                                    {
                                        __content_400 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);

                                        __value_400 = global::Qoder.Admin.Error.FromJson(__content_400, JsonSerializerContext);
                                    }
                                }
                                catch (global::System.Exception __ex)
                                {
                                    __exception_400 = __ex;
                                }


                                throw global::Qoder.Admin.ApiException<global::Qoder.Admin.Error>.Create(
                                    statusCode: __response.StatusCode,
                                    message: __content_400 ?? __response.ReasonPhrase ?? string.Empty,
                                    innerException: __exception_400,
                                    responseBody: __content_400,
                                    responseObject: __value_400,
                                    responseHeaders: global::System.Linq.Enumerable.ToDictionary(
                                        __response.Headers,
                                        h => h.Key,
                                        h => h.Value));
                            }
                            // 未携带或 API Key 无效（Unauthorized）。
                            if ((int)__response.StatusCode == 401)
                            {
                                string? __content_401 = null;
                                global::System.Exception? __exception_401 = null;
                                global::Qoder.Admin.Error? __value_401 = null;
                                try
                                {
                                    if (__effectiveReadResponseAsString)
                                    {
                                        __content_401 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);
                                        __value_401 = global::Qoder.Admin.Error.FromJson(__content_401, JsonSerializerContext);
                                    }
                                    else
                                    {
                                        __content_401 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);

                                        __value_401 = global::Qoder.Admin.Error.FromJson(__content_401, JsonSerializerContext);
                                    }
                                }
                                catch (global::System.Exception __ex)
                                {
                                    __exception_401 = __ex;
                                }


                                throw global::Qoder.Admin.ApiException<global::Qoder.Admin.Error>.Create(
                                    statusCode: __response.StatusCode,
                                    message: __content_401 ?? __response.ReasonPhrase ?? string.Empty,
                                    innerException: __exception_401,
                                    responseBody: __content_401,
                                    responseObject: __value_401,
                                    responseHeaders: global::System.Linq.Enumerable.ToDictionary(
                                        __response.Headers,
                                        h => h.Key,
                                        h => h.Value));
                            }
                            // 无权访问该组织或资源（Forbidden）。
                            if ((int)__response.StatusCode == 403)
                            {
                                string? __content_403 = null;
                                global::System.Exception? __exception_403 = null;
                                global::Qoder.Admin.Error? __value_403 = null;
                                try
                                {
                                    if (__effectiveReadResponseAsString)
                                    {
                                        __content_403 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);
                                        __value_403 = global::Qoder.Admin.Error.FromJson(__content_403, JsonSerializerContext);
                                    }
                                    else
                                    {
                                        __content_403 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);

                                        __value_403 = global::Qoder.Admin.Error.FromJson(__content_403, JsonSerializerContext);
                                    }
                                }
                                catch (global::System.Exception __ex)
                                {
                                    __exception_403 = __ex;
                                }


                                throw global::Qoder.Admin.ApiException<global::Qoder.Admin.Error>.Create(
                                    statusCode: __response.StatusCode,
                                    message: __content_403 ?? __response.ReasonPhrase ?? string.Empty,
                                    innerException: __exception_403,
                                    responseBody: __content_403,
                                    responseObject: __value_403,
                                    responseHeaders: global::System.Linq.Enumerable.ToDictionary(
                                        __response.Headers,
                                        h => h.Key,
                                        h => h.Value));
                            }
                            // 服务端错误（InternalError）。
                            if ((int)__response.StatusCode == 500)
                            {
                                string? __content_500 = null;
                                global::System.Exception? __exception_500 = null;
                                global::Qoder.Admin.Error? __value_500 = null;
                                try
                                {
                                    if (__effectiveReadResponseAsString)
                                    {
                                        __content_500 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);
                                        __value_500 = global::Qoder.Admin.Error.FromJson(__content_500, JsonSerializerContext);
                                    }
                                    else
                                    {
                                        __content_500 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);

                                        __value_500 = global::Qoder.Admin.Error.FromJson(__content_500, JsonSerializerContext);
                                    }
                                }
                                catch (global::System.Exception __ex)
                                {
                                    __exception_500 = __ex;
                                }


                                throw global::Qoder.Admin.ApiException<global::Qoder.Admin.Error>.Create(
                                    statusCode: __response.StatusCode,
                                    message: __content_500 ?? __response.ReasonPhrase ?? string.Empty,
                                    innerException: __exception_500,
                                    responseBody: __content_500,
                                    responseObject: __value_500,
                                    responseHeaders: global::System.Linq.Enumerable.ToDictionary(
                                        __response.Headers,
                                        h => h.Key,
                                        h => h.Value));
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
                                ProcessGetAiCodeStatsDailyTrendResponseContent(
                                    httpClient: HttpClient,
                                    httpResponseMessage: __response,
                                    content: ref __content);

                                try
                                {
                                    __response.EnsureSuccessStatusCode();

                                    var __value = global::Qoder.Admin.GetAiCodeStatsDailyTrendResponse.FromJson(__content, JsonSerializerContext) ??
                                        throw new global::System.InvalidOperationException($"Response deserialization failed for \"{__content}\" ");
                                    return new global::Qoder.Admin.AutoSDKHttpResponse<global::Qoder.Admin.GetAiCodeStatsDailyTrendResponse>(
                                        statusCode: __response.StatusCode,
                                        headers: global::Qoder.Admin.AutoSDKHttpResponse.CreateHeaders(__response),
                                        requestUri: __response.RequestMessage?.RequestUri,
                                        body: __value);
                                }
                                catch (global::System.Exception __ex)
                                {
                                    throw global::Qoder.Admin.ApiException.Create(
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

                                    var __value = await global::Qoder.Admin.GetAiCodeStatsDailyTrendResponse.FromJsonStreamAsync(__content, JsonSerializerContext).ConfigureAwait(false) ??
                                        throw new global::System.InvalidOperationException("Response deserialization failed.");
                                    return new global::Qoder.Admin.AutoSDKHttpResponse<global::Qoder.Admin.GetAiCodeStatsDailyTrendResponse>(
                                        statusCode: __response.StatusCode,
                                        headers: global::Qoder.Admin.AutoSDKHttpResponse.CreateHeaders(__response),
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

                                    throw global::Qoder.Admin.ApiException.Create(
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
    }
}