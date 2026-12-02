
#nullable enable

namespace WorkBuddy.Admin
{
    public partial class UsageClient
    {


        private static readonly global::WorkBuddy.Admin.EndPointSecurityRequirement s_QueryUsageMemberDetailSecurityRequirement0 =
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
        private static readonly global::WorkBuddy.Admin.EndPointSecurityRequirement[] s_QueryUsageMemberDetailSecurityRequirements =
            new global::WorkBuddy.Admin.EndPointSecurityRequirement[]
            {                s_QueryUsageMemberDetailSecurityRequirement0,
            };
        partial void PrepareQueryUsageMemberDetailArguments(
            global::System.Net.Http.HttpClient httpClient,
            ref string enterpriseId,
            global::WorkBuddy.Admin.QueryUsageMemberDetailRequest request);
        partial void PrepareQueryUsageMemberDetailRequest(
            global::System.Net.Http.HttpClient httpClient,
            global::System.Net.Http.HttpRequestMessage httpRequestMessage,
            string enterpriseId,
            global::WorkBuddy.Admin.QueryUsageMemberDetailRequest request);
        partial void ProcessQueryUsageMemberDetailResponse(
            global::System.Net.Http.HttpClient httpClient,
            global::System.Net.Http.HttpResponseMessage httpResponseMessage);

        partial void ProcessQueryUsageMemberDetailResponseContent(
            global::System.Net.Http.HttpClient httpClient,
            global::System.Net.Http.HttpResponseMessage httpResponseMessage,
            ref string content);

