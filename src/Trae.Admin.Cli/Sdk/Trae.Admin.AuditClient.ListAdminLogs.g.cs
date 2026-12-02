
#nullable enable

namespace Trae.Admin
{
    public partial class AuditClient
    {


        private static readonly global::Trae.Admin.EndPointSecurityRequirement s_ListAdminLogsSecurityRequirement0 =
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
        private static readonly global::Trae.Admin.EndPointSecurityRequirement[] s_ListAdminLogsSecurityRequirements =
            new global::Trae.Admin.EndPointSecurityRequirement[]
            {                s_ListAdminLogsSecurityRequirement0,
            };
        partial void PrepareListAdminLogsArguments(
            global::System.Net.Http.HttpClient httpClient,
            ref long startTime,
            ref long endTime,
            ref string? types,
            ref string? userId,
            ref string? email,
            ref int? page,
            ref int? pageSize);
        partial void PrepareListAdminLogsRequest(
            global::System.Net.Http.HttpClient httpClient,
            global::System.Net.Http.HttpRequestMessage httpRequestMessage,
            long startTime,
            long endTime,
            string? types,
            string? userId,
            string? email,
            int? page,
            int? pageSize);
        partial void ProcessListAdminLogsResponse(
            global::System.Net.Http.HttpClient httpClient,
            global::System.Net.Http.HttpResponseMessage httpResponseMessage);

        partial void ProcessListAdminLogsResponseContent(
            global::System.Net.Http.HttpClient httpClient,
            global::System.Net.Http.HttpResponseMessage httpResponseMessage,
            ref string content);

