
#nullable enable

namespace Trae.Admin
{
    public partial class DepartmentsClient
    {


        private static readonly global::Trae.Admin.EndPointSecurityRequirement s_UpdateDepartmentSecurityRequirement0 =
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
        private static readonly global::Trae.Admin.EndPointSecurityRequirement[] s_UpdateDepartmentSecurityRequirements =
            new global::Trae.Admin.EndPointSecurityRequirement[]
            {                s_UpdateDepartmentSecurityRequirement0,
            };
        partial void PrepareUpdateDepartmentArguments(
            global::System.Net.Http.HttpClient httpClient,
            ref string id,
            global::Trae.Admin.UpdateDepartmentRequest request);
        partial void PrepareUpdateDepartmentRequest(
            global::System.Net.Http.HttpClient httpClient,
            global::System.Net.Http.HttpRequestMessage httpRequestMessage,
            string id,
            global::Trae.Admin.UpdateDepartmentRequest request);
        partial void ProcessUpdateDepartmentResponse(
            global::System.Net.Http.HttpClient httpClient,
            global::System.Net.Http.HttpResponseMessage httpResponseMessage);

        partial void ProcessUpdateDepartmentResponseContent(
            global::System.Net.Http.HttpClient httpClient,
            global::System.Net.Http.HttpResponseMessage httpResponseMessage,
            ref string content);

