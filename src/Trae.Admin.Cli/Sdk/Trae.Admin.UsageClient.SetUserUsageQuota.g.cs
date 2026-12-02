
#nullable enable

namespace Trae.Admin
{
    public partial class UsageClient
    {


        private static readonly global::Trae.Admin.EndPointSecurityRequirement s_SetUserUsageQuotaSecurityRequirement0 =
            new global::Trae.Admin.EndPointSecurityRequirement
            {
                Authorizations = new global::Trae.Admin.EndPointAuthorizationRequirement[]
                {                    new global::Trae.Admin.EndPointAuthorizationRequirement
                    {
                        Type = "Http",
                        SchemeId = "BearerAuth",
                        Location = "Header",
                        Name = "Bearer",
                        FriendlyName = "Bearer",
                    },
                },
            };
        private static readonly global::Trae.Admin.EndPointSecurityRequirement[] s_SetUserUsageQuotaSecurityRequirements =
            new global::Trae.Admin.EndPointSecurityRequirement[]
            {                s_SetUserUsageQuotaSecurityRequirement0,
            };
        partial void PrepareSetUserUsageQuotaArguments(
            global::System.Net.Http.HttpClient httpClient,
            global::Trae.Admin.SetUserUsageQuotaRequest request);
        partial void PrepareSetUserUsageQuotaRequest(
            global::System.Net.Http.HttpClient httpClient,
            global::System.Net.Http.HttpRequestMessage httpRequestMessage,
            global::Trae.Admin.SetUserUsageQuotaRequest request);
        partial void ProcessSetUserUsageQuotaResponse(
            global::System.Net.Http.HttpClient httpClient,
            global::System.Net.Http.HttpResponseMessage httpResponseMessage);

        partial void ProcessSetUserUsageQuotaResponseContent(
            global::System.Net.Http.HttpClient httpClient,
            global::System.Net.Http.HttpResponseMessage httpResponseMessage,
            ref string content);