        /// <summary>
        /// 获取管理员操作日志<br/>
        /// 获取指定时间范围内企业管理员的操作日志。响应 `data` 为分页格式 `{items, pagination}`。<br/>
        /// 所需权限：`audit:read`。<br/>
        /// 注意事项：时间跨度（`end_time - start_time`）最大为 90 天。<br/>
        /// 操作类型参考表（`operation_type` → `operation_name`）：<br/>
        /// 1 `add_member` 添加成员；2 `remove_member` 删除成员；3 `modify_permission` 修改成员的权限；4 `transfer_admin` 移交超级管理员权限；<br/>
        /// 5 `modify_info` 修改成员的信息；6 `modify_quota` 修改成员的 Token 配额；7 `modify_company_quota` 修改企业整体 Token 限额；<br/>
        /// 8 `generate_invite_link` 生成邀请链接；9 `join_request` 审批成员通过链接邀请提交的加入申请；10 `member_join` 成员接受邮件邀请加入企业；<br/>
        /// 11 `activate_member` 激活成员；12 `login` 登录 TRAE；13 `logout` 登出 TRAE；14 `export_ide` 导出 TRAE 相关的数据；<br/>
        /// 15 `privacy_mode` 隐私模式相关操作；16 `quota_modify` 修改人均 Token 限额；17 `sso_config` SSO 配置相关操作；<br/>
        /// 18 `force_sso_login` 强制 SSO 登录相关操作；19 `model_config` 模型配置相关操作；20 `export_data` 导出数据分析报表；<br/>
        /// 21 `export_audit_log` 导出审计日志；22 `modify_public_dns_whitelist` 修改 VPC 公共 DNS 白名单；23 `modify_public_dns_status` 开启或关闭 VPC 公网访问；<br/>
        /// 24 `add_repository_limit` 将代码仓库添加至访问限制名单；25 `remove_repository_limit` 将代码仓库从访问限制名单中移除；<br/>
        /// 26 `modify_domain_config` 在火山引擎 TRAE 控制台为访问控制配置专属域名；27 `add_team_document` 新增企业文档集；<br/>
        /// 28 `modify_team_document` 修改企业文档集；29 `delete_team_document` 删除企业文档集；<br/>
        /// 30 `modify_domain_whitelist` 在火山引擎 TRAE 控制台为公网访问配置白名单 ID；31 `modify_domain_whitelist_status` 在火山引擎 TRAE 控制台开启或关闭公网访问；<br/>
        /// 40 `publish_agent` 发布企业智能体；41 `delete_agent` 删除企业智能体；42 `toggle_agent_status` 启用或禁用企业智能体；<br/>
        /// 43 `modify_system_model_quota` 修改系统内置模型的使用限额；44 `modify_custom_model_quota` 修改企业自定义模型的使用限额；<br/>
        /// 45 `create_login_token` 创建登录令牌；46 `revoke_login_token` 撤销登录令牌；<br/>
        /// 50 `add_content_security_rule` 新增内容安全策略；51 `delete_content_security_rule` 删除内容安全策略；52 `enable_content_security_rule` 启用内容安全策略；<br/>
        /// 53 `disable_content_security_rule` 停用内容安全策略；54 `update_content_security_rule` 更新内容安全策略；55 `hit_content_security_rule` 命中内容安全策略；<br/>
        /// 60 `add_command_blacklist` 新增命令黑名单；61 `remove_command_blacklist` 移除命令黑名单；62 `hit_command_blacklist` 命中命令黑名单；<br/>
        /// 70 `add_mcp_whitelist` 新增 MCP 白名单；71 `delete_mcp_whitelist` 删除 MCP 白名单；72 `enable_mcp_whitelist` 启用白名单中的 MCP；<br/>
        /// 73 `disable_mcp_whitelist` 关停白名单中的 MCP；74 `update_mcp_whitelist` 修改白名单中的 MCP；75 `toggle_mcp_whitelist_global` 开启/关闭 MCP 白名单全局开关；<br/>
        /// 80 `create_openapi_key` 创建应用凭证；81 `delete_openapi_key` 删除应用凭证；82 `update_openapi_key` 修改应用凭证调用范围；83 `toggle_openapi_key` 启用或禁用应用凭证；<br/>
        /// 90 `modify_user_model_quota` 批量修改用户模型配额；91 `create_enterprise_hook` 创建企业 Hook；92 `update_enterprise_hook` 修改企业 Hook；<br/>
        /// 93 `delete_enterprise_hook` 删除企业 Hook；94 `enable_enterprise_hook` 启用企业 Hook；95 `disable_enterprise_hook` 禁用企业 Hook；<br/>
        /// 96 `create_enterprise_sandbox_policy` 创建企业沙箱策略；97 `update_enterprise_sandbox_policy` 编辑企业沙箱策略；98 `delete_enterprise_sandbox_policy` 删除企业沙箱策略；<br/>
        /// 99 `enable_enterprise_sandbox_policy` 启用企业沙箱策略；100 `disable_enterprise_sandbox_policy` 停用企业沙箱策略；<br/>
        /// 101 `modify_ai_code_tracking_config` 修改 AI 代码追踪配置；102 `delete_enterprise_skill` 删除企业技能；103 `toggle_enterprise_skill` 启用或禁用企业技能；<br/>
        /// 104 `toggle_third_party_skill` 切换三方技能开关；105 `create_enterprise_skill` 创建企业技能；106 `reclaim_seat` 回收席位；107 `add_member_no_invite` 添加成员但不发送邀请；<br/>
        /// 110 `create_department` 创建部门；111 `rename_department` 重命名部门；112 `move_department` 移动部门；113 `delete_department` 删除部门；<br/>
        /// 114 `modify_member_department` 修改成员归属的部门；115 `send_member_invite` 发送成员邀请；116 `modify_department` 修改部门名称或其直属的部门；<br/>
        /// 121 `account_type_change` 修改成员账号类型；122 `modify_early_paygo_config` 修改基础池耗尽前允许提前按量配置。
        /// </summary>
        /// <param name="startTime"></param>
        /// <param name="endTime"></param>
        /// <param name="types"></param>
        /// <param name="userId"></param>
        /// <param name="email"></param>
        /// <param name="page">
        /// Default Value: 1
        /// </param>
        /// <param name="pageSize">
        /// Default Value: 50
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Trae.Admin.ApiException"></exception>
        public async global::System.Threading.Tasks.Task<global::Trae.Admin.ListAdminLogsResponse> ListAdminLogsAsync(
            long startTime,
            long endTime,
            string? types = default,
            string? userId = default,
            string? email = default,
            int? page = default,
            int? pageSize = default,
            global::Trae.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default)
        {
            var __response = await ListAdminLogsAsResponseAsync(
                startTime: startTime,
                endTime: endTime,
                types: types,
                userId: userId,
                email: email,
                page: page,
                pageSize: pageSize,
                requestOptions: requestOptions,
                cancellationToken: cancellationToken
            ).ConfigureAwait(false);

            return __response.Body;
        }
        /// <summary>
        /// 获取管理员操作日志<br/>
        /// 获取指定时间范围内企业管理员的操作日志。响应 `data` 为分页格式 `{items, pagination}`。<br/>
        /// 所需权限：`audit:read`。<br/>
        /// 注意事项：时间跨度（`end_time - start_time`）最大为 90 天。<br/>
        /// 操作类型参考表（`operation_type` → `operation_name`）：<br/>
        /// 1 `add_member` 添加成员；2 `remove_member` 删除成员；3 `modify_permission` 修改成员的权限；4 `transfer_admin` 移交超级管理员权限；<br/>
        /// 5 `modify_info` 修改成员的信息；6 `modify_quota` 修改成员的 Token 配额；7 `modify_company_quota` 修改企业整体 Token 限额；<br/>
        /// 8 `generate_invite_link` 生成邀请链接；9 `join_request` 审批成员通过链接邀请提交的加入申请；10 `member_join` 成员接受邮件邀请加入企业；<br/>
        /// 11 `activate_member` 激活成员；12 `login` 登录 TRAE；13 `logout` 登出 TRAE；14 `export_ide` 导出 TRAE 相关的数据；<br/>
        /// 15 `privacy_mode` 隐私模式相关操作；16 `quota_modify` 修改人均 Token 限额；17 `sso_config` SSO 配置相关操作；<br/>
        /// 18 `force_sso_login` 强制 SSO 登录相关操作；19 `model_config` 模型配置相关操作；20 `export_data` 导出数据分析报表；<br/>
        /// 21 `export_audit_log` 导出审计日志；22 `modify_public_dns_whitelist` 修改 VPC 公共 DNS 白名单；23 `modify_public_dns_status` 开启或关闭 VPC 公网访问；<br/>
        /// 24 `add_repository_limit` 将代码仓库添加至访问限制名单；25 `remove_repository_limit` 将代码仓库从访问限制名单中移除；<br/>
        /// 26 `modify_domain_config` 在火山引擎 TRAE 控制台为访问控制配置专属域名；27 `add_team_document` 新增企业文档集；<br/>
        /// 28 `modify_team_document` 修改企业文档集；29 `delete_team_document` 删除企业文档集；<br/>
        /// 30 `modify_domain_whitelist` 在火山引擎 TRAE 控制台为公网访问配置白名单 ID；31 `modify_domain_whitelist_status` 在火山引擎 TRAE 控制台开启或关闭公网访问；<br/>
        /// 40 `publish_agent` 发布企业智能体；41 `delete_agent` 删除企业智能体；42 `toggle_agent_status` 启用或禁用企业智能体；<br/>
        /// 43 `modify_system_model_quota` 修改系统内置模型的使用限额；44 `modify_custom_model_quota` 修改企业自定义模型的使用限额；<br/>
        /// 45 `create_login_token` 创建登录令牌；46 `revoke_login_token` 撤销登录令牌；<br/>
        /// 50 `add_content_security_rule` 新增内容安全策略；51 `delete_content_security_rule` 删除内容安全策略；52 `enable_content_security_rule` 启用内容安全策略；<br/>
        /// 53 `disable_content_security_rule` 停用内容安全策略；54 `update_content_security_rule` 更新内容安全策略；55 `hit_content_security_rule` 命中内容安全策略；<br/>
        /// 60 `add_command_blacklist` 新增命令黑名单；61 `remove_command_blacklist` 移除命令黑名单；62 `hit_command_blacklist` 命中命令黑名单；<br/>
        /// 70 `add_mcp_whitelist` 新增 MCP 白名单；71 `delete_mcp_whitelist` 删除 MCP 白名单；72 `enable_mcp_whitelist` 启用白名单中的 MCP；<br/>
        /// 73 `disable_mcp_whitelist` 关停白名单中的 MCP；74 `update_mcp_whitelist` 修改白名单中的 MCP；75 `toggle_mcp_whitelist_global` 开启/关闭 MCP 白名单全局开关；<br/>
        /// 80 `create_openapi_key` 创建应用凭证；81 `delete_openapi_key` 删除应用凭证；82 `update_openapi_key` 修改应用凭证调用范围；83 `toggle_openapi_key` 启用或禁用应用凭证；<br/>
        /// 90 `modify_user_model_quota` 批量修改用户模型配额；91 `create_enterprise_hook` 创建企业 Hook；92 `update_enterprise_hook` 修改企业 Hook；<br/>
        /// 93 `delete_enterprise_hook` 删除企业 Hook；94 `enable_enterprise_hook` 启用企业 Hook；95 `disable_enterprise_hook` 禁用企业 Hook；<br/>
        /// 96 `create_enterprise_sandbox_policy` 创建企业沙箱策略；97 `update_enterprise_sandbox_policy` 编辑企业沙箱策略；98 `delete_enterprise_sandbox_policy` 删除企业沙箱策略；<br/>
        /// 99 `enable_enterprise_sandbox_policy` 启用企业沙箱策略；100 `disable_enterprise_sandbox_policy` 停用企业沙箱策略；<br/>
        /// 101 `modify_ai_code_tracking_config` 修改 AI 代码追踪配置；102 `delete_enterprise_skill` 删除企业技能；103 `toggle_enterprise_skill` 启用或禁用企业技能；<br/>
        /// 104 `toggle_third_party_skill` 切换三方技能开关；105 `create_enterprise_skill` 创建企业技能；106 `reclaim_seat` 回收席位；107 `add_member_no_invite` 添加成员但不发送邀请；<br/>
        /// 110 `create_department` 创建部门；111 `rename_department` 重命名部门；112 `move_department` 移动部门；113 `delete_department` 删除部门；<br/>
        /// 114 `modify_member_department` 修改成员归属的部门；115 `send_member_invite` 发送成员邀请；116 `modify_department` 修改部门名称或其直属的部门；<br/>
        /// 121 `account_type_change` 修改成员账号类型；122 `modify_early_paygo_config` 修改基础池耗尽前允许提前按量配置。
        /// </summary>
        /// <param name="startTime"></param>
        /// <param name="endTime"></param>
        /// <param name="types"></param>
        /// <param name="userId"></param>
        /// <param name="email"></param>
        /// <param name="page">
        /// Default Value: 1
        /// </param>
        /// <param name="pageSize">
        /// Default Value: 50
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Trae.Admin.ApiException"></exception>
        public async global::System.Threading.Tasks.Task<global::Trae.Admin.AutoSDKHttpResponse<global::Trae.Admin.ListAdminLogsResponse>> ListAdminLogsAsResponseAsync(
            long startTime,
            long endTime,
            string? types = default,
            string? userId = default,
            string? email = default,
            int? page = default,
            int? pageSize = default,
            global::Trae.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default)
        {
            PrepareArguments(
                client: HttpClient);
            PrepareListAdminLogsArguments(
                httpClient: HttpClient,
                startTime: ref startTime,
                endTime: ref endTime,
                types: ref types,
                userId: ref userId,
                email: ref email,
                page: ref page,
                pageSize: ref pageSize);


            var __authorizations = global::Trae.Admin.EndPointSecurityResolver.ResolveAuthorizations(
                availableAuthorizations: Authorizations,
                securityRequirements: s_ListAdminLogsSecurityRequirements,
                operationName: "ListAdminLogsAsync");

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
                                path: "/openapi/v1/audit/admin-logs",
                                baseUri: HttpClient.BaseAddress);
                            __pathBuilder
                                .AddRequiredParameter("start_time", startTime.ToString()!)
                                .AddRequiredParameter("end_time", endTime.ToString()!)
                                .AddOptionalParameter("types", types)
                                .AddOptionalParameter("user_id", userId)
                                .AddOptionalParameter("email", email)
                                .AddOptionalParameter("page", page?.ToString())
                                .AddOptionalParameter("page_size", pageSize?.ToString())
                                ;
                            var __path = __pathBuilder.ToString();
                __path = global::Trae.Admin.AutoSDKRequestOptionsSupport.AppendQueryParameters(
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
                global::Trae.Admin.AutoSDKRequestOptionsSupport.ApplyHeaders(
                    request: __httpRequest,
                    clientHeaders: Options.Headers,
                    requestHeaders: requestOptions?.Headers);

                PrepareRequest(
                    client: HttpClient,
                    request: __httpRequest);
                PrepareListAdminLogsRequest(
                    httpClient: HttpClient,
                    httpRequestMessage: __httpRequest,
                    startTime: startTime!,
                    endTime: endTime!,
                    types: types,
                    userId: userId,
                    email: email,
                    page: page,
                    pageSize: pageSize);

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
                                operationId: "ListAdminLogs",
                                methodName: "ListAdminLogsAsync",
                                pathTemplate: "\"/openapi/v1/audit/admin-logs\"",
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
                        var __retryDelay = global::Trae.Admin.AutoSDKRequestOptionsSupport.GetRetryDelay(
                            clientOptions: Options,
                            requestOptions: requestOptions,
                            response: null,
                            attempt: __attempt);
                        var __willRetry = __attempt < __maxAttempts && !__effectiveCancellationToken.IsCancellationRequested;
                        await global::Trae.Admin.AutoSDKRequestOptionsSupport.OnAfterErrorAsync(
                            clientOptions: Options,
                            context: global::Trae.Admin.AutoSDKRequestOptionsSupport.CreateHookContext(
                                operationId: "ListAdminLogs",
                                methodName: "ListAdminLogsAsync",
                                pathTemplate: "\"/openapi/v1/audit/admin-logs\"",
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
                                operationId: "ListAdminLogs",
                                methodName: "ListAdminLogsAsync",
                                pathTemplate: "\"/openapi/v1/audit/admin-logs\"",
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
                ProcessListAdminLogsResponse(
                    httpClient: HttpClient,
                    httpResponseMessage: __response);
                if (__response.IsSuccessStatusCode)
                {
                    await global::Trae.Admin.AutoSDKRequestOptionsSupport.OnAfterSuccessAsync(
                            clientOptions: Options,
                            context: global::Trae.Admin.AutoSDKRequestOptionsSupport.CreateHookContext(
                                operationId: "ListAdminLogs",
                                methodName: "ListAdminLogsAsync",
                                pathTemplate: "\"/openapi/v1/audit/admin-logs\"",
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
                    await global::Trae.Admin.AutoSDKRequestOptionsSupport.OnAfterErrorAsync(
                            clientOptions: Options,
                            context: global::Trae.Admin.AutoSDKRequestOptionsSupport.CreateHookContext(
                                operationId: "ListAdminLogs",
                                methodName: "ListAdminLogsAsync",
                                pathTemplate: "\"/openapi/v1/audit/admin-logs\"",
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
                                ProcessListAdminLogsResponseContent(
                                    httpClient: HttpClient,
                                    httpResponseMessage: __response,
                                    content: ref __content);

                                try
                                {
                                    __response.EnsureSuccessStatusCode();

                                    var __value = global::Trae.Admin.ListAdminLogsResponse.FromJson(__content, JsonSerializerContext) ??
                                        throw new global::System.InvalidOperationException($"Response deserialization failed for \"{__content}\" ");
                                    return new global::Trae.Admin.AutoSDKHttpResponse<global::Trae.Admin.ListAdminLogsResponse>(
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

                                    var __value = await global::Trae.Admin.ListAdminLogsResponse.FromJsonStreamAsync(__content, JsonSerializerContext).ConfigureAwait(false) ??
                                        throw new global::System.InvalidOperationException("Response deserialization failed.");
                                    return new global::Trae.Admin.AutoSDKHttpResponse<global::Trae.Admin.ListAdminLogsResponse>(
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
    }
}