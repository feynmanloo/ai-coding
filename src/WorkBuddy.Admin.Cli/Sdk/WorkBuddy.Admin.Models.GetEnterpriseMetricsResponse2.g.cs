
#nullable enable

namespace WorkBuddy.Admin
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class GetEnterpriseMetricsResponse2
    {
        /// <summary>
        /// 返回的指标数据对象。<br/>
        /// - 键名是请求参数 `queries` 中指定的指标名称。<br/>
        /// - 值为该指标的数据数组，包含两个子数组：<br/>
        ///   - 第一个子数组：时间戳列表。<br/>
        ///   - 第二个子数组：对应的指标值列表（可能为 null）。<br/>
        /// Example: {"activeUserNum":[[1742428800000],[1]],"characterIncreaseNum":[[1742428800000],[348]],"chatActiveUserNum":[[1742428800000],["openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464"]],"chatNum":[[1742428800000],[0]],"completionAcceptCharacterNum":[[1742428800000],[7]],"completionAcceptCharacterRate":[[1742428800000],[0.10606060606060606]],"completionAcceptLineNum":[[1742428800000],[1]],"completionAcceptLineRate":[[1742428800000],[0.16666666666666666]],"completionAcceptNum":[[1742428800000],[1]],"completionAcceptRate":[[1742428800000],[0.16666666666666666]],"completionActiveUserNum":[[1742428800000],[1]],"completionCharacterNum":[[1742428800000],[66]],"completionGenerateCharacterRate":[[1742428800000],[0.020114942528735632]],"completionGenerateLineRate":[[1742428800000],[0.2]],"completionLineNum":[[1742428800000],[6]],"completionNum":[[1742428800000],[6]],"lineIncreaseNum":[[1742428800000],[5]]}
        /// </summary>
        /// <example>{"activeUserNum":[[1742428800000],[1]],"characterIncreaseNum":[[1742428800000],[348]],"chatActiveUserNum":[[1742428800000],["openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464"]],"chatNum":[[1742428800000],[0]],"completionAcceptCharacterNum":[[1742428800000],[7]],"completionAcceptCharacterRate":[[1742428800000],[0.10606060606060606]],"completionAcceptLineNum":[[1742428800000],[1]],"completionAcceptLineRate":[[1742428800000],[0.16666666666666666]],"completionAcceptNum":[[1742428800000],[1]],"completionAcceptRate":[[1742428800000],[0.16666666666666666]],"completionActiveUserNum":[[1742428800000],[1]],"completionCharacterNum":[[1742428800000],[66]],"completionGenerateCharacterRate":[[1742428800000],[0.020114942528735632]],"completionGenerateLineRate":[[1742428800000],[0.2]],"completionLineNum":[[1742428800000],[6]],"completionNum":[[1742428800000],[6]],"lineIncreaseNum":[[1742428800000],[5]]}</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("data")]
        public global::System.Collections.Generic.Dictionary<string, global::System.Collections.Generic.IList<global::System.Collections.Generic.IList<byte[]>>>? Data { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="GetEnterpriseMetricsResponse2" /> class.
        /// </summary>
        /// <param name="data">
        /// 返回的指标数据对象。<br/>
        /// - 键名是请求参数 `queries` 中指定的指标名称。<br/>
        /// - 值为该指标的数据数组，包含两个子数组：<br/>
        ///   - 第一个子数组：时间戳列表。<br/>
        ///   - 第二个子数组：对应的指标值列表（可能为 null）。<br/>
        /// Example: {"activeUserNum":[[1742428800000],[1]],"characterIncreaseNum":[[1742428800000],[348]],"chatActiveUserNum":[[1742428800000],["openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464"]],"chatNum":[[1742428800000],[0]],"completionAcceptCharacterNum":[[1742428800000],[7]],"completionAcceptCharacterRate":[[1742428800000],[0.10606060606060606]],"completionAcceptLineNum":[[1742428800000],[1]],"completionAcceptLineRate":[[1742428800000],[0.16666666666666666]],"completionAcceptNum":[[1742428800000],[1]],"completionAcceptRate":[[1742428800000],[0.16666666666666666]],"completionActiveUserNum":[[1742428800000],[1]],"completionCharacterNum":[[1742428800000],[66]],"completionGenerateCharacterRate":[[1742428800000],[0.020114942528735632]],"completionGenerateLineRate":[[1742428800000],[0.2]],"completionLineNum":[[1742428800000],[6]],"completionNum":[[1742428800000],[6]],"lineIncreaseNum":[[1742428800000],[5]]}
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public GetEnterpriseMetricsResponse2(
            global::System.Collections.Generic.Dictionary<string, global::System.Collections.Generic.IList<global::System.Collections.Generic.IList<byte[]>>>? data)
        {
            this.Data = data;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GetEnterpriseMetricsResponse2" /> class.
        /// </summary>
        public GetEnterpriseMetricsResponse2()
        {
        }

    }
}