        /// <summary>
        /// 用量明细查询<br/>
        /// **适用版本**<br/>
        /// | 企业类型 | 版本支持 | 域名 |<br/>
        /// |---|---|---|<br/>
        /// | SAAS 旗舰版 | v5.0.0 起支持 | https://api.copilot.tencent.com |<br/>
        /// | VPC 专享版 | v5.0.0 起支持 | {enterpriseId}.copilot.qq.com |<br/>
        /// | 私有化 | v5.0.0 起支持 | 私有化域名 |<br/>
        /// 按事件逐条查询企业成员的用量明细，每条记录包含成员、模型、客户端、消耗 credit、使用时间等信息。<br/>
        /// 分页支持两种模式，由请求体 `version` 字段切换，二者不可混用：<br/>
        /// - **兼容模式（默认）**：不传 `version` 或传 `0`/`1`，用 `pageNum`/`pageSize` 按页码翻页。<br/>
        /// - **游标模式**：传 `version=2`，用 `pageToken`/`nextPageToken` 游标翻页拉取全量明细——首页 `pageToken` 留空，之后传上一页返回的 `nextPageToken`，为空即表示已拉完。该模式支持 `principalTypes` 过滤，但 `totalCount` 仅为当前页条数；`startTime` 不早于 90 天前，单次查询跨度不超过 31 天（覆盖更长区间请分段查询）。
        /// </summary>
        /// <param name="enterpriseId"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::WorkBuddy.Admin.ApiException"></exception>
        public async global::System.Threading.Tasks.Task<global::WorkBuddy.Admin.AllOf<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.QueryUsageMemberDetailResponse2>> QueryUsageMemberDetailAsync(
            string enterpriseId,

            global::WorkBuddy.Admin.QueryUsageMemberDetailRequest request,
            global::WorkBuddy.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default)
        {
            var __response = await QueryUsageMemberDetailAsResponseAsync(
                enterpriseId: enterpriseId,

                request: request,
                requestOptions: requestOptions,
                cancellationToken: cancellationToken
            ).ConfigureAwait(false);

            return __response.Body;
        }
        /// <summary>
        /// 用量明细查询<br/>
        /// **适用版本**<br/>
        /// | 企业类型 | 版本支持 | 域名 |<br/>
        /// |---|---|---|<br/>
        /// | SAAS 旗舰版 | v5.0.0 起支持 | https://api.copilot.tencent.com |<br/>
        /// | VPC 专享版 | v5.0.0 起支持 | {enterpriseId}.copilot.qq.com |<br/>
        /// | 私有化 | v5.0.0 起支持 | 私有化域名 |<br/>
        /// 按事件逐条查询企业成员的用量明细，每条记录包含成员、模型、客户端、消耗 credit、使用时间等信息。<br/>
        /// 分页支持两种模式，由请求体 `version` 字段切换，二者不可混用：<br/>
        /// - **兼容模式（默认）**：不传 `version` 或传 `0`/`1`，用 `pageNum`/`pageSize` 按页码翻页。<br/>
        /// - **游标模式**：传 `version=2`，用 `pageToken`/`nextPageToken` 游标翻页拉取全量明细——首页 `pageToken` 留空，之后传上一页返回的 `nextPageToken`，为空即表示已拉完。该模式支持 `principalTypes` 过滤，但 `totalCount` 仅为当前页条数；`startTime` 不早于 90 天前，单次查询跨度不超过 31 天（覆盖更长区间请分段查询）。
        /// </summary>
        /// <param name="enterpriseId"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::WorkBuddy.Admin.ApiException"></exception>
        public async global::System.Threading.Tasks.Task<global::WorkBuddy.Admin.AutoSDKHttpResponse<global::WorkBuddy.Admin.AllOf<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.QueryUsageMemberDetailResponse2>>> QueryUsageMemberDetailAsResponseAsync(
            string enterpriseId,

            global::WorkBuddy.Admin.QueryUsageMemberDetailRequest request,
            global::WorkBuddy.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default)
        {
            request = request ?? throw new global::System.ArgumentNullException(nameof(request));

            PrepareArguments(
                client: HttpClient);
            PrepareQueryUsageMemberDetailArguments(
                httpClient: HttpClient,
                enterpriseId: ref enterpriseId,
                request: request);


            var __authorizations = global::WorkBuddy.Admin.EndPointSecurityResolver.ResolveAuthorizations(
                availableAuthorizations: Authorizations,
                securityRequirements: s_QueryUsageMemberDetailSecurityRequirements,
                operationName: "QueryUsageMemberDetailAsync");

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
                                path: $"/enterprises/{(global::AdminCli.Core.Http.PathSegment.Escape(enterpriseId))}/openapi/usage/members/detail",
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
                PrepareQueryUsageMemberDetailRequest(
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
                                operationId: "QueryUsageMemberDetail",
                                methodName: "QueryUsageMemberDetailAsync",
                                pathTemplate: "$\"/enterprises/{enterpriseId}/openapi/usage/members/detail\"",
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
                                operationId: "QueryUsageMemberDetail",
                                methodName: "QueryUsageMemberDetailAsync",
                                pathTemplate: "$\"/enterprises/{enterpriseId}/openapi/usage/members/detail\"",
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
                                operationId: "QueryUsageMemberDetail",
                                methodName: "QueryUsageMemberDetailAsync",
                                pathTemplate: "$\"/enterprises/{enterpriseId}/openapi/usage/members/detail\"",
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
                ProcessQueryUsageMemberDetailResponse(
                    httpClient: HttpClient,
                    httpResponseMessage: __response);
                if (__response.IsSuccessStatusCode)
                {
                    await global::WorkBuddy.Admin.AutoSDKRequestOptionsSupport.OnAfterSuccessAsync(
                            clientOptions: Options,
                            context: global::WorkBuddy.Admin.AutoSDKRequestOptionsSupport.CreateHookContext(
                                operationId: "QueryUsageMemberDetail",
                                methodName: "QueryUsageMemberDetailAsync",
                                pathTemplate: "$\"/enterprises/{enterpriseId}/openapi/usage/members/detail\"",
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
                                operationId: "QueryUsageMemberDetail",
                                methodName: "QueryUsageMemberDetailAsync",
                                pathTemplate: "$\"/enterprises/{enterpriseId}/openapi/usage/members/detail\"",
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
                            // 参数错误，常见场景：  - `BATCH_SIZE_EXCEEDED`：pageSize 超过上限 1000； - 时间格式错误：startTime / endTime 非 RFC3339 / DateTime / DateOnly 格式，或出现重复拼接； - 无效 userId：userIds 中存在非 UUID 格式的元素； - version=2 时 startTime 早于今天往前 90 天； - version=2 时时间跨度超过 31 个日历日。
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
                                ProcessQueryUsageMemberDetailResponseContent(
                                    httpClient: HttpClient,
                                    httpResponseMessage: __response,
                                    content: ref __content);

                                try
                                {
                                    __response.EnsureSuccessStatusCode();

                                    var __value = global::WorkBuddy.Admin.AllOf<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.QueryUsageMemberDetailResponse2>.FromJson(__content, JsonSerializerContext) ??
                                        throw new global::System.InvalidOperationException($"Response deserialization failed for \"{__content}\" ");
                                    return new global::WorkBuddy.Admin.AutoSDKHttpResponse<global::WorkBuddy.Admin.AllOf<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.QueryUsageMemberDetailResponse2>>(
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

                                    var __value = await global::WorkBuddy.Admin.AllOf<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.QueryUsageMemberDetailResponse2>.FromJsonStreamAsync(__content, JsonSerializerContext).ConfigureAwait(false) ??
                                        throw new global::System.InvalidOperationException("Response deserialization failed.");
                                    return new global::WorkBuddy.Admin.AutoSDKHttpResponse<global::WorkBuddy.Admin.AllOf<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.QueryUsageMemberDetailResponse2>>(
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
        /// 用量明细查询<br/>
        /// **适用版本**<br/>
        /// | 企业类型 | 版本支持 | 域名 |<br/>
        /// |---|---|---|<br/>
        /// | SAAS 旗舰版 | v5.0.0 起支持 | https://api.copilot.tencent.com |<br/>
        /// | VPC 专享版 | v5.0.0 起支持 | {enterpriseId}.copilot.qq.com |<br/>
        /// | 私有化 | v5.0.0 起支持 | 私有化域名 |<br/>
        /// 按事件逐条查询企业成员的用量明细，每条记录包含成员、模型、客户端、消耗 credit、使用时间等信息。<br/>
        /// 分页支持两种模式，由请求体 `version` 字段切换，二者不可混用：<br/>
        /// - **兼容模式（默认）**：不传 `version` 或传 `0`/`1`，用 `pageNum`/`pageSize` 按页码翻页。<br/>
        /// - **游标模式**：传 `version=2`，用 `pageToken`/`nextPageToken` 游标翻页拉取全量明细——首页 `pageToken` 留空，之后传上一页返回的 `nextPageToken`，为空即表示已拉完。该模式支持 `principalTypes` 过滤，但 `totalCount` 仅为当前页条数；`startTime` 不早于 90 天前，单次查询跨度不超过 31 天（覆盖更长区间请分段查询）。
        /// </summary>
        /// <param name="enterpriseId"></param>
        /// <param name="timeRange">
        /// 查询时间范围（必填）。支持 RFC3339 / DateTime / DateOnly 三种格式。version=2 时：startTime 不可早于今天往前 90 天，且 startTime~endTime 跨度不超过 31 个日历日。
        /// </param>
        /// <param name="departmentIds">
        /// Example: [dept-001]
        /// </param>
        /// <param name="userIds">
        /// Example: [8c3f1c1a-9c5d-4e0a-9f7a-1e1f2d3a4b5c]
        /// </param>
        /// <param name="oneidAliasIds">
        /// OneID alias ID 列表（OneID 控制台「用户ID」列）。与 userIds、userNames 互斥。空白项会先被忽略，忽略后为空则视为未传，不触发互斥。命中后按 WorkBuddy userId 处理，出参 userId 为 WB 用户 UUID。换不出用户、或换出的人已不是本企业成员（如已移除）都算未命中，记入 invalidOneidAliasIds 或失败列表；全部未命中返回空结果，不会退化为全量。企业未接入 OneID 时返回业务码 10118。<br/>
        /// Example: [2e9ab64edad74b8caa31fa5272d7ab67]
        /// </param>
        /// <param name="eventTypes">
        /// Example: [chat.completion, inline.completion]
        /// </param>
        /// <param name="principalTypes">
        /// 仅旧分页模式 version=0/1 支持；version=2 不支持，传入会返回 400<br/>
        /// Example: [user]
        /// </param>
        /// <param name="pageNum">
        /// 【V1 专用】页码，从 1 开始；version=2 时忽略<br/>
        /// Default Value: 1<br/>
        /// Example: 1
        /// </param>
        /// <param name="pageSize">
        /// 每页大小，最大 1000，超出返回 400（BATCH_SIZE_EXCEEDED）；V1/V2 均生效<br/>
        /// Default Value: 100<br/>
        /// Example: 100
        /// </param>
        /// <param name="groupId">
        /// 按用户组过滤（可选）<br/>
        /// Example: g-7f6a8b
        /// </param>
        /// <param name="version">
        /// 分页模式：0/1=兼容模式（pageNum/pageSize 翻页）；2=游标模式（pageToken/nextPageToken 翻页，可拉全量）<br/>
        /// Default Value: 0<br/>
        /// Example: 2
        /// </param>
        /// <param name="pageToken">
        /// 【V2 专用】游标。首页留空；后续请求填上一页响应返回的 nextPageToken
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        public async global::System.Threading.Tasks.Task<global::WorkBuddy.Admin.AllOf<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.QueryUsageMemberDetailResponse2>> QueryUsageMemberDetailAsync(
            string enterpriseId,
            global::WorkBuddy.Admin.QueryUsageMemberDetailRequestTimeRange timeRange,
            global::System.Collections.Generic.IList<string>? departmentIds = default,
            global::System.Collections.Generic.IList<string>? userIds = default,
            global::System.Collections.Generic.IList<string>? oneidAliasIds = default,
            global::System.Collections.Generic.IList<string>? eventTypes = default,
            global::System.Collections.Generic.IList<global::WorkBuddy.Admin.QueryUsageMemberDetailRequestPrincipalType>? principalTypes = default,
            int? pageNum = default,
            int? pageSize = default,
            string? groupId = default,
            int? version = default,
            string? pageToken = default,
            global::WorkBuddy.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default)
        {
            var __request = new global::WorkBuddy.Admin.QueryUsageMemberDetailRequest
            {
                TimeRange = timeRange,
                DepartmentIds = departmentIds,
                UserIds = userIds,
                OneidAliasIds = oneidAliasIds,
                EventTypes = eventTypes,
                PrincipalTypes = principalTypes,
                PageNum = pageNum,
                PageSize = pageSize,
                GroupId = groupId,
                Version = version,
                PageToken = pageToken,
            };

            return await QueryUsageMemberDetailAsync(
                enterpriseId: enterpriseId,
                request: __request,
                requestOptions: requestOptions,
                cancellationToken: cancellationToken).ConfigureAwait(false);
        }
    }
}