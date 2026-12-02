
#nullable enable

namespace Qoder.Admin
{
    /// <summary>
    /// 席位·月余额批次分页结果。
    /// </summary>
    public sealed partial class ListSeatMonthBatchesResponse
    {
        /// <summary>
        /// 席位·月余额批次列表。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("seatMonthBatches")]
        public global::System.Collections.Generic.IList<global::Qoder.Admin.UsageSeatMonthBatch>? SeatMonthBatches { get; set; }

        /// <summary>
        /// 本次请求的每页数量。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("pageSize")]
        public int? PageSize { get; set; }

        /// <summary>
        /// 下一页游标（作为下一次请求的 `pageToken`），为空时不返回，表示已到最后一页。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("nextToken")]
        public string? NextToken { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ListSeatMonthBatchesResponse" /> class.
        /// </summary>
        /// <param name="seatMonthBatches">
        /// 席位·月余额批次列表。
        /// </param>
        /// <param name="pageSize">
        /// 本次请求的每页数量。
        /// </param>
        /// <param name="nextToken">
        /// 下一页游标（作为下一次请求的 `pageToken`），为空时不返回，表示已到最后一页。
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ListSeatMonthBatchesResponse(
            global::System.Collections.Generic.IList<global::Qoder.Admin.UsageSeatMonthBatch>? seatMonthBatches,
            int? pageSize,
            string? nextToken)
        {
            this.SeatMonthBatches = seatMonthBatches;
            this.PageSize = pageSize;
            this.NextToken = nextToken;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ListSeatMonthBatchesResponse" /> class.
        /// </summary>
        public ListSeatMonthBatchesResponse()
        {
        }

    }
}