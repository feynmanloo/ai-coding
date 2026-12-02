#nullable enable

namespace Trae.Admin
{
    public partial interface IAuditClient
    {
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
        global::System.Threading.Tasks.Task<global::Trae.Admin.ListAdminLogsResponse> ListAdminLogsAsync(
            long startTime,
            long endTime,
            string? types = default,
            string? userId = default,
            string? email = default,
            int? page = default,
            int? pageSize = default,
            global::Trae.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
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
        global::System.Threading.Tasks.Task<global::Trae.Admin.AutoSDKHttpResponse<global::Trae.Admin.ListAdminLogsResponse>> ListAdminLogsAsResponseAsync(
            long startTime,
            long endTime,
            string? types = default,
            string? userId = default,
            string? email = default,
            int? page = default,
            int? pageSize = default,
            global::Trae.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}