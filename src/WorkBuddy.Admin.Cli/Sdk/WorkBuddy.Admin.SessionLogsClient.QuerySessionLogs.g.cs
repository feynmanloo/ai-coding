
#nullable enable

namespace WorkBuddy.Admin
{
    public partial class SessionLogsClient
    {


        private static readonly global::WorkBuddy.Admin.EndPointSecurityRequirement s_QuerySessionLogsSecurityRequirement0 =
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
        private static readonly global::WorkBuddy.Admin.EndPointSecurityRequirement[] s_QuerySessionLogsSecurityRequirements =
            new global::WorkBuddy.Admin.EndPointSecurityRequirement[]
            {                s_QuerySessionLogsSecurityRequirement0,
            };
        partial void PrepareQuerySessionLogsArguments(
            global::System.Net.Http.HttpClient httpClient,
            ref string enterpriseId,
            global::WorkBuddy.Admin.QuerySessionLogsRequest request);
        partial void PrepareQuerySessionLogsRequest(
            global::System.Net.Http.HttpClient httpClient,
            global::System.Net.Http.HttpRequestMessage httpRequestMessage,
            string enterpriseId,
            global::WorkBuddy.Admin.QuerySessionLogsRequest request);
        partial void ProcessQuerySessionLogsResponse(
            global::System.Net.Http.HttpClient httpClient,
            global::System.Net.Http.HttpResponseMessage httpResponseMessage);

        partial void ProcessQuerySessionLogsResponseContent(
            global::System.Net.Http.HttpClient httpClient,
            global::System.Net.Http.HttpResponseMessage httpResponseMessage,
            ref string content);

