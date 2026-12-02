
#nullable enable

namespace WorkBuddy.Admin
{
    public partial class ObservabilityClient
    {


        private static readonly global::WorkBuddy.Admin.EndPointSecurityRequirement s_ExportObservabilityTracesSecurityRequirement0 =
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
        private static readonly global::WorkBuddy.Admin.EndPointSecurityRequirement[] s_ExportObservabilityTracesSecurityRequirements =
            new global::WorkBuddy.Admin.EndPointSecurityRequirement[]
            {                s_ExportObservabilityTracesSecurityRequirement0,
            };
        partial void PrepareExportObservabilityTracesArguments(
            global::System.Net.Http.HttpClient httpClient,
            ref string enterpriseId,
            global::WorkBuddy.Admin.ExportObservabilityTracesRequest request);
        partial void PrepareExportObservabilityTracesRequest(
            global::System.Net.Http.HttpClient httpClient,
            global::System.Net.Http.HttpRequestMessage httpRequestMessage,
            string enterpriseId,
            global::WorkBuddy.Admin.ExportObservabilityTracesRequest request);
        partial void ProcessExportObservabilityTracesResponse(
            global::System.Net.Http.HttpClient httpClient,
            global::System.Net.Http.HttpResponseMessage httpResponseMessage);

        /// <summary>
        /// 批量导出对话 Trace 详情<br/>
        /// **适用版本**<br/>
        /// | 企业类型 | 版本支持 | 域名 |<br/>
        /// |---|---|---|<br/>
        /// | SAAS 旗舰版 | v5.20.0 起支持 | https://api.copilot.tencent.com |<br/>
        /// | VPC 专享版 | v5.20.0 起支持 | {enterpriseId}.copilot.qq.com |<br/>
        /// | 私有化 | 不支持 | — |<br/>
        /// &gt; 私有化部署未适配本域接口：未配置 APM 数据源时返回 404，属预期降级。<br/>
        /// 批量导出所选 Trace 的完整详情，每条记录的 `detail` 与「查询对话 Trace 详情」<br/>
        /// 出参同构（可见性规则与内容口径相同：超长字段为截断内容，不回填全文）。<br/>
        /// **入参约定**：`traceIds` 与 `traces` 二选一（同时传入返回 400），去重后 1 ~ 100 条<br/>
        /// Trace，单个 Trace ID 去除首尾空白后不能为空且不超过 128 字符；超过 100 条直接返回<br/>
        /// 400，请分批导出。仅导出近 30 天内的 Trace。<br/>
        /// - `traceIds`：只传 Trace ID，每条详情默认按近 7 天查询；开始时间早于 7 天前的<br/>
        ///   Trace 输出错误行（导出 7 天前的 Trace 请使用 `traces`）。时间窗较宽，可能导致部分详情查询失败（输出错误行），推荐改用<br/>
        ///   `traces`；<br/>
        /// - `traces`（推荐）：每行带「查询对话 Trace 列表」该行的 `startTimeMs`（开始，Unix<br/>
        ///   毫秒）与 `durationMs`（耗时，毫秒），服务端按每条 Trace 自身时间窗查询详情：<br/>
        ///   [开始 − 1 小时, 开始 + 耗时 + 1 小时]，结束不晚于当前时间 + 5 分钟，单条跨度不超过<br/>
        ///   24 小时。同一 `traceId` 在列表中有多行（多轮对话）时可全部传入，取最早开始到最晚<br/>
        ///   结束，导出合并为一条。最多 200 行；`startTimeMs` 须在近 30 天内（容忍 5 分钟偏差），<br/>
        ///   `durationMs` 取值 0 ~ 86400000，否则返回 400。<br/>
        ///   本接口只导出最终查询窗口内的详情，不承诺跨窗口全量：合并后的范围超出上述<br/>
        ///   24 小时上限时，结束时间按上限截断，窗口外的后段不导出，不因此返回参数错误。<br/>
        /// **响应格式**：文件流（`Content-Type: application/x-ndjson`，<br/>
        /// `Content-Disposition: attachment`），**不使用通用响应信封**。每条 Trace 输出一个<br/>
        /// 缩进展开的 JSON 对象，按顶层对象边界切分：<br/>
        /// - 成功：`{ "traceId": "...", "detail": { ...Trace 详情... } }`<br/>
        /// - 失败：`{ "traceId": "...", "error": "..." }`（Trace 不存在、发起人被屏蔽等；<br/>
        ///   单条失败不影响其余条目）<br/>
        /// APM 排障 RequestId 经响应头 `X-Apm-Request-Ids`（逗号分隔）透出。<br/>
        /// 前置条件同「查询对话 Trace 列表」（需已确认开启会话追踪）。
        /// </summary>
        /// <param name="enterpriseId">
        /// Example: 1234567890
        /// </param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::WorkBuddy.Admin.ApiException"></exception>
        public async global::System.Collections.Generic.IAsyncEnumerable<byte[]> ExportObservabilityTracesAsync(
            string enterpriseId,

            global::WorkBuddy.Admin.ExportObservabilityTracesRequest request,
            global::WorkBuddy.Admin.AutoSDKRequestOptions? requestOptions = default,
            [global::System.Runtime.CompilerServices.EnumeratorCancellation] global::System.Threading.CancellationToken cancellationToken = default)
        {
            request = request ?? throw new global::System.ArgumentNullException(nameof(request));

            PrepareArguments(
                client: HttpClient);
            PrepareExportObservabilityTracesArguments(
                httpClient: HttpClient,
                enterpriseId: ref enterpriseId,
                request: request);


            var __authorizations = global::WorkBuddy.Admin.EndPointSecurityResolver.ResolveAuthorizations(
                availableAuthorizations: Authorizations,
                securityRequirements: s_ExportObservabilityTracesSecurityRequirements,
                operationName: "ExportObservabilityTracesAsync");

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
                                path: $"/enterprises/{(global::AdminCli.Core.Http.PathSegment.Escape(enterpriseId))}/openapi/observability/traces/export",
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
                PrepareExportObservabilityTracesRequest(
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
                                operationId: "ExportObservabilityTraces",
                                methodName: "ExportObservabilityTracesAsync",
                                pathTemplate: "$\"/enterprises/{enterpriseId}/openapi/observability/traces/export\"",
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
                completionOption: global::System.Net.Http.HttpCompletionOption.ResponseHeadersRead,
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
                                operationId: "ExportObservabilityTraces",
                                methodName: "ExportObservabilityTracesAsync",
                                pathTemplate: "$\"/enterprises/{enterpriseId}/openapi/observability/traces/export\"",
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
                                operationId: "ExportObservabilityTraces",
                                methodName: "ExportObservabilityTracesAsync",
                                pathTemplate: "$\"/enterprises/{enterpriseId}/openapi/observability/traces/export\"",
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
                ProcessExportObservabilityTracesResponse(
                    httpClient: HttpClient,
                    httpResponseMessage: __response);
                if (__response.IsSuccessStatusCode)
                {
                    await global::WorkBuddy.Admin.AutoSDKRequestOptionsSupport.OnAfterSuccessAsync(
                            clientOptions: Options,
                            context: global::WorkBuddy.Admin.AutoSDKRequestOptionsSupport.CreateHookContext(
                                operationId: "ExportObservabilityTraces",
                                methodName: "ExportObservabilityTracesAsync",
                                pathTemplate: "$\"/enterprises/{enterpriseId}/openapi/observability/traces/export\"",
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
                                operationId: "ExportObservabilityTraces",
                                methodName: "ExportObservabilityTracesAsync",
                                pathTemplate: "$\"/enterprises/{enterpriseId}/openapi/observability/traces/export\"",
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

                            try
                            {
                                __response.EnsureSuccessStatusCode();
                            }
                            catch (global::System.Net.Http.HttpRequestException __ex)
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

                            using var __stream = await __response.Content.ReadAsStreamAsync(
                #if NET5_0_OR_GREATER
                                __effectiveCancellationToken
                #endif
                            ).ConfigureAwait(false);

                            using var __reader = new global::System.IO.StreamReader(__stream);

                            while (!__reader.EndOfStream && !__effectiveCancellationToken.IsCancellationRequested)
                            {
                                var __content = await __reader.ReadLineAsync().ConfigureAwait(false) ?? string.Empty;
                                if (global::System.String.IsNullOrWhiteSpace(__content))
                                {
                                    continue;
                                }

                                var __streamedResponse = (byte[]?)global::System.Text.Json.JsonSerializer.Deserialize(__content, typeof(byte[]), JsonSerializerContext) ??
                                                       throw global::WorkBuddy.Admin.ApiException.Create(
                                                           statusCode: __response.StatusCode,
                                                           message: $"Response deserialization failed for \"{__content}\" ",
                                                           innerException: null,
                                                           responseBody: __content,
                                                           responseHeaders: global::System.Linq.Enumerable.ToDictionary(
                                                               __response.Headers,
                                                               h => h.Key,
                                                               h => h.Value));

                                yield return __streamedResponse;
                            }

                }
            }
            finally
            {
                __httpRequest?.Dispose();
            }
        }
        /// <summary>
        /// 批量导出对话 Trace 详情<br/>
        /// **适用版本**<br/>
        /// | 企业类型 | 版本支持 | 域名 |<br/>
        /// |---|---|---|<br/>
        /// | SAAS 旗舰版 | v5.20.0 起支持 | https://api.copilot.tencent.com |<br/>
        /// | VPC 专享版 | v5.20.0 起支持 | {enterpriseId}.copilot.qq.com |<br/>
        /// | 私有化 | 不支持 | — |<br/>
        /// &gt; 私有化部署未适配本域接口：未配置 APM 数据源时返回 404，属预期降级。<br/>
        /// 批量导出所选 Trace 的完整详情，每条记录的 `detail` 与「查询对话 Trace 详情」<br/>
        /// 出参同构（可见性规则与内容口径相同：超长字段为截断内容，不回填全文）。<br/>
        /// **入参约定**：`traceIds` 与 `traces` 二选一（同时传入返回 400），去重后 1 ~ 100 条<br/>
        /// Trace，单个 Trace ID 去除首尾空白后不能为空且不超过 128 字符；超过 100 条直接返回<br/>
        /// 400，请分批导出。仅导出近 30 天内的 Trace。<br/>
        /// - `traceIds`：只传 Trace ID，每条详情默认按近 7 天查询；开始时间早于 7 天前的<br/>
        ///   Trace 输出错误行（导出 7 天前的 Trace 请使用 `traces`）。时间窗较宽，可能导致部分详情查询失败（输出错误行），推荐改用<br/>
        ///   `traces`；<br/>
        /// - `traces`（推荐）：每行带「查询对话 Trace 列表」该行的 `startTimeMs`（开始，Unix<br/>
        ///   毫秒）与 `durationMs`（耗时，毫秒），服务端按每条 Trace 自身时间窗查询详情：<br/>
        ///   [开始 − 1 小时, 开始 + 耗时 + 1 小时]，结束不晚于当前时间 + 5 分钟，单条跨度不超过<br/>
        ///   24 小时。同一 `traceId` 在列表中有多行（多轮对话）时可全部传入，取最早开始到最晚<br/>
        ///   结束，导出合并为一条。最多 200 行；`startTimeMs` 须在近 30 天内（容忍 5 分钟偏差），<br/>
        ///   `durationMs` 取值 0 ~ 86400000，否则返回 400。<br/>
        ///   本接口只导出最终查询窗口内的详情，不承诺跨窗口全量：合并后的范围超出上述<br/>
        ///   24 小时上限时，结束时间按上限截断，窗口外的后段不导出，不因此返回参数错误。<br/>
        /// **响应格式**：文件流（`Content-Type: application/x-ndjson`，<br/>
        /// `Content-Disposition: attachment`），**不使用通用响应信封**。每条 Trace 输出一个<br/>
        /// 缩进展开的 JSON 对象，按顶层对象边界切分：<br/>
        /// - 成功：`{ "traceId": "...", "detail": { ...Trace 详情... } }`<br/>
        /// - 失败：`{ "traceId": "...", "error": "..." }`（Trace 不存在、发起人被屏蔽等；<br/>
        ///   单条失败不影响其余条目）<br/>
        /// APM 排障 RequestId 经响应头 `X-Apm-Request-Ids`（逗号分隔）透出。<br/>
        /// 前置条件同「查询对话 Trace 列表」（需已确认开启会话追踪）。
        /// </summary>
        /// <param name="enterpriseId">
        /// Example: 1234567890
        /// </param>
        /// <param name="traceIds">
        /// 待导出的 Trace ID 列表（自动去重；详情默认按近 7 天查询）<br/>
        /// Example: [7d4bd495c4c1406296a2, b385d129de39466ac315]
        /// </param>
        /// <param name="traces">
        /// 待导出的列表行（推荐）：带开始时间与耗时，详情按每条 Trace 自身时间窗查询；同一 traceId 多行合并，去重后不超过 100 条
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        public async global::System.Collections.Generic.IAsyncEnumerable<byte[]> ExportObservabilityTracesAsync(
            string enterpriseId,
            global::System.Collections.Generic.IList<string>? traceIds = default,
            global::System.Collections.Generic.IList<global::WorkBuddy.Admin.ExportObservabilityTracesRequestTrace>? traces = default,
            global::WorkBuddy.Admin.AutoSDKRequestOptions? requestOptions = default,
            [global::System.Runtime.CompilerServices.EnumeratorCancellation] global::System.Threading.CancellationToken cancellationToken = default)
        {
            var __request = new global::WorkBuddy.Admin.ExportObservabilityTracesRequest
            {
                TraceIds = traceIds,
                Traces = traces,
            };

            var __enumerable = ExportObservabilityTracesAsync(
                enterpriseId: enterpriseId,
                request: __request,
                requestOptions: requestOptions,
                cancellationToken: cancellationToken);

            await foreach (var __response in __enumerable)
            {
                yield return __response;
            }
        }
    }
}