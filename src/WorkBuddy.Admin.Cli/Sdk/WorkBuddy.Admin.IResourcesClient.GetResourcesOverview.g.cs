#nullable enable

namespace WorkBuddy.Admin
{
    public partial interface IResourcesClient
    {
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
        global::System.Threading.Tasks.Task<global::WorkBuddy.Admin.AllOf<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.GetResourcesOverviewResponse2>> GetResourcesOverviewAsync(
            string enterpriseId,
            global::WorkBuddy.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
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
        global::System.Threading.Tasks.Task<global::WorkBuddy.Admin.AutoSDKHttpResponse<global::WorkBuddy.Admin.AllOf<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.GetResourcesOverviewResponse2>>> GetResourcesOverviewAsResponseAsync(
            string enterpriseId,
            global::WorkBuddy.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}