        /// <summary>
        /// 筛选对话日志列表<br/>
        /// &gt; **说明**：本接口后期将会下线，建议使用「可观测」域的「查询对话 Trace 列表」<br/>
        /// &gt; （`POST /enterprises/{enterpriseId}/openapi/observability/traces/query`），<br/>
        /// &gt; 按会话维度查询可使用「查询会话列表」（`POST /enterprises/{enterpriseId}/openapi/observability/sessions/query`）。<br/>
        /// &gt; 迁移说明见文档开头「迁移建议」。<br/>
        /// **适用版本**<br/>
        /// | 企业类型 | 版本支持 | 域名 |<br/>
        /// |---|---|---|<br/>
        /// | SAAS 旗舰版 | v5.20.0 起支持 | https://api.copilot.tencent.com |<br/>
        /// | VPC 专享版 | v5.20.0 起支持 | {enterpriseId}.copilot.qq.com |<br/>
        /// | 私有化 | v5.20.0 起支持 | 私有化域名 |<br/>
        /// 分页查询企业内的对话日志明细，每条记录对应一次请求，包含会话请求 ID、输入内容摘要、<br/>
        /// 模型名称、操作端、请求人与请求时间。返回结果与管理后台「日志管理 → 对话日志」逐条一致。<br/>
        /// **筛选条件组合规则**<br/>
        /// - 不同字段之间是 **AND**（交集，条件越多结果越少）；<br/>
        /// - 同一字段的多个取值之间是 **OR**（并集，取值越多结果越多）；<br/>
        /// - `filter` 内任一字段**缺省或传空数组，一律视为不按该维度筛选**，不会报错。<br/>
        /// **时间范围**<br/>
        /// - `timeRange` 可整体省略；省略时服务端按 `[开启采集时间, 当前时间]` 合成默认区间；<br/>
        /// - `startTime` / `endTime` 必须**同时提供或同时省略**，只给一个返回 400；<br/>
        /// - 有效区间会被**静默收窄**到 `[max(开启采集时间, 当前时间 - 保留天数), 当前时间]`。<br/>
        ///   若收窄后区间为空（例如查询区间早于开启采集时间），返回 `total: 0` 与空列表，HTTP 状态码仍为 **200**。<br/>
        /// **查询指定会话**<br/>
        /// 本接口不提供按会话 ID 精确筛选的独立字段。把会话请求 ID 传入 `filter.keyword` 即可<br/>
        /// —— 该字段的模糊匹配已覆盖 `conversationRequestId` 列，与管理后台搜索框行为一致。<br/>
        /// **导出**<br/>
        /// 本域不提供导出接口。程序化调用方可通过翻页拉取全量数据。
        /// </summary>
        /// <param name="enterpriseId">
        /// Example: 1234567890
        /// </param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::WorkBuddy.Admin.ApiException"></exception>
        public async global::System.Threading.Tasks.Task<global::WorkBuddy.Admin.AllOf<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.QuerySessionLogsResponse2>> QuerySessionLogsAsync(
            string enterpriseId,

            global::WorkBuddy.Admin.QuerySessionLogsRequest request,
            global::WorkBuddy.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default)
        {
            var __response = await QuerySessionLogsAsResponseAsync(
                enterpriseId: enterpriseId,

                request: request,
                requestOptions: requestOptions,
                cancellationToken: cancellationToken
            ).ConfigureAwait(false);

            return __response.Body;
        }
        /// <summary>
        /// 筛选对话日志列表<br/>
        /// &gt; **说明**：本接口后期将会下线，建议使用「可观测」域的「查询对话 Trace 列表」<br/>
        /// &gt; （`POST /enterprises/{enterpriseId}/openapi/observability/traces/query`），<br/>
        /// &gt; 按会话维度查询可使用「查询会话列表」（`POST /enterprises/{enterpriseId}/openapi/observability/sessions/query`）。<br/>
        /// &gt; 迁移说明见文档开头「迁移建议」。<br/>
        /// **适用版本**<br/>
        /// | 企业类型 | 版本支持 | 域名 |<br/>
        /// |---|---|---|<br/>
        /// | SAAS 旗舰版 | v5.20.0 起支持 | https://api.copilot.tencent.com |<br/>
        /// | VPC 专享版 | v5.20.0 起支持 | {enterpriseId}.copilot.qq.com |<br/>
        /// | 私有化 | v5.20.0 起支持 | 私有化域名 |<br/>
        /// 分页查询企业内的对话日志明细，每条记录对应一次请求，包含会话请求 ID、输入内容摘要、<br/>
        /// 模型名称、操作端、请求人与请求时间。返回结果与管理后台「日志管理 → 对话日志」逐条一致。<br/>
        /// **筛选条件组合规则**<br/>
        /// - 不同字段之间是 **AND**（交集，条件越多结果越少）；<br/>
        /// - 同一字段的多个取值之间是 **OR**（并集，取值越多结果越多）；<br/>
        /// - `filter` 内任一字段**缺省或传空数组，一律视为不按该维度筛选**，不会报错。<br/>
        /// **时间范围**<br/>
        /// - `timeRange` 可整体省略；省略时服务端按 `[开启采集时间, 当前时间]` 合成默认区间；<br/>
        /// - `startTime` / `endTime` 必须**同时提供或同时省略**，只给一个返回 400；<br/>
        /// - 有效区间会被**静默收窄**到 `[max(开启采集时间, 当前时间 - 保留天数), 当前时间]`。<br/>
        ///   若收窄后区间为空（例如查询区间早于开启采集时间），返回 `total: 0` 与空列表，HTTP 状态码仍为 **200**。<br/>
        /// **查询指定会话**<br/>
        /// 本接口不提供按会话 ID 精确筛选的独立字段。把会话请求 ID 传入 `filter.keyword` 即可<br/>
        /// —— 该字段的模糊匹配已覆盖 `conversationRequestId` 列，与管理后台搜索框行为一致。<br/>
        /// **导出**<br/>
        /// 本域不提供导出接口。程序化调用方可通过翻页拉取全量数据。
        /// </summary>
        /// <param name="enterpriseId">
        /// Example: 1234567890
        /// </param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::WorkBuddy.Admin.ApiException"></exception>
        public async global::System.Threading.Tasks.Task<global::WorkBuddy.Admin.AutoSDKHttpResponse<global::WorkBuddy.Admin.AllOf<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.QuerySessionLogsResponse2>>> QuerySessionLogsAsResponseAsync(
            string enterpriseId,

            global::WorkBuddy.Admin.QuerySessionLogsRequest request,
            global::WorkBuddy.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default)
        {
            request = request ?? throw new global::System.ArgumentNullException(nameof(request));

            PrepareArguments(
                client: HttpClient);
            PrepareQuerySessionLogsArguments(
                httpClient: HttpClient,
                enterpriseId: ref enterpriseId,
                request: request);


            var __authorizations = global::WorkBuddy.Admin.EndPointSecurityResolver.ResolveAuthorizations(
                availableAuthorizations: Authorizations,
                securityRequirements: s_QuerySessionLogsSecurityRequirements,
                operationName: "QuerySessionLogsAsync");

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
                supportsRetry: true);

