
#nullable enable

namespace Trae.Admin
{
    public partial class UsersClient
    {


        private static readonly global::Trae.Admin.EndPointSecurityRequirement s_InviteUsersSecurityRequirement0 =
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
        private static readonly global::Trae.Admin.EndPointSecurityRequirement[] s_InviteUsersSecurityRequirements =
            new global::Trae.Admin.EndPointSecurityRequirement[]
            {                s_InviteUsersSecurityRequirement0,
            };
        partial void PrepareInviteUsersArguments(
            global::System.Net.Http.HttpClient httpClient,
            global::Trae.Admin.InviteUsersRequest request);
        partial void PrepareInviteUsersRequest(
            global::System.Net.Http.HttpClient httpClient,
            global::System.Net.Http.HttpRequestMessage httpRequestMessage,
            global::Trae.Admin.InviteUsersRequest request);
        partial void ProcessInviteUsersResponse(
            global::System.Net.Http.HttpClient httpClient,
            global::System.Net.Http.HttpResponseMessage httpResponseMessage);

        partial void ProcessInviteUsersResponseContent(
            global::System.Net.Http.HttpClient httpClient,
            global::System.Net.Http.HttpResponseMessage httpResponseMessage,
            ref string content);

        /// <summary>
        /// 邀请成员<br/>
        /// 向一个或多个邮箱发送邀请邮件，受邀成员可以通过邮件加入企业并激活账号或席位。<br/>
        /// 若不希望发送邀请邮件，使用「添加成员」接口（`POST /openapi/v1/users/add`）。<br/>
        /// 所需权限：`users:write`。<br/>
        /// 注意事项：<br/>
        /// - 单次请求最多邀请 20 个成员。<br/>
        /// - **支持批量部分成功**：顶层 `code=0` 仅表示请求处理完成，不代表每个成员均邀请成功，需根据 `data.failed_items` 判断逐项结果。<br/>
        /// - 若邮箱已属于本企业当前成员，或属于其他企业的活跃成员，该项失败。<br/>
        /// - 若成员当前状态不允许再次发送邀请（例如状态为「邀请发送中」），该项失败（`30111`）。<br/>
        /// - 企业成员由外部身份源（包括火山引擎云身份中心）统一管理时不支持本接口（`30056`）。<br/>
        /// 相关错误码：`30001` 邮箱已存在；`30003` 可用席位不足；`30056` 成员由外部身份源管理；`30069` 全端账号配额不足；<br/>
        /// `30070` Work 专属账号配额不足；`30100` 部门不存在；`30111` 成员当前状态不允许发送邀请。
        /// </summary>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Trae.Admin.ApiException"></exception>
        public async global::System.Threading.Tasks.Task<global::Trae.Admin.InviteUsersResponse> InviteUsersAsync(

            global::Trae.Admin.InviteUsersRequest request,
            global::Trae.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default)
        {
            var __response = await InviteUsersAsResponseAsync(

                request: request,
                requestOptions: requestOptions,
                cancellationToken: cancellationToken
            ).ConfigureAwait(false);

            return __response.Body;
        }
        /// <summary>
        /// 邀请成员<br/>
        /// 向一个或多个邮箱发送邀请邮件，受邀成员可以通过邮件加入企业并激活账号或席位。<br/>
        /// 若不希望发送邀请邮件，使用「添加成员」接口（`POST /openapi/v1/users/add`）。<br/>
        /// 所需权限：`users:write`。<br/>
        /// 注意事项：<br/>
        /// - 单次请求最多邀请 20 个成员。<br/>
        /// - **支持批量部分成功**：顶层 `code=0` 仅表示请求处理完成，不代表每个成员均邀请成功，需根据 `data.failed_items` 判断逐项结果。<br/>
        /// - 若邮箱已属于本企业当前成员，或属于其他企业的活跃成员，该项失败。<br/>
        /// - 若成员当前状态不允许再次发送邀请（例如状态为「邀请发送中」），该项失败（`30111`）。<br/>
        /// - 企业成员由外部身份源（包括火山引擎云身份中心）统一管理时不支持本接口（`30056`）。<br/>
        /// 相关错误码：`30001` 邮箱已存在；`30003` 可用席位不足；`30056` 成员由外部身份源管理；`30069` 全端账号配额不足；<br/>
        /// `30070` Work 专属账号配额不足；`30100` 部门不存在；`30111` 成员当前状态不允许发送邀请。
        /// </summary>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Trae.Admin.ApiException"></exception>
        public async global::System.Threading.Tasks.Task<global::Trae.Admin.AutoSDKHttpResponse<global::Trae.Admin.InviteUsersResponse>> InviteUsersAsResponseAsync(

            global::Trae.Admin.InviteUsersRequest request,
            global::Trae.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default)
        {
            request = request ?? throw new global::System.ArgumentNullException(nameof(request));

            PrepareArguments(
                client: HttpClient);
            PrepareInviteUsersArguments(
                httpClient: HttpClient,
                request: request);


            var __authorizations = global::Trae.Admin.EndPointSecurityResolver.ResolveAuthorizations(
                availableAuthorizations: Authorizations,
                securityRequirements: s_InviteUsersSecurityRequirements,
                operationName: "InviteUsersAsync");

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
                                path: "/openapi/v1/users/invite",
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
                PrepareInviteUsersRequest(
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
                                operationId: "InviteUsers",
                                methodName: "InviteUsersAsync",
                                pathTemplate: "\"/openapi/v1/users/invite\"",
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
                                operationId: "InviteUsers",
                                methodName: "InviteUsersAsync",
                                pathTemplate: "\"/openapi/v1/users/invite\"",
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
                                operationId: "InviteUsers",
                                methodName: "InviteUsersAsync",
                                pathTemplate: "\"/openapi/v1/users/invite\"",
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
                ProcessInviteUsersResponse(
                    httpClient: HttpClient,
                    httpResponseMessage: __response);
                if (__response.IsSuccessStatusCode)
                {
                    await global::Trae.Admin.AutoSDKRequestOptionsSupport.OnAfterSuccessAsync(
                            clientOptions: Options,
                            context: global::Trae.Admin.AutoSDKRequestOptionsSupport.CreateHookContext(
                                operationId: "InviteUsers",
                                methodName: "InviteUsersAsync",
                                pathTemplate: "\"/openapi/v1/users/invite\"",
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
                                operationId: "InviteUsers",
                                methodName: "InviteUsersAsync",
                                pathTemplate: "\"/openapi/v1/users/invite\"",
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
                                ProcessInviteUsersResponseContent(
                                    httpClient: HttpClient,
                                    httpResponseMessage: __response,
                                    content: ref __content);

                                try
                                {
                                    __response.EnsureSuccessStatusCode();

                                    var __value = global::Trae.Admin.InviteUsersResponse.FromJson(__content, JsonSerializerContext) ??
                                        throw new global::System.InvalidOperationException($"Response deserialization failed for \"{__content}\" ");
                                    return new global::Trae.Admin.AutoSDKHttpResponse<global::Trae.Admin.InviteUsersResponse>(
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

                                    var __value = await global::Trae.Admin.InviteUsersResponse.FromJsonStreamAsync(__content, JsonSerializerContext).ConfigureAwait(false) ??
                                        throw new global::System.InvalidOperationException("Response deserialization failed.");
                                    return new global::Trae.Admin.AutoSDKHttpResponse<global::Trae.Admin.InviteUsersResponse>(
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
        /// 邀请成员<br/>
        /// 向一个或多个邮箱发送邀请邮件，受邀成员可以通过邮件加入企业并激活账号或席位。<br/>
        /// 若不希望发送邀请邮件，使用「添加成员」接口（`POST /openapi/v1/users/add`）。<br/>
        /// 所需权限：`users:write`。<br/>
        /// 注意事项：<br/>
        /// - 单次请求最多邀请 20 个成员。<br/>
        /// - **支持批量部分成功**：顶层 `code=0` 仅表示请求处理完成，不代表每个成员均邀请成功，需根据 `data.failed_items` 判断逐项结果。<br/>
        /// - 若邮箱已属于本企业当前成员，或属于其他企业的活跃成员，该项失败。<br/>
        /// - 若成员当前状态不允许再次发送邀请（例如状态为「邀请发送中」），该项失败（`30111`）。<br/>
        /// - 企业成员由外部身份源（包括火山引擎云身份中心）统一管理时不支持本接口（`30056`）。<br/>
        /// 相关错误码：`30001` 邮箱已存在；`30003` 可用席位不足；`30056` 成员由外部身份源管理；`30069` 全端账号配额不足；<br/>
        /// `30070` Work 专属账号配额不足；`30100` 部门不存在；`30111` 成员当前状态不允许发送邀请。
        /// </summary>
        /// <param name="users">
        /// 待邀请成员列表，1 至 20 个。
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        public async global::System.Threading.Tasks.Task<global::Trae.Admin.InviteUsersResponse> InviteUsersAsync(
            global::System.Collections.Generic.IList<global::Trae.Admin.InviteUsersItem> users,
            global::Trae.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default)
        {
            var __request = new global::Trae.Admin.InviteUsersRequest
            {
                Users = users,
            };

            return await InviteUsersAsync(
                request: __request,
                requestOptions: requestOptions,
                cancellationToken: cancellationToken).ConfigureAwait(false);
        }
    }
}