
#nullable enable

namespace WorkBuddy.Admin
{
    public partial class ResourcesClient
    {


        private static readonly global::WorkBuddy.Admin.EndPointSecurityRequirement s_GetResourcesOverviewSecurityRequirement0 =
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
        private static readonly global::WorkBuddy.Admin.EndPointSecurityRequirement[] s_GetResourcesOverviewSecurityRequirements =
            new global::WorkBuddy.Admin.EndPointSecurityRequirement[]
            {                s_GetResourcesOverviewSecurityRequirement0,
            };
        partial void PrepareGetResourcesOverviewArguments(
            global::System.Net.Http.HttpClient httpClient,
            ref string enterpriseId);
        partial void PrepareGetResourcesOverviewRequest(
            global::System.Net.Http.HttpClient httpClient,
            global::System.Net.Http.HttpRequestMessage httpRequestMessage,
            string enterpriseId);
        partial void ProcessGetResourcesOverviewResponse(
            global::System.Net.Http.HttpClient httpClient,
            global::System.Net.Http.HttpResponseMessage httpResponseMessage);

        partial void ProcessGetResourcesOverviewResponseContent(
            global::System.Net.Http.HttpClient httpClient,
            global::System.Net.Http.HttpResponseMessage httpResponseMessage,
            ref string content);