            global::System.Net.Http.HttpRequestMessage __CreateHttpRequest()
            {

                            var __pathBuilder = new global::WorkBuddy.Admin.PathBuilder(
                                path: $"/enterprises/{(global::AdminCli.Core.Http.PathSegment.Escape(enterpriseId))}/openapi/session-logs/query",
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
                            var __httpRequestContentBody = request.ToJson(JsonSerializerContext);
                            var __httpRequestContent = new global::System.Net.Http.StringContent(
                                content: __httpRequestContentBody,
                                encoding: global::System.Text.Encoding.UTF8,
                                mediaType: "application/json");
                            __httpRequest.Content = __httpRequestContent;
                global::WorkBuddy.Admin.AutoSDKRequestOptionsSupport.ApplyHeaders(
                    request: __httpRequest,
                    clientHeaders: Options.Headers,
                    requestHeaders: requestOptions?.Headers);

                PrepareRequest(
                    client: HttpClient,
                    request: __httpRequest);
                PrepareQuerySessionLogsRequest(
                    httpClient: HttpClient,
                    httpRequestMessage: __httpRequest,
                    enterpriseId: enterpriseId!,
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
                                operationId: "QuerySessionLogs",
                                methodName: "QuerySessionLogsAsync",
                                pathTemplate: "$\"/enterprises/{enterpriseId}/openapi/session-logs/query\"",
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
                                operationId: "QuerySessionLogs",
                                methodName: "QuerySessionLogsAsync",
                                pathTemplate: "$\"/enterprises/{enterpriseId}/openapi/session-logs/query\"",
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
                                operationId: "QuerySessionLogs",
                                methodName: "QuerySessionLogsAsync",
                                pathTemplate: "$\"/enterprises/{enterpriseId}/openapi/session-logs/query\"",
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
                ProcessQuerySessionLogsResponse(
                    httpClient: HttpClient,
                    httpResponseMessage: __response);
                if (__response.IsSuccessStatusCode)
                {
                    await global::WorkBuddy.Admin.AutoSDKRequestOptionsSupport.OnAfterSuccessAsync(
                            clientOptions: Options,
                            context: global::WorkBuddy.Admin.AutoSDKRequestOptionsSupport.CreateHookContext(
                                operationId: "QuerySessionLogs",
                                methodName: "QuerySessionLogsAsync",
                                pathTemplate: "$\"/enterprises/{enterpriseId}/openapi/session-logs/query\"",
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
                                operationId: "QuerySessionLogs",
                                methodName: "QuerySessionLogsAsync",
                                pathTemplate: "$\"/enterprises/{enterpriseId}/openapi/session-logs/query\"",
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
                            // 参数错误（时间格式非法、只提供半个时间范围、pageSize 超限、筛选取值超过 20 个、orderBy 字段不在白名单等）
                            if ((int)__response.StatusCode == 400)
                            {
                                string? __content_400 = null;
                                global::System.Exception? __exception_400 = null;
                                global::WorkBuddy.Admin.CommonResponse? __value_400 = null;
                                try
                                {
                                    if (__effectiveReadResponseAsString)
                                    {
                                        __content_400 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);
                                        __value_400 = global::WorkBuddy.Admin.CommonResponse.FromJson(__content_400, JsonSerializerContext);
                                    }
                                    else
                                    {
                                        __content_400 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);

                                        __value_400 = global::WorkBuddy.Admin.CommonResponse.FromJson(__content_400, JsonSerializerContext);
                                    }
                                }
                                catch (global::System.Exception __ex)
                                {
                                    __exception_400 = __ex;
                                }


                                throw global::WorkBuddy.Admin.ApiException<global::WorkBuddy.Admin.CommonResponse>.Create(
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
                            // 无权限（个人账号不支持对话日志），或该企业尚未开启对话日志采集
                            if ((int)__response.StatusCode == 403)
                            {
                                string? __content_403 = null;
                                global::System.Exception? __exception_403 = null;
                                global::WorkBuddy.Admin.CommonResponse? __value_403 = null;
                                try
                                {
                                    if (__effectiveReadResponseAsString)
                                    {
                                        __content_403 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);
                                        __value_403 = global::WorkBuddy.Admin.CommonResponse.FromJson(__content_403, JsonSerializerContext);
                                    }
                                    else
                                    {
                                        __content_403 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);

                                        __value_403 = global::WorkBuddy.Admin.CommonResponse.FromJson(__content_403, JsonSerializerContext);
                                    }
                                }
                                catch (global::System.Exception __ex)
                                {
                                    __exception_403 = __ex;
                                }


                                throw global::WorkBuddy.Admin.ApiException<global::WorkBuddy.Admin.CommonResponse>.Create(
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
                                ProcessQuerySessionLogsResponseContent(
                                    httpClient: HttpClient,
                                    httpResponseMessage: __response,
                                    content: ref __content);

                                try
                                {
                                    __response.EnsureSuccessStatusCode();

                                    var __value = global::WorkBuddy.Admin.AllOf<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.QuerySessionLogsResponse2>.FromJson(__content, JsonSerializerContext) ??
                                        throw new global::System.InvalidOperationException($"Response deserialization failed for \"{__content}\" ");
                                    return new global::WorkBuddy.Admin.AutoSDKHttpResponse<global::WorkBuddy.Admin.AllOf<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.QuerySessionLogsResponse2>>(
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

                                    var __value = await global::WorkBuddy.Admin.AllOf<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.QuerySessionLogsResponse2>.FromJsonStreamAsync(__content, JsonSerializerContext).ConfigureAwait(false) ??
                                        throw new global::System.InvalidOperationException("Response deserialization failed.");
                                    return new global::WorkBuddy.Admin.AutoSDKHttpResponse<global::WorkBuddy.Admin.AllOf<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.QuerySessionLogsResponse2>>(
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
        /// 筛选对话日志列表<br/>
        /// &gt; **说明**：本接口后期将会下线，建议使用「可观测」域的「查询对话 Trace 列表」<br/>
        /// &gt; （`POST /enterprises/{enterpriseId}/openapi/observability/traces/query`），<br/>
        /// &gt; 按会话维度查询可使用「查询会话列表」（`POST /enterprises/{enterpriseId}/openapi/observability/sessions/query`）。<br/>
        /// &gt; 迁移说明见文档开头「迁移建议」。<br/>
        /// **适用版本**<br/>
        /// | 企业类型 | 版本支持 | 域名 |<br/>
        /// |---|---|---|<br/>
        /// | SAAS 旗舰版 | v5.20.0 起支持 | https://api.copilot.tencent.com |<br/>
        /// | VPC 专享版 | v5.20.0 起支持 | {enterpriseId}.copilot.qq.com |<br/>
        /// | 私有化 | v5.20.0 起支持 | 私有化域名 |<br/>
        /// 分页查询企业内的对话日志明细，每条记录对应一次请求，包含会话请求 ID、输入内容摘要、<br/>
        /// 模型名称、操作端、请求人与请求时间。返回结果与管理后台「日志管理 → 对话日志」逐条一致。<br/>
        /// **筛选条件组合规则**<br/>
        /// - 不同字段之间是 **AND**（交集，条件越多结果越少）；<br/>
        /// - 同一字段的多个取值之间是 **OR**（并集，取值越多结果越多）；<br/>
        /// - `filter` 内任一字段**缺省或传空数组，一律视为不按该维度筛选**，不会报错。<br/>
        /// **时间范围**<br/>
        /// - `timeRange` 可整体省略；省略时服务端按 `[开启采集时间, 当前时间]` 合成默认区间；<br/>
        /// - `startTime` / `endTime` 必须**同时提供或同时省略**，只给一个返回 400；<br/>
        /// - 有效区间会被**静默收窄**到 `[max(开启采集时间, 当前时间 - 保留天数), 当前时间]`。<br/>
        ///   若收窄后区间为空（例如查询区间早于开启采集时间），返回 `total: 0` 与空列表，HTTP 状态码仍为 **200**。<br/>
        /// **查询指定会话**<br/>
        /// 本接口不提供按会话 ID 精确筛选的独立字段。把会话请求 ID 传入 `filter.keyword` 即可<br/>
        /// —— 该字段的模糊匹配已覆盖 `conversationRequestId` 列，与管理后台搜索框行为一致。<br/>
        /// **导出**<br/>
        /// 本域不提供导出接口。程序化调用方可通过翻页拉取全量数据。
        /// </summary>
        /// <param name="enterpriseId">
        /// Example: 1234567890
        /// </param>
        /// <param name="timeRange">
        /// 查询时间范围（可整体省略）。省略时按 [开启采集时间, 当前时间] 合成。
        /// </param>
        /// <param name="filter">
        /// 筛选条件（可整体省略）。任一字段缺省或传空数组均视为不按该维度筛选。
        /// </param>
        /// <param name="orderBy">
        /// 排序规则，格式 `字段:方向`，多字段以逗号分隔。允许字段：startTime、userName；允许方向：asc、desc。默认 startTime:desc<br/>
        /// Example: startTime:desc
        /// </param>
        /// <param name="pageNum">
        /// 页码（从 1 开始），不传默认 1<br/>
        /// Default Value: 1<br/>
        /// Example: 1
        /// </param>
        /// <param name="pageSize">
        /// 每页大小，不传默认 20，最大 100，超出返回 400<br/>
        /// Default Value: 20<br/>
        /// Example: 20
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        public async global::System.Threading.Tasks.Task<global::WorkBuddy.Admin.AllOf<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.QuerySessionLogsResponse2>> QuerySessionLogsAsync(
            string enterpriseId,
            global::WorkBuddy.Admin.QuerySessionLogsRequestTimeRange? timeRange = default,
            global::WorkBuddy.Admin.QuerySessionLogsRequestFilter? filter = default,
            string? orderBy = default,
            int? pageNum = default,
            int? pageSize = default,
            global::WorkBuddy.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default)
        {
            var __request = new global::WorkBuddy.Admin.QuerySessionLogsRequest
            {
                TimeRange = timeRange,
                Filter = filter,
                OrderBy = orderBy,
                PageNum = pageNum,
                PageSize = pageSize,
            };

            return await QuerySessionLogsAsync(
                enterpriseId: enterpriseId,
                request: __request,
                requestOptions: requestOptions,
                cancellationToken: cancellationToken).ConfigureAwait(false);
        }
    }
}