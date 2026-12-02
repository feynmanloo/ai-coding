
#nullable enable

namespace WorkBuddy.Admin
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class ClientFilterDataItem
    {
        /// <summary>
        /// 客户端ID<br/>
        /// Example: VSCode
        /// </summary>
        /// <example>VSCode</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("clientId")]
        public string? ClientId { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("versions")]
        public global::WorkBuddy.Admin.ClientFilterDataItemVersions? Versions { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ClientFilterDataItem" /> class.
        /// </summary>
        /// <param name="clientId">
        /// 客户端ID<br/>
        /// Example: VSCode
        /// </param>
        /// <param name="versions"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ClientFilterDataItem(
            string? clientId,
            global::WorkBuddy.Admin.ClientFilterDataItemVersions? versions)
        {
            this.ClientId = clientId;
            this.Versions = versions;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ClientFilterDataItem" /> class.
        /// </summary>
        public ClientFilterDataItem()
        {
        }

    }
}