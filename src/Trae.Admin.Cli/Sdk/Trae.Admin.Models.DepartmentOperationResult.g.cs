
#nullable enable

namespace Trae.Admin
{
    /// <summary>
    /// 操作结果。
    /// </summary>
    public sealed partial class DepartmentOperationResult
    {
        /// <summary>
        /// 是否操作成功。成功时为 `true`，失败时为 `false`。<br/>
        /// Example: true
        /// </summary>
        /// <example>true</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("success")]
        public bool? Success { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="DepartmentOperationResult" /> class.
        /// </summary>
        /// <param name="success">
        /// 是否操作成功。成功时为 `true`，失败时为 `false`。<br/>
        /// Example: true
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public DepartmentOperationResult(
            bool? success)
        {
            this.Success = success;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="DepartmentOperationResult" /> class.
        /// </summary>
        public DepartmentOperationResult()
        {
        }

    }
}