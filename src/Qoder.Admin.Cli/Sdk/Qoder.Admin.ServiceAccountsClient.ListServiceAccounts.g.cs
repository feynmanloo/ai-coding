
#nullable enable

namespace Qoder.Admin
{
    public partial class ServiceAccountsClient
    {


        private static readonly global::Qoder.Admin.EndPointSecurityRequirement s_ListServiceAccountsSecurityRequirement0 =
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
        private static readonly global::Qoder.Admin.EndPointSecurityRequirement[] s_ListServiceAccountsSecurityRequirements =
            new global::Qoder.Admin.EndPointSecurityRequirement[]
            {                s_ListServiceAccountsSecurityRequirement0,
            };
        partial void PrepareListServiceAccountsArguments(
            global::System.Net.Http.HttpClient httpClient,
            ref string organizationId,
            ref global::System.DateTime? periodStart,
            ref global::System.DateTime? periodEnd,
            ref global::Qoder.Admin.ListServiceAccountsStatus? status,
            ref string? keyword,
            ref int? maxResults,
            ref string? nextToken);
        partial void PrepareListServiceAccountsRequest(
            global::System.Net.Http.HttpClient httpClient,
            global::System.Net.Http.HttpRequestMessage httpRequestMessage,
            string organizationId,
            global::System.DateTime? periodStart,
            global::System.DateTime? periodEnd,
            global::Qoder.Admin.ListServiceAccountsStatus? status,
            string? keyword,
            int? maxResults,
            string? nextToken);
        partial void ProcessListServiceAccountsResponse(
            global::System.Net.Http.HttpClient httpClient,
            global::System.Net.Http.HttpResponseMessage httpResponseMessage);

        partial void ProcessListServiceAccountsResponseContent(
            global::System.Net.Http.HttpClient httpClient,
            global::System.Net.Http.HttpResponseMessage httpResponseMessage,
            ref string content);

