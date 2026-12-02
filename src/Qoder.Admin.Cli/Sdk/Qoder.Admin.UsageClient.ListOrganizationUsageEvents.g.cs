
#nullable enable

namespace Qoder.Admin
{
    public partial class UsageClient
    {


        private static readonly global::Qoder.Admin.EndPointSecurityRequirement s_ListOrganizationUsageEventsSecurityRequirement0 =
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
        private static readonly global::Qoder.Admin.EndPointSecurityRequirement[] s_ListOrganizationUsageEventsSecurityRequirements =
            new global::Qoder.Admin.EndPointSecurityRequirement[]
            {                s_ListOrganizationUsageEventsSecurityRequirement0,
            };
        partial void PrepareListOrganizationUsageEventsArguments(
            global::System.Net.Http.HttpClient httpClient,
            ref string organizationId,
            ref string? startDate,
            ref string? endDate,
            ref string? sources,
            ref string? operations,
            ref string? modelTiers,
            ref string? sessionId,
            ref int? maxResults,
            ref string? nextToken);
        partial void PrepareListOrganizationUsageEventsRequest(
            global::System.Net.Http.HttpClient httpClient,
            global::System.Net.Http.HttpRequestMessage httpRequestMessage,
            string organizationId,
            string? startDate,
            string? endDate,
            string? sources,
            string? operations,
            string? modelTiers,
            string? sessionId,
            int? maxResults,
            string? nextToken);
        partial void ProcessListOrganizationUsageEventsResponse(
            global::System.Net.Http.HttpClient httpClient,
            global::System.Net.Http.HttpResponseMessage httpResponseMessage);

        partial void ProcessListOrganizationUsageEventsResponseContent(
            global::System.Net.Http.HttpClient httpClient,
            global::System.Net.Http.HttpResponseMessage httpResponseMessage,
            ref string content);

