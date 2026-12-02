
#nullable enable

namespace WorkBuddy.Admin
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class UploadExpertResponseData
    {
        /// <summary>
        /// Example: ex-123
        /// </summary>
        /// <example>ex-123</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("expertId")]
        public string? ExpertId { get; set; }

        /// <summary>
        /// Example: custom
        /// </summary>
        /// <example>custom</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("source")]
        public string? Source { get; set; }

        /// <summary>
        /// Example: draft
        /// </summary>
        /// <example>draft</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("publishStatus")]
        public string? PublishStatus { get; set; }

        /// <summary>
        /// Example: true
        /// </summary>
        /// <example>true</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("visibilitySaved")]
        public bool? VisibilitySaved { get; set; }

        /// <summary>
        /// 仅当上传了 package 时返回
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("zip")]
        public global::WorkBuddy.Admin.UploadExpertResponseDataZip? Zip { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="UploadExpertResponseData" /> class.
        /// </summary>
        /// <param name="expertId">
        /// Example: ex-123
        /// </param>
        /// <param name="source">
        /// Example: custom
        /// </param>
        /// <param name="publishStatus">
        /// Example: draft
        /// </param>
        /// <param name="visibilitySaved">
        /// Example: true
        /// </param>
        /// <param name="zip">
        /// 仅当上传了 package 时返回
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public UploadExpertResponseData(
            string? expertId,
            string? source,
            string? publishStatus,
            bool? visibilitySaved,
            global::WorkBuddy.Admin.UploadExpertResponseDataZip? zip)
        {
            this.ExpertId = expertId;
            this.Source = source;
            this.PublishStatus = publishStatus;
            this.VisibilitySaved = visibilitySaved;
            this.Zip = zip;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="UploadExpertResponseData" /> class.
        /// </summary>
        public UploadExpertResponseData()
        {
        }

    }
}