        /// <summary>
        /// 设置成员的个人用量限额<br/>
        /// 为指定成员设置个人用量限额，包括 TRAE 内置模型和企业内置模型的限额配置。<br/>
        /// 所需权限：`quota:write`。<br/>
        /// **生效规则**<br/>
        /// - 个人用量限额优先于企业人均用量限额生效；企业整体用量限额或共享额度池总额仍会约束成员的实际可用额度。<br/>
        /// - 部分更新：仅更新请求中显式传入的额度参数。未传入的限额参数/模型保留当前配置；模型数组中的模型若已有个人限额则更新，否则追加。<br/>
        /// - 显式传入 `0` 表示该维度"不限制"（不再受企业人均限额约束，但仍受企业整体限额或共享额度池总额约束）；正整数表示具体限额。<br/>
        /// - 不支持通过本接口清除个人限额配置；恢复企业默认配置需在控制台"用量管理"中使用"恢复默认配额"。<br/>
        /// **前置条件**：先确认企业当前的限额配置粒度 `quota_granularity`（推荐调用"查询成员的个人用量限额"接口 `queryUserUsageQuota`），它决定哪些参数生效：<br/>
        /// `all` 时使用 `total_excess_quota`；`per_model` 时使用 `trae_model_excess_quota`。<br/>
        /// **注意事项**<br/>
        /// - `emails` 与 `user_ids` 至少传入一个，可同时传入；系统解析后对重复成员去重，去重后单次最多 50 个成员。<br/>
        /// - `total_excess_quota` 与 `trae_model_excess_quota` 互斥，单次请求只能传入其中一个。<br/>
        /// - 至少需传入 `basic_quota`、`total_excess_quota`、`trae_model_excess_quota`、`custom_model_excess_quota` 之一。<br/>
        /// - 限额数值须为 `0` 或正整数；模型数组中 `name` 不得重复。<br/>
        /// - 建议：当 `trae_model_quota_type` 为 `token` 时，正数限额按 10000 Token 精度向下取整，建议传入 10000 的整数倍。<br/>
        /// **响应**：全部成功时 `code` 为 0、`data` 为 null。部分成员成功时返回 `code` 60110（partial success），<br/>
        /// `data` 中包含 `succeeded_users`、`failed_users`、`error_detail`；应先查询 `failed_users` 的当前限额状态再重试失败成员。<br/>
        /// **相关错误码**：30045 限额数值不合法（须为非负整数且未超过系统上限）；60100 `trae_model_quota_type` 与企业当前计算模式不匹配；<br/>
        /// 60101 企业未开启共享额度池却传入了 `basic_quota`；60102 额度配置粒度冲突（`all` 应传 `total_excess_quota`，`per_model` 应传 `trae_model_excess_quota`）；<br/>
        /// 60103 模型展示名不存在；60110 部分成功。
        /// </summary>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Trae.Admin.ApiException"></exception>
        public async global::System.Threading.Tasks.Task<global::Trae.Admin.SetUserUsageQuotaResponse> SetUserUsageQuotaAsync(

            global::Trae.Admin.SetUserUsageQuotaRequest request,
            global::Trae.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default)
        {
            var __response = await SetUserUsageQuotaAsResponseAsync(

                request: request,
                requestOptions: requestOptions,
                cancellationToken: cancellationToken
            ).ConfigureAwait(false);

            return __response.Body;
        }
        /// <summary>
        /// 设置成员的个人用量限额<br/>
        /// 为指定成员设置个人用量限额，包括 TRAE 内置模型和企业内置模型的限额配置。<br/>
        /// 所需权限：`quota:write`。<br/>
        /// **生效规则**<br/>
        /// - 个人用量限额优先于企业人均用量限额生效；企业整体用量限额或共享额度池总额仍会约束成员的实际可用额度。<br/>
        /// - 部分更新：仅更新请求中显式传入的额度参数。未传入的限额参数/模型保留当前配置；模型数组中的模型若已有个人限额则更新，否则追加。<br/>
        /// - 显式传入 `0` 表示该维度"不限制"（不再受企业人均限额约束，但仍受企业整体限额或共享额度池总额约束）；正整数表示具体限额。<br/>
        /// - 不支持通过本接口清除个人限额配置；恢复企业默认配置需在控制台"用量管理"中使用"恢复默认配额"。<br/>
        /// **前置条件**：先确认企业当前的限额配置粒度 `quota_granularity`（推荐调用"查询成员的个人用量限额"接口 `queryUserUsageQuota`），它决定哪些参数生效：<br/>
        /// `all` 时使用 `total_excess_quota`；`per_model` 时使用 `trae_model_excess_quota`。<br/>
        /// **注意事项**<br/>
        /// - `emails` 与 `user_ids` 至少传入一个，可同时传入；系统解析后对重复成员去重，去重后单次最多 50 个成员。<br/>
        /// - `total_excess_quota` 与 `trae_model_excess_quota` 互斥，单次请求只能传入其中一个。<br/>
        /// - 至少需传入 `basic_quota`、`total_excess_quota`、`trae_model_excess_quota`、`custom_model_excess_quota` 之一。<br/>
        /// - 限额数值须为 `0` 或正整数；模型数组中 `name` 不得重复。<br/>
        /// - 建议：当 `trae_model_quota_type` 为 `token` 时，正数限额按 10000 Token 精度向下取整，建议传入 10000 的整数倍。<br/>
        /// **响应**：全部成功时 `code` 为 0、`data` 为 null。部分成员成功时返回 `code` 60110（partial success），<br/>
        /// `data` 中包含 `succeeded_users`、`failed_users`、`error_detail`；应先查询 `failed_users` 的当前限额状态再重试失败成员。<br/>
        /// **相关错误码**：30045 限额数值不合法（须为非负整数且未超过系统上限）；60100 `trae_model_quota_type` 与企业当前计算模式不匹配；<br/>
        /// 60101 企业未开启共享额度池却传入了 `basic_quota`；60102 额度配置粒度冲突（`all` 应传 `total_excess_quota`，`per_model` 应传 `trae_model_excess_quota`）；<br/>
        /// 60103 模型展示名不存在；60110 部分成功。
        /// </summary>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Trae.Admin.ApiException"></exception>
        public async global::System.Threading.Tasks.Task<global::Trae.Admin.AutoSDKHttpResponse<global::Trae.Admin.SetUserUsageQuotaResponse>> SetUserUsageQuotaAsResponseAsync(

            global::Trae.Admin.SetUserUsageQuotaRequest request,
            global::Trae.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default)
        {
            request = request ?? throw new global::System.ArgumentNullException(nameof(request));

            PrepareArguments(
                client: HttpClient);
            PrepareSetUserUsageQuotaArguments(
                httpClient: HttpClient,
                request: request);


            var __authorizations = global::Trae.Admin.EndPointSecurityResolver.ResolveAuthorizations(
                availableAuthorizations: Authorizations,
                securityRequirements: s_SetUserUsageQuotaSecurityRequirements,
                operationName: "SetUserUsageQuotaAsync");

            using var __timeoutCancellationTokenSource = global::Trae.Admin.AutoSDKRequestOptionsSupport.CreateTimeoutCancellationTokenSource(
                clientOptions: Options,
                requestOptions: requestOptions,
                cancellationToken: cancellationToken);
            var __effectiveCancellationToken = __timeoutCancellationTokenSource?.Token ?? cancellationToken;
            var __effectiveReadResponseAsString = global::Trae.Admin.AutoSDKRequestOptionsSupport.GetReadResponseAsString(
                clientOptions: Options,
                requestOptions: requestOptions,
                fallbackValue: ReadResponseAsString);
            var __maxAttempts = global::Trae.Admin.AutoSDKRequestOptionsSupport.GetMaxAttempts(
                clientOptions: Options,
                requestOptions: requestOptions,
                supportsRetry: true);

            global::System.Net.Http.HttpRequestMessage __CreateHttpRequest()
            {

                            var __pathBuilder = new global::Trae.Admin.PathBuilder(
                                path: "/openapi/v1/quota/set_user_usage_quota",
                                baseUri: HttpClient.BaseAddress);
                            var __path = __pathBuilder.ToString();
                __path = global::Trae.Admin.AutoSDKRequestOptionsSupport.AppendQueryParameters(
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
                            var __httpRequestContentBody = request.ToJson(JsonSerializerContext);
                            var __httpRequestContent = new global::System.Net.Http.StringContent(
                                content: __httpRequestContentBody,
                                encoding: global::System.Text.Encoding.UTF8,
                                mediaType: "application/json");
                            __httpRequest.Content = __httpRequestContent;
                global::Trae.Admin.AutoSDKRequestOptionsSupport.ApplyHeaders(
                    request: __httpRequest,
                    clientHeaders: Options.Headers,
                    requestHeaders: requestOptions?.Headers);

                PrepareRequest(
                    client: HttpClient,
                    request: __httpRequest);
                PrepareSetUserUsageQuotaRequest(
                    httpClient: HttpClient,
                    httpRequestMessage: __httpRequest,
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
                    await global::Trae.Admin.AutoSDKRequestOptionsSupport.OnBeforeRequestAsync(
                            clientOptions: Options,
                            context: global::Trae.Admin.AutoSDKRequestOptionsSupport.CreateHookContext(
                                operationId: "SetUserUsageQuota",
                                methodName: "SetUserUsageQuotaAsync",
                                pathTemplate: "\"/openapi/v1/quota/set_user_usage_quota\"",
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
                        var __retryDelay = global::Trae.Admin.AutoSDKRequestOptionsSupport.GetRetryDelay(
                            clientOptions: Options,
                            requestOptions: requestOptions,
                            response: null,
                            attempt: __attempt);
                        var __willRetry = __attempt < __maxAttempts && !__effectiveCancellationToken.IsCancellationRequested;
                        await global::Trae.Admin.AutoSDKRequestOptionsSupport.OnAfterErrorAsync(
                            clientOptions: Options,
                            context: global::Trae.Admin.AutoSDKRequestOptionsSupport.CreateHookContext(
                                operationId: "SetUserUsageQuota",
                                methodName: "SetUserUsageQuotaAsync",
                                pathTemplate: "\"/openapi/v1/quota/set_user_usage_quota\"",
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
                        await global::Trae.Admin.AutoSDKRequestOptionsSupport.DelayBeforeRetryAsync(
                            retryDelay: __retryDelay,
                            cancellationToken: __effectiveCancellationToken).ConfigureAwait(false);
                        continue;
                    }

                    if (__response != null &&
                        __attempt < __maxAttempts &&
                        global::Trae.Admin.AutoSDKRequestOptionsSupport.ShouldRetryStatusCode(__response.StatusCode))
                    {
                        var __retryDelay = global::Trae.Admin.AutoSDKRequestOptionsSupport.GetRetryDelay(
                            clientOptions: Options,
                            requestOptions: requestOptions,
                            response: __response,
                            attempt: __attempt);
                        await global::Trae.Admin.AutoSDKRequestOptionsSupport.OnAfterErrorAsync(
                            clientOptions: Options,
                            context: global::Trae.Admin.AutoSDKRequestOptionsSupport.CreateHookContext(
                                operationId: "SetUserUsageQuota",
                                methodName: "SetUserUsageQuotaAsync",
                                pathTemplate: "\"/openapi/v1/quota/set_user_usage_quota\"",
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
                        await global::Trae.Admin.AutoSDKRequestOptionsSupport.DelayBeforeRetryAsync(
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
                ProcessSetUserUsageQuotaResponse(
                    httpClient: HttpClient,
                    httpResponseMessage: __response);
                if (__response.IsSuccessStatusCode)
                {
                    await global::Trae.Admin.AutoSDKRequestOptionsSupport.OnAfterSuccessAsync(
                            clientOptions: Options,
                            context: global::Trae.Admin.AutoSDKRequestOptionsSupport.CreateHookContext(
                                operationId: "SetUserUsageQuota",
                                methodName: "SetUserUsageQuotaAsync",
                                pathTemplate: "\"/openapi/v1/quota/set_user_usage_quota\"",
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
                    await global::Trae.Admin.AutoSDKRequestOptionsSupport.OnAfterErrorAsync(
                            clientOptions: Options,
                            context: global::Trae.Admin.AutoSDKRequestOptionsSupport.CreateHookContext(
                                operationId: "SetUserUsageQuota",
                                methodName: "SetUserUsageQuotaAsync",
                                pathTemplate: "\"/openapi/v1/quota/set_user_usage_quota\"",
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
                            // 请求频率超限（`code` 64290）。
                            if ((int)__response.StatusCode == 429)
                            {
                                string? __content_429 = null;
                                global::System.Exception? __exception_429 = null;
                                global::Trae.Admin.TraeErrorResponse? __value_429 = null;
                                try
                                {
                                    if (__effectiveReadResponseAsString)
                                    {
                                        __content_429 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);
                                        __value_429 = global::Trae.Admin.TraeErrorResponse.FromJson(__content_429, JsonSerializerContext);
                                    }
                                    else
                                    {
                                        __content_429 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);

                                        __value_429 = global::Trae.Admin.TraeErrorResponse.FromJson(__content_429, JsonSerializerContext);
                                    }
                                }
                                catch (global::System.Exception __ex)
                                {
                                    __exception_429 = __ex;
                                }


                                throw global::Trae.Admin.ApiException<global::Trae.Admin.TraeErrorResponse>.Create(
                                    statusCode: __response.StatusCode,
                                    message: __content_429 ?? __response.ReasonPhrase ?? string.Empty,
                                    innerException: __exception_429,
                                    responseBody: __content_429,
                                    responseObject: __value_429,
                                    responseHeaders: global::System.Linq.Enumerable.ToDictionary(
                                        __response.Headers,
                                        h => h.Key,
                                        h => h.Value));
                            }
                            // 错误响应（`code != 0`）。注意业务错误也可能以 HTTP 200 返回。
                            if (!__response.IsSuccessStatusCode)
                            {
                                string? __content_default = null;
                                global::System.Exception? __exception_default = null;
                                global::Trae.Admin.TraeErrorResponse? __value_default = null;
                                try
                                {
                                    if (__effectiveReadResponseAsString)
                                    {
                                        __content_default = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);
                                        __value_default = global::Trae.Admin.TraeErrorResponse.FromJson(__content_default, JsonSerializerContext);
                                    }
                                    else
                                    {
                                        __content_default = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);

                                        __value_default = global::Trae.Admin.TraeErrorResponse.FromJson(__content_default, JsonSerializerContext);
                                    }
                                }
                                catch (global::System.Exception __ex)
                                {
                                    __exception_default = __ex;
                                }


                                throw global::Trae.Admin.ApiException<global::Trae.Admin.TraeErrorResponse>.Create(
                                    statusCode: __response.StatusCode,
                                    message: __content_default ?? __response.ReasonPhrase ?? string.Empty,
                                    innerException: __exception_default,
                                    responseBody: __content_default,
                                    responseObject: __value_default,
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
                                ProcessSetUserUsageQuotaResponseContent(
                                    httpClient: HttpClient,
                                    httpResponseMessage: __response,
                                    content: ref __content);

                                try
                                {
                                    __response.EnsureSuccessStatusCode();

                                    var __value = global::Trae.Admin.SetUserUsageQuotaResponse.FromJson(__content, JsonSerializerContext) ??
                                        throw new global::System.InvalidOperationException($"Response deserialization failed for \"{__content}\" ");
                                    return new global::Trae.Admin.AutoSDKHttpResponse<global::Trae.Admin.SetUserUsageQuotaResponse>(
                                        statusCode: __response.StatusCode,
                                        headers: global::Trae.Admin.AutoSDKHttpResponse.CreateHeaders(__response),
                                        requestUri: __response.RequestMessage?.RequestUri,
                                        body: __value);
                                }
                                catch (global::System.Exception __ex)
                                {
                                    throw global::Trae.Admin.ApiException.Create(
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

                                    var __value = await global::Trae.Admin.SetUserUsageQuotaResponse.FromJsonStreamAsync(__content, JsonSerializerContext).ConfigureAwait(false) ??
                                        throw new global::System.InvalidOperationException("Response deserialization failed.");
                                    return new global::Trae.Admin.AutoSDKHttpResponse<global::Trae.Admin.SetUserUsageQuotaResponse>(
                                        statusCode: __response.StatusCode,
                                        headers: global::Trae.Admin.AutoSDKHttpResponse.CreateHeaders(__response),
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

                                    throw global::Trae.Admin.ApiException.Create(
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
        /// 设置成员的个人用量限额<br/>
        /// 为指定成员设置个人用量限额，包括 TRAE 内置模型和企业内置模型的限额配置。<br/>
        /// 所需权限：`quota:write`。<br/>
        /// **生效规则**<br/>
        /// - 个人用量限额优先于企业人均用量限额生效；企业整体用量限额或共享额度池总额仍会约束成员的实际可用额度。<br/>
        /// - 部分更新：仅更新请求中显式传入的额度参数。未传入的限额参数/模型保留当前配置；模型数组中的模型若已有个人限额则更新，否则追加。<br/>
        /// - 显式传入 `0` 表示该维度"不限制"（不再受企业人均限额约束，但仍受企业整体限额或共享额度池总额约束）；正整数表示具体限额。<br/>
        /// - 不支持通过本接口清除个人限额配置；恢复企业默认配置需在控制台"用量管理"中使用"恢复默认配额"。<br/>
        /// **前置条件**：先确认企业当前的限额配置粒度 `quota_granularity`（推荐调用"查询成员的个人用量限额"接口 `queryUserUsageQuota`），它决定哪些参数生效：<br/>
        /// `all` 时使用 `total_excess_quota`；`per_model` 时使用 `trae_model_excess_quota`。<br/>
        /// **注意事项**<br/>
        /// - `emails` 与 `user_ids` 至少传入一个，可同时传入；系统解析后对重复成员去重，去重后单次最多 50 个成员。<br/>
        /// - `total_excess_quota` 与 `trae_model_excess_quota` 互斥，单次请求只能传入其中一个。<br/>
        /// - 至少需传入 `basic_quota`、`total_excess_quota`、`trae_model_excess_quota`、`custom_model_excess_quota` 之一。<br/>
        /// - 限额数值须为 `0` 或正整数；模型数组中 `name` 不得重复。<br/>
        /// - 建议：当 `trae_model_quota_type` 为 `token` 时，正数限额按 10000 Token 精度向下取整，建议传入 10000 的整数倍。<br/>
        /// **响应**：全部成功时 `code` 为 0、`data` 为 null。部分成员成功时返回 `code` 60110（partial success），<br/>
        /// `data` 中包含 `succeeded_users`、`failed_users`、`error_detail`；应先查询 `failed_users` 的当前限额状态再重试失败成员。<br/>
        /// **相关错误码**：30045 限额数值不合法（须为非负整数且未超过系统上限）；60100 `trae_model_quota_type` 与企业当前计算模式不匹配；<br/>
        /// 60101 企业未开启共享额度池却传入了 `basic_quota`；60102 额度配置粒度冲突（`all` 应传 `total_excess_quota`，`per_model` 应传 `trae_model_excess_quota`）；<br/>
        /// 60103 模型展示名不存在；60110 部分成功。
        /// </summary>
        /// <param name="emails">
        /// 条件必填。目标成员的邮箱列表，与 `user_ids` 至少传入一个。可通过"获取成员列表"接口获取。
        /// </param>
        /// <param name="userIds">
        /// 条件必填。目标成员的 ID 列表，与 `emails` 至少传入一个。可通过"获取成员列表"接口获取。
        /// </param>
        /// <param name="traeModelQuotaType">
        /// 企业当前对 TRAE 内置模型采用的用量计算模式：<br/>
        /// - `token`：按 Token 计，仅对旧企业版套餐有效。<br/>
        /// - `price`：按金额计（单位：元），仅对新企业版套餐有效。
        /// </param>
        /// <param name="basicQuota">
        /// 成员可用的基础会话额度。取值范围 [0, 企业整体限额]，`0` 表示不设置限额。<br/>
        /// 该额度来自共享额度池，仅对旗舰版套餐和 TRAE 内置模型生效；企业未开启共享额度池时传入将返回 60101。
        /// </param>
        /// <param name="totalExcessQuota">
        /// 成员使用 TRAE 内置模型时可用的全部模型总超额会话额度。取值范围 [0, 9999999998]，`0` 表示不设置限额。<br/>
        /// 仅当 `quota_granularity` 为 `all` 时有效；与 `trae_model_excess_quota` 互斥。
        /// </param>
        /// <param name="traeModelExcessQuota">
        /// 成员使用 TRAE 内置模型时，指定单个模型可用的超额会话额度。仅当 `quota_granularity` 为 `per_model` 时有效；<br/>
        /// 与 `total_excess_quota` 互斥；模型名不得重复。
        /// </param>
        /// <param name="customModelExcessQuota">
        /// 成员使用企业内置模型时可用的额度，生效与否不受 `quota_granularity` 限制；模型名不得重复。
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        public async global::System.Threading.Tasks.Task<global::Trae.Admin.SetUserUsageQuotaResponse> SetUserUsageQuotaAsync(
            global::Trae.Admin.QuotaTraeModelQuotaType traeModelQuotaType,
            global::System.Collections.Generic.IList<string>? emails = default,
            global::System.Collections.Generic.IList<string>? userIds = default,
            long? basicQuota = default,
            long? totalExcessQuota = default,
            global::System.Collections.Generic.IList<global::Trae.Admin.QuotaTraeModelExcessQuota>? traeModelExcessQuota = default,
            global::System.Collections.Generic.IList<global::Trae.Admin.QuotaCustomModelExcessQuota>? customModelExcessQuota = default,
            global::Trae.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default)
        {
            var __request = new global::Trae.Admin.SetUserUsageQuotaRequest
            {
                Emails = emails,
                UserIds = userIds,
                TraeModelQuotaType = traeModelQuotaType,
                BasicQuota = basicQuota,
                TotalExcessQuota = totalExcessQuota,
                TraeModelExcessQuota = traeModelExcessQuota,
                CustomModelExcessQuota = customModelExcessQuota,
            };

            return await SetUserUsageQuotaAsync(
                request: __request,
                requestOptions: requestOptions,
                cancellationToken: cancellationToken).ConfigureAwait(false);
        }
    }
}