        /// <summary>
        /// 列出组织用量事件<br/>
        /// 分页获取指定组织下所有成员的聚合 Token 用量记录。返回结构与成员用量事件接口一致。<br/>
        /// - 部分记录可能**不返回** `userEmail` 或 `modelTier`，集成时请按可选字段处理。<br/>
        /// - 接口默认与成员用量事件接口保持一致，不额外过滤正向 Credits 记录；退款、冲正等负向记录也可能返回。<br/>
        /// - `nextToken` 为空时不返回，表示已到最后一页。<br/>
        /// - 金额字段（`cost`、`originalCost`）单位为美元（USD）。
        /// </summary>
        /// <param name="organizationId"></param>
        /// <param name="startDate"></param>
        /// <param name="endDate"></param>
        /// <param name="sources"></param>
        /// <param name="operations"></param>
        /// <param name="modelTiers"></param>
        /// <param name="sessionId"></param>
        /// <param name="maxResults">
        /// Default Value: 20
        /// </param>
        /// <param name="nextToken"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Qoder.Admin.ApiException"></exception>
        public async global::System.Threading.Tasks.Task<global::Qoder.Admin.ListOrganizationUsageEventsResponse> ListOrganizationUsageEventsAsync(
            string organizationId,
            string? startDate = default,
            string? endDate = default,
            string? sources = default,
            string? operations = default,
            string? modelTiers = default,
            string? sessionId = default,
            int? maxResults = default,
            string? nextToken = default,
            global::Qoder.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default)
        {
            var __response = await ListOrganizationUsageEventsAsResponseAsync(
                organizationId: organizationId,
                startDate: startDate,
                endDate: endDate,
                sources: sources,
                operations: operations,
                modelTiers: modelTiers,
                sessionId: sessionId,
                maxResults: maxResults,
                nextToken: nextToken,
                requestOptions: requestOptions,
                cancellationToken: cancellationToken
            ).ConfigureAwait(false);

            return __response.Body;
        }
        /// <summary>
        /// 列出组织用量事件<br/>
        /// 分页获取指定组织下所有成员的聚合 Token 用量记录。返回结构与成员用量事件接口一致。<br/>
        /// - 部分记录可能**不返回** `userEmail` 或 `modelTier`，集成时请按可选字段处理。<br/>
        /// - 接口默认与成员用量事件接口保持一致，不额外过滤正向 Credits 记录；退款、冲正等负向记录也可能返回。<br/>
        /// - `nextToken` 为空时不返回，表示已到最后一页。<br/>
        /// - 金额字段（`cost`、`originalCost`）单位为美元（USD）。
        /// </summary>
        /// <param name="organizationId"></param>
        /// <param name="startDate"></param>
        /// <param name="endDate"></param>
        /// <param name="sources"></param>
        /// <param name="operations"></param>
        /// <param name="modelTiers"></param>
        /// <param name="sessionId"></param>
        /// <param name="maxResults">
        /// Default Value: 20
        /// </param>
        /// <param name="nextToken"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Qoder.Admin.ApiException"></exception>
        public async global::System.Threading.Tasks.Task<global::Qoder.Admin.AutoSDKHttpResponse<global::Qoder.Admin.ListOrganizationUsageEventsResponse>> ListOrganizationUsageEventsAsResponseAsync(
            string organizationId,
            string? startDate = default,
            string? endDate = default,
            string? sources = default,
            string? operations = default,
            string? modelTiers = default,
            string? sessionId = default,
            int? maxResults = default,
            string? nextToken = default,
            global::Qoder.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default)
        {
            PrepareArguments(
                client: HttpClient);
            PrepareListOrganizationUsageEventsArguments(
                httpClient: HttpClient,
                organizationId: ref organizationId,
                startDate: ref startDate,
                endDate: ref endDate,
                sources: ref sources,
                operations: ref operations,
                modelTiers: ref modelTiers,
                sessionId: ref sessionId,
                maxResults: ref maxResults,
                nextToken: ref nextToken);


            var __authorizations = global::Qoder.Admin.EndPointSecurityResolver.ResolveAuthorizations(
                availableAuthorizations: Authorizations,
                securityRequirements: s_ListOrganizationUsageEventsSecurityRequirements,
                operationName: "ListOrganizationUsageEventsAsync");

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
                                path: $"/v1/organizations/{(global::AdminCli.Core.Http.PathSegment.Escape(organizationId))}/usage-events",
                                baseUri: HttpClient.BaseAddress);
                            __pathBuilder
                                .AddOptionalParameter("startDate", startDate)
                                .AddOptionalParameter("endDate", endDate)
                                .AddOptionalParameter("sources", sources)
                                .AddOptionalParameter("operations", operations)
                                .AddOptionalParameter("modelTiers", modelTiers)
                                .AddOptionalParameter("sessionId", sessionId)
                                .AddOptionalParameter("maxResults", maxResults?.ToString())
                                .AddOptionalParameter("nextToken", nextToken)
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
                PrepareListOrganizationUsageEventsRequest(
                    httpClient: HttpClient,
                    httpRequestMessage: __httpRequest,
                    organizationId: organizationId!,
                    startDate: startDate,
                    endDate: endDate,
                    sources: sources,
                    operations: operations,
                    modelTiers: modelTiers,
                    sessionId: sessionId,
                    maxResults: maxResults,
                    nextToken: nextToken);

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
                                operationId: "ListOrganizationUsageEvents",
                                methodName: "ListOrganizationUsageEventsAsync",
                                pathTemplate: "$\"/v1/organizations/{organizationId}/usage-events\"",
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
                                operationId: "ListOrganizationUsageEvents",
                                methodName: "ListOrganizationUsageEventsAsync",
                                pathTemplate: "$\"/v1/organizations/{organizationId}/usage-events\"",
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
                                operationId: "ListOrganizationUsageEvents",
                                methodName: "ListOrganizationUsageEventsAsync",
                                pathTemplate: "$\"/v1/organizations/{organizationId}/usage-events\"",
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
                ProcessListOrganizationUsageEventsResponse(
                    httpClient: HttpClient,
                    httpResponseMessage: __response);
                if (__response.IsSuccessStatusCode)
                {
                    await global::Qoder.Admin.AutoSDKRequestOptionsSupport.OnAfterSuccessAsync(
                            clientOptions: Options,
                            context: global::Qoder.Admin.AutoSDKRequestOptionsSupport.CreateHookContext(
                                operationId: "ListOrganizationUsageEvents",
                                methodName: "ListOrganizationUsageEventsAsync",
                                pathTemplate: "$\"/v1/organizations/{organizationId}/usage-events\"",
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
                                operationId: "ListOrganizationUsageEvents",
                                methodName: "ListOrganizationUsageEventsAsync",
                                pathTemplate: "$\"/v1/organizations/{organizationId}/usage-events\"",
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
                                ProcessListOrganizationUsageEventsResponseContent(
                                    httpClient: HttpClient,
                                    httpResponseMessage: __response,
                                    content: ref __content);

                                try
                                {
                                    __response.EnsureSuccessStatusCode();

                                    var __value = global::Qoder.Admin.ListOrganizationUsageEventsResponse.FromJson(__content, JsonSerializerContext) ??
                                        throw new global::System.InvalidOperationException($"Response deserialization failed for \"{__content}\" ");
                                    return new global::Qoder.Admin.AutoSDKHttpResponse<global::Qoder.Admin.ListOrganizationUsageEventsResponse>(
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

                                    var __value = await global::Qoder.Admin.ListOrganizationUsageEventsResponse.FromJsonStreamAsync(__content, JsonSerializerContext).ConfigureAwait(false) ??
                                        throw new global::System.InvalidOperationException("Response deserialization failed.");
                                    return new global::Qoder.Admin.AutoSDKHttpResponse<global::Qoder.Admin.ListOrganizationUsageEventsResponse>(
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