        /// <summary>
        /// 更新单个部门的信息<br/>
        /// 更新单个普通部门的名称或其直属的父部门（移动部门）。`name` 与 `parent_department_id` 至少传一个。<br/>
        /// **所需权限**：`departments:write`<br/>
        /// **注意事项**<br/>
        /// - 单次请求仅支持更新一个部门的信息。<br/>
        /// - 根部门的信息无法通过本接口更新。<br/>
        /// - 移动部门后，仍须保证企业整体的部门树不超过 11 级层级上限。<br/>
        /// - 不能把部门移动到自身或其子部门之下。<br/>
        /// - 本页未记载乐观锁 `version` 请求参数或版本请求头；但错误码 30107（部门版本冲突）提示可能存在并发版本校验，遇到时请重新查询部门（`getDepartment` 返回 `version`）后重试。<br/>
        /// **相关错误码**：30100 部门不存在；30101 同一父部门下部门名称重复；30102 部门层级深度超过限制；30105 不能对根部门执行该操作；30106 不能将部门移动到自身或其子部门下；30107 部门版本冲突；30108 部门管理功能未开启；30110 跨租户操作被禁止。
        /// </summary>
        /// <param name="id"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Trae.Admin.ApiException"></exception>
        public async global::System.Threading.Tasks.Task<global::Trae.Admin.UpdateDepartmentResponse> UpdateDepartmentAsync(
            string id,

            global::Trae.Admin.UpdateDepartmentRequest request,
            global::Trae.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default)
        {
            var __response = await UpdateDepartmentAsResponseAsync(
                id: id,

                request: request,
                requestOptions: requestOptions,
                cancellationToken: cancellationToken
            ).ConfigureAwait(false);

            return __response.Body;
        }
        /// <summary>
        /// 更新单个部门的信息<br/>
        /// 更新单个普通部门的名称或其直属的父部门（移动部门）。`name` 与 `parent_department_id` 至少传一个。<br/>
        /// **所需权限**：`departments:write`<br/>
        /// **注意事项**<br/>
        /// - 单次请求仅支持更新一个部门的信息。<br/>
        /// - 根部门的信息无法通过本接口更新。<br/>
        /// - 移动部门后，仍须保证企业整体的部门树不超过 11 级层级上限。<br/>
        /// - 不能把部门移动到自身或其子部门之下。<br/>
        /// - 本页未记载乐观锁 `version` 请求参数或版本请求头；但错误码 30107（部门版本冲突）提示可能存在并发版本校验，遇到时请重新查询部门（`getDepartment` 返回 `version`）后重试。<br/>
        /// **相关错误码**：30100 部门不存在；30101 同一父部门下部门名称重复；30102 部门层级深度超过限制；30105 不能对根部门执行该操作；30106 不能将部门移动到自身或其子部门下；30107 部门版本冲突；30108 部门管理功能未开启；30110 跨租户操作被禁止。
        /// </summary>
        /// <param name="id"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Trae.Admin.ApiException"></exception>
        public async global::System.Threading.Tasks.Task<global::Trae.Admin.AutoSDKHttpResponse<global::Trae.Admin.UpdateDepartmentResponse>> UpdateDepartmentAsResponseAsync(
            string id,

            global::Trae.Admin.UpdateDepartmentRequest request,
            global::Trae.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default)
        {
            request = request ?? throw new global::System.ArgumentNullException(nameof(request));

            PrepareArguments(
                client: HttpClient);
            PrepareUpdateDepartmentArguments(
                httpClient: HttpClient,
                id: ref id,
                request: request);


            var __authorizations = global::Trae.Admin.EndPointSecurityResolver.ResolveAuthorizations(
                availableAuthorizations: Authorizations,
                securityRequirements: s_UpdateDepartmentSecurityRequirements,
                operationName: "UpdateDepartmentAsync");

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
                                path: $"/openapi/v1/departments/{(global::AdminCli.Core.Http.PathSegment.Escape(id))}",
                                baseUri: HttpClient.BaseAddress);
                            var __path = __pathBuilder.ToString();
                __path = global::Trae.Admin.AutoSDKRequestOptionsSupport.AppendQueryParameters(
                    path: __path,
                    clientParameters: Options.QueryParameters,
                    requestParameters: requestOptions?.QueryParameters);
                var __httpRequest = new global::System.Net.Http.HttpRequestMessage(
                    method: new global::System.Net.Http.HttpMethod("PATCH"),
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
                PrepareUpdateDepartmentRequest(
                    httpClient: HttpClient,
                    httpRequestMessage: __httpRequest,
                    id: id!,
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
                                operationId: "UpdateDepartment",
                                methodName: "UpdateDepartmentAsync",
                                pathTemplate: "$\"/openapi/v1/departments/{id}\"",
                                httpMethod: "PATCH",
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
                                operationId: "UpdateDepartment",
                                methodName: "UpdateDepartmentAsync",
                                pathTemplate: "$\"/openapi/v1/departments/{id}\"",
                                httpMethod: "PATCH",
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
                                operationId: "UpdateDepartment",
                                methodName: "UpdateDepartmentAsync",
                                pathTemplate: "$\"/openapi/v1/departments/{id}\"",
                                httpMethod: "PATCH",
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
                ProcessUpdateDepartmentResponse(
                    httpClient: HttpClient,
                    httpResponseMessage: __response);
                if (__response.IsSuccessStatusCode)
                {
                    await global::Trae.Admin.AutoSDKRequestOptionsSupport.OnAfterSuccessAsync(
                            clientOptions: Options,
                            context: global::Trae.Admin.AutoSDKRequestOptionsSupport.CreateHookContext(
                                operationId: "UpdateDepartment",
                                methodName: "UpdateDepartmentAsync",
                                pathTemplate: "$\"/openapi/v1/departments/{id}\"",
                                httpMethod: "PATCH",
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
                                operationId: "UpdateDepartment",
                                methodName: "UpdateDepartmentAsync",
                                pathTemplate: "$\"/openapi/v1/departments/{id}\"",
                                httpMethod: "PATCH",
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
                                ProcessUpdateDepartmentResponseContent(
                                    httpClient: HttpClient,
                                    httpResponseMessage: __response,
                                    content: ref __content);

                                try
                                {
                                    __response.EnsureSuccessStatusCode();

                                    var __value = global::Trae.Admin.UpdateDepartmentResponse.FromJson(__content, JsonSerializerContext) ??
                                        throw new global::System.InvalidOperationException($"Response deserialization failed for \"{__content}\" ");
                                    return new global::Trae.Admin.AutoSDKHttpResponse<global::Trae.Admin.UpdateDepartmentResponse>(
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

                                    var __value = await global::Trae.Admin.UpdateDepartmentResponse.FromJsonStreamAsync(__content, JsonSerializerContext).ConfigureAwait(false) ??
                                        throw new global::System.InvalidOperationException("Response deserialization failed.");
                                    return new global::Trae.Admin.AutoSDKHttpResponse<global::Trae.Admin.UpdateDepartmentResponse>(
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
        /// 更新单个部门的信息<br/>
        /// 更新单个普通部门的名称或其直属的父部门（移动部门）。`name` 与 `parent_department_id` 至少传一个。<br/>
        /// **所需权限**：`departments:write`<br/>
        /// **注意事项**<br/>
        /// - 单次请求仅支持更新一个部门的信息。<br/>
        /// - 根部门的信息无法通过本接口更新。<br/>
        /// - 移动部门后，仍须保证企业整体的部门树不超过 11 级层级上限。<br/>
        /// - 不能把部门移动到自身或其子部门之下。<br/>
        /// - 本页未记载乐观锁 `version` 请求参数或版本请求头；但错误码 30107（部门版本冲突）提示可能存在并发版本校验，遇到时请重新查询部门（`getDepartment` 返回 `version`）后重试。<br/>
        /// **相关错误码**：30100 部门不存在；30101 同一父部门下部门名称重复；30102 部门层级深度超过限制；30105 不能对根部门执行该操作；30106 不能将部门移动到自身或其子部门下；30107 部门版本冲突；30108 部门管理功能未开启；30110 跨租户操作被禁止。
        /// </summary>
        /// <param name="id"></param>
        /// <param name="name">
        /// 该部门的新名称。条件必填：与 `parent_department_id` 至少传一个。去除首尾空白后不能为空，最多 30 个 Unicode 字符。<br/>
        /// Example: 研发2部
        /// </param>
        /// <param name="parentDepartmentId">
        /// 该部门所属的新父部门的 ID。条件必填：与 `name` 至少传一个。`"0"` 或 `""` 表示移动到企业根部门下。不能把部门移动到自身或其子部门之下。<br/>
        /// Example: 10002
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        public async global::System.Threading.Tasks.Task<global::Trae.Admin.UpdateDepartmentResponse> UpdateDepartmentAsync(
            string id,
            string? name = default,
            string? parentDepartmentId = default,
            global::Trae.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default)
        {
            var __request = new global::Trae.Admin.UpdateDepartmentRequest
            {
                Name = name,
                ParentDepartmentId = parentDepartmentId,
            };

            return await UpdateDepartmentAsync(
                id: id,
                request: __request,
                requestOptions: requestOptions,
                cancellationToken: cancellationToken).ConfigureAwait(false);
        }
    }
}