
#nullable enable

namespace WorkBuddy.Admin
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class DeleteSkillResponseData
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("orphanPolicies")]
        public global::System.Collections.Generic.IList<global::WorkBuddy.Admin.DeleteSkillResponseDataOrphanPolicie>? OrphanPolicies { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="DeleteSkillResponseData" /> class.
        /// </summary>
        /// <param name="orphanPolicies"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public DeleteSkillResponseData(
            global::System.Collections.Generic.IList<global::WorkBuddy.Admin.DeleteSkillResponseDataOrphanPolicie>? orphanPolicies)
        {
            this.OrphanPolicies = orphanPolicies;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="DeleteSkillResponseData" /> class.
        /// </summary>
        public DeleteSkillResponseData()
        {
        }

    }
}