        /// <summary>
        /// 查询企业资源额度概览<br/>
        /// **适用版本**<br/>
        /// | 企业类型 | 版本支持 | 域名 |<br/>
        /// |---|---|---|<br/>
        /// | SAAS 旗舰版 | v5.20.0 起支持 | https://api.copilot.tencent.com |<br/>
        /// | VPC 专享版 | v5.20.0 起支持 | {enterpriseId}.copilot.qq.com |<br/>
        /// | 私有化 | v5.20.0 起支持（仅返回 seat 席位） | 私有化域名 |<br/>
        /// 查询企业当前可用的积分类（credit）与席位类（license）资源额度，用于**余额预警与充值决策**。<br/>
        /// ### 资源项<br/>
        /// `items` 是可扩展列表，**不适用的资源类型不返回该项，不以全 0 代替**（全 0 会被误读为「额度已耗尽」）：<br/>
        /// | 资源类型 | unit | 返回条件 |<br/>
        /// |---|---|---|<br/>
        /// | `credit`（积分） | `credit` | 仅旗舰版 / 专享版 |<br/>
        /// | `license`（席位） | `seat` | 均返回 |<br/>
        /// 若企业无任何可识别的资源包，则不返回 `credit` 项。<br/>
        /// 席位查询失败时按「不适用」处理，同样不返回 `license` 项，且**不影响 `credit` 的返回**。<br/>
        /// ### total / used / remaining 的口径<br/>
        /// `total` 是**当前有效额度**，不是历史累计购买量。**已用完的资源包完全不参与**，<br/>
        /// 查询时即不向计量侧拉取。各来源的容量口径不同：<br/>
        /// | 包类型 | sourceType | 容量字段 |<br/>
        /// |---|---|---|<br/>
        /// | 订阅包（当期，只取一条） | `fixedPackage` | 当前周期维度（CycleCapacity） |<br/>
        /// | 加量包（逐包累加） | `additionalPackage` | 整包维度（Capacity） |<br/>
        /// | 企业赠送包（逐包累加） | `enterpriseGiftPackage` | 整包维度（Capacity） |<br/>
        /// 因此 `total` 反映企业**当前真正可用**的额度，不会把用完的历史包累计进来。<br/>
        /// ### 其他细节<br/>
        /// - **`remaining` 可作为预警与充值判断依据**；`remainingRatio` 仅作辅助展示<br/>
        ///   （`total &lt;= 0` 时为 0，负数归零）。<br/>
        /// - `sources` 为各来源拆分，**仅 credit 返回**；`license` 不返回该字段。<br/>
        /// - 待生效的包（生效时间晚于当前时间）单列在 `upcomingSources`，<br/>
        ///   **不计入当前余额**，也不参与 `total`。<br/>
        /// - `sources[].currentPeriodStart` / `currentPeriodEnd` / `resetAt` **仅订阅包返回**，<br/>
        ///   区间语义为**左闭右开**（`Start` 含、`End` 不含），`resetAt` 等于 `currentPeriodEnd`。<br/>
        /// - `sources[].effectiveAt` / `expiresAt` **仅一次性包返回**，多包聚合时<br/>
        ///   `effectiveAt` 取最早、`expiresAt` 取最晚。<br/>
        /// - 时间字段均为 RFC3339 格式（东八区）。<br/>
        /// ### 错误处理<br/>
        /// 查询积分类资源失败时**返回 5xx 而非降级为 0**：本接口用于余额预警，<br/>
        /// 把「查询失败」渲染成「额度用尽」会触发误报警，客户据此充值比查询失败更糟。
        /// </summary>
        /// <param name="enterpriseId">
        /// Example: enterpriseID
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::WorkBuddy.Admin.ApiException"></exception>
        public async global::System.Threading.Tasks.Task<global::WorkBuddy.Admin.AllOf<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.GetResourcesOverviewResponse2>> GetResourcesOverviewAsync(
            string enterpriseId,
            global::WorkBuddy.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default)
        {
            var __response = await GetResourcesOverviewAsResponseAsync(
                enterpriseId: enterpriseId,
                requestOptions: requestOptions,
                cancellationToken: cancellationToken
            ).ConfigureAwait(false);

            return __response.Body;
        }
        /// <summary>
        /// 查询企业资源额度概览<br/>
        /// **适用版本**<br/>
        /// | 企业类型 | 版本支持 | 域名 |<br/>
        /// |---|---|---|<br/>
        /// | SAAS 旗舰版 | v5.20.0 起支持 | https://api.copilot.tencent.com |<br/>
        /// | VPC 专享版 | v5.20.0 起支持 | {enterpriseId}.copilot.qq.com |<br/>
        /// | 私有化 | v5.20.0 起支持（仅返回 seat 席位） | 私有化域名 |<br/>
        /// 查询企业当前可用的积分类（credit）与席位类（license）资源额度，用于**余额预警与充值决策**。<br/>
        /// ### 资源项<br/>
        /// `items` 是可扩展列表，**不适用的资源类型不返回该项，不以全 0 代替**（全 0 会被误读为「额度已耗尽」）：<br/>
        /// | 资源类型 | unit | 返回条件 |<br/>
        /// |---|---|---|<br/>
        /// | `credit`（积分） | `credit` | 仅旗舰版 / 专享版 |<br/>
        /// | `license`（席位） | `seat` | 均返回 |<br/>
        /// 若企业无任何可识别的资源包，则不返回 `credit` 项。<br/>
        /// 席位查询失败时按「不适用」处理，同样不返回 `license` 项，且**不影响 `credit` 的返回**。<br/>
        /// ### total / used / remaining 的口径<br/>
        /// `total` 是**当前有效额度**，不是历史累计购买量。**已用完的资源包完全不参与**，<br/>
        /// 查询时即不向计量侧拉取。各来源的容量口径不同：<br/>
        /// | 包类型 | sourceType | 容量字段 |<br/>
        /// |---|---|---|<br/>
        /// | 订阅包（当期，只取一条） | `fixedPackage` | 当前周期维度（CycleCapacity） |<br/>
        /// | 加量包（逐包累加） | `additionalPackage` | 整包维度（Capacity） |<br/>
        /// | 企业赠送包（逐包累加） | `enterpriseGiftPackage` | 整包维度（Capacity） |<br/>
        /// 因此 `total` 反映企业**当前真正可用**的额度，不会把用完的历史包累计进来。<br/>
        /// ### 其他细节<br/>
        /// - **`remaining` 可作为预警与充值判断依据**；`remainingRatio` 仅作辅助展示<br/>
        ///   （`total &lt;= 0` 时为 0，负数归零）。<br/>
        /// - `sources` 为各来源拆分，**仅 credit 返回**；`license` 不返回该字段。<br/>
        /// - 待生效的包（生效时间晚于当前时间）单列在 `upcomingSources`，<br/>
        ///   **不计入当前余额**，也不参与 `total`。<br/>
        /// - `sources[].currentPeriodStart` / `currentPeriodEnd` / `resetAt` **仅订阅包返回**，<br/>
        ///   区间语义为**左闭右开**（`Start` 含、`End` 不含），`resetAt` 等于 `currentPeriodEnd`。<br/>
        /// - `sources[].effectiveAt` / `expiresAt` **仅一次性包返回**，多包聚合时<br/>
        ///   `effectiveAt` 取最早、`expiresAt` 取最晚。<br/>
        /// - 时间字段均为 RFC3339 格式（东八区）。<br/>
        /// ### 错误处理<br/>
        /// 查询积分类资源失败时**返回 5xx 而非降级为 0**：本接口用于余额预警，<br/>
        /// 把「查询失败」渲染成「额度用尽」会触发误报警，客户据此充值比查询失败更糟。
        /// </summary>
        /// <param name="enterpriseId">
        /// Example: enterpriseID
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::WorkBuddy.Admin.ApiException"></exception>
        public async global::System.Threading.Tasks.Task<global::WorkBuddy.Admin.AutoSDKHttpResponse<global::WorkBuddy.Admin.AllOf<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.GetResourcesOverviewResponse2>>> GetResourcesOverviewAsResponseAsync(
            string enterpriseId,
            global::WorkBuddy.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default)
        {
            PrepareArguments(
                client: HttpClient);
            PrepareGetResourcesOverviewArguments(
                httpClient: HttpClient,
                enterpriseId: ref enterpriseId);


            var __authorizations = global::WorkBuddy.Admin.EndPointSecurityResolver.ResolveAuthorizations(
                availableAuthorizations: Authorizations,
                securityRequirements: s_GetResourcesOverviewSecurityRequirements,
                operationName: "GetResourcesOverviewAsync");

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
                                path: $"/enterprises/{(global::AdminCli.Core.Http.PathSegment.Escape(enterpriseId))}/openapi/resources/overview",
                                baseUri: HttpClient.BaseAddress);
                            var __path = __pathBuilder.ToString();
                __path = global::WorkBuddy.Admin.AutoSDKRequestOptionsSupport.AppendQueryParameters(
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
                global::WorkBuddy.Admin.AutoSDKRequestOptionsSupport.ApplyHeaders(
                    request: __httpRequest,
                    clientHeaders: Options.Headers,
                    requestHeaders: requestOptions?.Headers);

                PrepareRequest(
                    client: HttpClient,
                    request: __httpRequest);
                PrepareGetResourcesOverviewRequest(
                    httpClient: HttpClient,
                    httpRequestMessage: __httpRequest,
                    enterpriseId: enterpriseId!);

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
                                operationId: "GetResourcesOverview",
                                methodName: "GetResourcesOverviewAsync",
                                pathTemplate: "$\"/enterprises/{enterpriseId}/openapi/resources/overview\"",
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
                        var __retryDelay = global::WorkBuddy.Admin.AutoSDKRequestOptionsSupport.GetRetryDelay(
                            clientOptions: Options,
                            requestOptions: requestOptions,
                            response: null,
                            attempt: __attempt);
                        var __willRetry = __attempt < __maxAttempts && !__effectiveCancellationToken.IsCancellationRequested;
                        await global::WorkBuddy.Admin.AutoSDKRequestOptionsSupport.OnAfterErrorAsync(
                            clientOptions: Options,
                            context: global::WorkBuddy.Admin.AutoSDKRequestOptionsSupport.CreateHookContext(
                                operationId: "GetResourcesOverview",
                                methodName: "GetResourcesOverviewAsync",
                                pathTemplate: "$\"/enterprises/{enterpriseId}/openapi/resources/overview\"",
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
                                operationId: "GetResourcesOverview",
                                methodName: "GetResourcesOverviewAsync",
                                pathTemplate: "$\"/enterprises/{enterpriseId}/openapi/resources/overview\"",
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
                ProcessGetResourcesOverviewResponse(
                    httpClient: HttpClient,
                    httpResponseMessage: __response);
                if (__response.IsSuccessStatusCode)
                {
                    await global::WorkBuddy.Admin.AutoSDKRequestOptionsSupport.OnAfterSuccessAsync(
                            clientOptions: Options,
                            context: global::WorkBuddy.Admin.AutoSDKRequestOptionsSupport.CreateHookContext(
                                operationId: "GetResourcesOverview",
                                methodName: "GetResourcesOverviewAsync",
                                pathTemplate: "$\"/enterprises/{enterpriseId}/openapi/resources/overview\"",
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
                    await global::WorkBuddy.Admin.AutoSDKRequestOptionsSupport.OnAfterErrorAsync(
                            clientOptions: Options,
                            context: global::WorkBuddy.Admin.AutoSDKRequestOptionsSupport.CreateHookContext(
                                operationId: "GetResourcesOverview",
                                methodName: "GetResourcesOverviewAsync",
                                pathTemplate: "$\"/enterprises/{enterpriseId}/openapi/resources/overview\"",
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
                            // 参数错误（enterpriseId 缺失）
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
                            // 内部错误（企业不存在，或积分类资源查询失败）
                            if ((int)__response.StatusCode == 500)
                            {
                                string? __content_500 = null;
                                global::System.Exception? __exception_500 = null;
                                global::WorkBuddy.Admin.CommonResponse? __value_500 = null;
                                try
                                {
                                    if (__effectiveReadResponseAsString)
                                    {
                                        __content_500 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);
                                        __value_500 = global::WorkBuddy.Admin.CommonResponse.FromJson(__content_500, JsonSerializerContext);
                                    }
                                    else
                                    {
                                        __content_500 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);

                                        __value_500 = global::WorkBuddy.Admin.CommonResponse.FromJson(__content_500, JsonSerializerContext);
                                    }
                                }
                                catch (global::System.Exception __ex)
                                {
                                    __exception_500 = __ex;
                                }


                                throw global::WorkBuddy.Admin.ApiException<global::WorkBuddy.Admin.CommonResponse>.Create(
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
                                ProcessGetResourcesOverviewResponseContent(
                                    httpClient: HttpClient,
                                    httpResponseMessage: __response,
                                    content: ref __content);

                                try
                                {
                                    __response.EnsureSuccessStatusCode();

                                    var __value = global::WorkBuddy.Admin.AllOf<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.GetResourcesOverviewResponse2>.FromJson(__content, JsonSerializerContext) ??
                                        throw new global::System.InvalidOperationException($"Response deserialization failed for \"{__content}\" ");
                                    return new global::WorkBuddy.Admin.AutoSDKHttpResponse<global::WorkBuddy.Admin.AllOf<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.GetResourcesOverviewResponse2>>(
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

                                    var __value = await global::WorkBuddy.Admin.AllOf<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.GetResourcesOverviewResponse2>.FromJsonStreamAsync(__content, JsonSerializerContext).ConfigureAwait(false) ??
                                        throw new global::System.InvalidOperationException("Response deserialization failed.");
                                    return new global::WorkBuddy.Admin.AutoSDKHttpResponse<global::WorkBuddy.Admin.AllOf<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.GetResourcesOverviewResponse2>>(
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
    }
}