        /// <summary>
        /// 列出服务账号<br/>
        /// 分页列出服务账号，并返回所选账期的 Credits 用量与上限（服务账号 API 与用量 API「按账期列出服务账号」两处文档描述同一接口，此处为两者参数与字段的并集）。使用组织 API Key 认证；组织需开通服务账号能力。<br/>
        /// - 未指定 `periodStart` 和 `periodEnd` 时，自动选择账期列表（`GET .../service-accounts/usage/periods`）中的最新一项，与管理控制台一致。如果账期列表为空，则返回账号列表、当前限额及当前账期用量，不返回 `selectedPeriod`。<br/>
        /// - `periodStart`/`periodEnd` 必须同时提供，且必须对应该组织已有的服务账号账期（原样回传账期列表中的边界，保留小数秒）；仅用于选择账期，不支持任意时间范围汇总。<br/>
        /// - 选定账期后，未传 `status` 时返回当前有效账号，以及该账期有正用量的已归档账号；指定 `status=archived` 也仅返回该账期有正用量的已归档账号。账号名称、描述和状态为当前值，不是历史快照。<br/>
        /// - `usedAmount`、`limitAmount` 为所选账期的值；历史限额缺失时 `limitAmount` 返回 `-1`。用量异步累计，可能存在短暂延迟；单个服务账号用量可能超过所设上限。此接口不替代账单结算。<br/>
        /// - 使用 `nextToken` 翻页时，保持账期、状态、关键字和 `maxResults` 不变；第一页未指定账期时，后续页请显式携带 `selectedPeriod` 中的两个边界。<br/>
        /// - 无数据时返回空数组；最后一页不返回 `nextToken`。<br/>
        /// - 仅提供一个账期边界、时间格式错误、结束时间不晚于开始时间，或账期不存在时，返回 `400 Bad Request`。<br/>
        /// - 文档差异：`periodStart`/`periodEnd` 与 `selectedPeriod` 仅在用量 API 页面列出（服务账号 API 页面仅在正文中提及）；`keyword` 不区分大小写、去除首尾空白的说明仅见服务账号 API 页面；服务账号 API 页面响应示例为完整服务账号对象，用量 API 页面示例仅展示账期用量相关字段。
        /// </summary>
        /// <param name="organizationId"></param>
        /// <param name="periodStart"></param>
        /// <param name="periodEnd"></param>
        /// <param name="status"></param>
        /// <param name="keyword"></param>
        /// <param name="maxResults">
        /// Default Value: 20
        /// </param>
        /// <param name="nextToken"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Qoder.Admin.ApiException"></exception>
        public async global::System.Threading.Tasks.Task<global::Qoder.Admin.ListServiceAccountsResponse> ListServiceAccountsAsync(
            string organizationId,
            global::System.DateTime? periodStart = default,
            global::System.DateTime? periodEnd = default,
            global::Qoder.Admin.ListServiceAccountsStatus? status = default,
            string? keyword = default,
            int? maxResults = default,
            string? nextToken = default,
            global::Qoder.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default)
        {
            var __response = await ListServiceAccountsAsResponseAsync(
                organizationId: organizationId,
                periodStart: periodStart,
                periodEnd: periodEnd,
                status: status,
                keyword: keyword,
                maxResults: maxResults,
                nextToken: nextToken,
                requestOptions: requestOptions,
                cancellationToken: cancellationToken
            ).ConfigureAwait(false);

            return __response.Body;
        }
        /// <summary>
        /// 列出服务账号<br/>
        /// 分页列出服务账号，并返回所选账期的 Credits 用量与上限（服务账号 API 与用量 API「按账期列出服务账号」两处文档描述同一接口，此处为两者参数与字段的并集）。使用组织 API Key 认证；组织需开通服务账号能力。<br/>
        /// - 未指定 `periodStart` 和 `periodEnd` 时，自动选择账期列表（`GET .../service-accounts/usage/periods`）中的最新一项，与管理控制台一致。如果账期列表为空，则返回账号列表、当前限额及当前账期用量，不返回 `selectedPeriod`。<br/>
        /// - `periodStart`/`periodEnd` 必须同时提供，且必须对应该组织已有的服务账号账期（原样回传账期列表中的边界，保留小数秒）；仅用于选择账期，不支持任意时间范围汇总。<br/>
        /// - 选定账期后，未传 `status` 时返回当前有效账号，以及该账期有正用量的已归档账号；指定 `status=archived` 也仅返回该账期有正用量的已归档账号。账号名称、描述和状态为当前值，不是历史快照。<br/>
        /// - `usedAmount`、`limitAmount` 为所选账期的值；历史限额缺失时 `limitAmount` 返回 `-1`。用量异步累计，可能存在短暂延迟；单个服务账号用量可能超过所设上限。此接口不替代账单结算。<br/>
        /// - 使用 `nextToken` 翻页时，保持账期、状态、关键字和 `maxResults` 不变；第一页未指定账期时，后续页请显式携带 `selectedPeriod` 中的两个边界。<br/>
        /// - 无数据时返回空数组；最后一页不返回 `nextToken`。<br/>
        /// - 仅提供一个账期边界、时间格式错误、结束时间不晚于开始时间，或账期不存在时，返回 `400 Bad Request`。<br/>
        /// - 文档差异：`periodStart`/`periodEnd` 与 `selectedPeriod` 仅在用量 API 页面列出（服务账号 API 页面仅在正文中提及）；`keyword` 不区分大小写、去除首尾空白的说明仅见服务账号 API 页面；服务账号 API 页面响应示例为完整服务账号对象，用量 API 页面示例仅展示账期用量相关字段。
        /// </summary>
        /// <param name="organizationId"></param>
        /// <param name="periodStart"></param>
        /// <param name="periodEnd"></param>
        /// <param name="status"></param>
        /// <param name="keyword"></param>
        /// <param name="maxResults">
        /// Default Value: 20
        /// </param>
        /// <param name="nextToken"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Qoder.Admin.ApiException"></exception>
        public async global::System.Threading.Tasks.Task<global::Qoder.Admin.AutoSDKHttpResponse<global::Qoder.Admin.ListServiceAccountsResponse>> ListServiceAccountsAsResponseAsync(
            string organizationId,
            global::System.DateTime? periodStart = default,
            global::System.DateTime? periodEnd = default,
            global::Qoder.Admin.ListServiceAccountsStatus? status = default,
            string? keyword = default,
            int? maxResults = default,
            string? nextToken = default,
            global::Qoder.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default)
        {
            PrepareArguments(
                client: HttpClient);
            PrepareListServiceAccountsArguments(
                httpClient: HttpClient,
                organizationId: ref organizationId,
                periodStart: ref periodStart,
                periodEnd: ref periodEnd,
                status: ref status,
                keyword: ref keyword,
                maxResults: ref maxResults,
                nextToken: ref nextToken);


            var __authorizations = global::Qoder.Admin.EndPointSecurityResolver.ResolveAuthorizations(
                availableAuthorizations: Authorizations,
                securityRequirements: s_ListServiceAccountsSecurityRequirements,
                operationName: "ListServiceAccountsAsync");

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
                                path: $"/v1/organizations/{(global::AdminCli.Core.Http.PathSegment.Escape(organizationId))}/service-accounts",
                                baseUri: HttpClient.BaseAddress);
                            __pathBuilder
                                .AddOptionalParameter("periodStart", periodStart?.ToString("yyyy-MM-ddTHH:mm:ssZ"))
                                .AddOptionalParameter("periodEnd", periodEnd?.ToString("yyyy-MM-ddTHH:mm:ssZ"))
                                .AddOptionalParameter("status", status?.ToValueString())
                                .AddOptionalParameter("keyword", keyword)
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
                PrepareListServiceAccountsRequest(
                    httpClient: HttpClient,
                    httpRequestMessage: __httpRequest,
                    organizationId: organizationId!,
                    periodStart: periodStart,
                    periodEnd: periodEnd,
                    status: status,
                    keyword: keyword,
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
                                operationId: "ListServiceAccounts",
                                methodName: "ListServiceAccountsAsync",
                                pathTemplate: "$\"/v1/organizations/{organizationId}/service-accounts\"",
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
                                operationId: "ListServiceAccounts",
                                methodName: "ListServiceAccountsAsync",
                                pathTemplate: "$\"/v1/organizations/{organizationId}/service-accounts\"",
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
                                operationId: "ListServiceAccounts",
                                methodName: "ListServiceAccountsAsync",
                                pathTemplate: "$\"/v1/organizations/{organizationId}/service-accounts\"",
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
                ProcessListServiceAccountsResponse(
                    httpClient: HttpClient,
                    httpResponseMessage: __response);
                if (__response.IsSuccessStatusCode)
                {
                    await global::Qoder.Admin.AutoSDKRequestOptionsSupport.OnAfterSuccessAsync(
                            clientOptions: Options,
                            context: global::Qoder.Admin.AutoSDKRequestOptionsSupport.CreateHookContext(
                                operationId: "ListServiceAccounts",
                                methodName: "ListServiceAccountsAsync",
                                pathTemplate: "$\"/v1/organizations/{organizationId}/service-accounts\"",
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
                                operationId: "ListServiceAccounts",
                                methodName: "ListServiceAccountsAsync",
                                pathTemplate: "$\"/v1/organizations/{organizationId}/service-accounts\"",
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
                                ProcessListServiceAccountsResponseContent(
                                    httpClient: HttpClient,
                                    httpResponseMessage: __response,
                                    content: ref __content);

                                try
                                {
                                    __response.EnsureSuccessStatusCode();

                                    var __value = global::Qoder.Admin.ListServiceAccountsResponse.FromJson(__content, JsonSerializerContext) ??
                                        throw new global::System.InvalidOperationException($"Response deserialization failed for \"{__content}\" ");
                                    return new global::Qoder.Admin.AutoSDKHttpResponse<global::Qoder.Admin.ListServiceAccountsResponse>(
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

                                    var __value = await global::Qoder.Admin.ListServiceAccountsResponse.FromJsonStreamAsync(__content, JsonSerializerContext).ConfigureAwait(false) ??
                                        throw new global::System.InvalidOperationException("Response deserialization failed.");
                                    return new global::Qoder.Admin.AutoSDKHttpResponse<global::Qoder.Admin.ListServiceAccountsResponse>(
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