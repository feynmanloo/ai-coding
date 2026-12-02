
#nullable enable

namespace Trae.Admin
{
    /// <summary>
    /// 排序方向。<br/>
    /// Default Value: desc
    /// </summary>
    public enum GetRepositoryAiContributionRequestOrder
    {
        /// <summary>
        ///
        /// </summary>
        Asc,
        /// <summary>
        ///
        /// </summary>
        Desc,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class GetRepositoryAiContributionRequestOrderExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this GetRepositoryAiContributionRequestOrder value)
        {
            return value switch
            {
                GetRepositoryAiContributionRequestOrder.Asc => "asc",
                GetRepositoryAiContributionRequestOrder.Desc => "desc",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static GetRepositoryAiContributionRequestOrder? ToEnum(string value)
        {
            return value switch
            {
                "asc" => GetRepositoryAiContributionRequestOrder.Asc,
                "desc" => GetRepositoryAiContributionRequestOrder.Desc,
                _ => null,
            };
        }
    }
}