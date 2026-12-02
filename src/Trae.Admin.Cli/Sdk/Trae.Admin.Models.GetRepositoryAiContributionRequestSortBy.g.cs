
#nullable enable

namespace Trae.Admin
{
    /// <summary>
    /// 排序字段。<br/>
    /// Default Value: ai_contribution_rate
    /// </summary>
    public enum GetRepositoryAiContributionRequestSortBy
    {
        /// <summary>
        ///
        /// </summary>
        AiCommitLines,
        /// <summary>
        ///
        /// </summary>
        AiContributionRate,
        /// <summary>
        ///
        /// </summary>
        TotalCommitLines,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class GetRepositoryAiContributionRequestSortByExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this GetRepositoryAiContributionRequestSortBy value)
        {
            return value switch
            {
                GetRepositoryAiContributionRequestSortBy.AiCommitLines => "ai_commit_lines",
                GetRepositoryAiContributionRequestSortBy.AiContributionRate => "ai_contribution_rate",
                GetRepositoryAiContributionRequestSortBy.TotalCommitLines => "total_commit_lines",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static GetRepositoryAiContributionRequestSortBy? ToEnum(string value)
        {
            return value switch
            {
                "ai_commit_lines" => GetRepositoryAiContributionRequestSortBy.AiCommitLines,
                "ai_contribution_rate" => GetRepositoryAiContributionRequestSortBy.AiContributionRate,
                "total_commit_lines" => GetRepositoryAiContributionRequestSortBy.TotalCommitLines,
                _ => null,
            };
        }
    }
}