
#nullable enable

namespace WorkBuddy.Admin
{
    /// <summary>
    /// 资源类型。credit=积分；license=席位<br/>
    /// Example: credit
    /// </summary>
    public enum GetResourcesOverviewResponseDataItemResourceType
    {
        /// <summary>
        ///
        /// </summary>
        Credit,
        /// <summary>
        ///
        /// </summary>
        License,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class GetResourcesOverviewResponseDataItemResourceTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this GetResourcesOverviewResponseDataItemResourceType value)
        {
            return value switch
            {
                GetResourcesOverviewResponseDataItemResourceType.Credit => "credit",
                GetResourcesOverviewResponseDataItemResourceType.License => "license",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static GetResourcesOverviewResponseDataItemResourceType? ToEnum(string value)
        {
            return value switch
            {
                "credit" => GetResourcesOverviewResponseDataItemResourceType.Credit,
                "license" => GetResourcesOverviewResponseDataItemResourceType.License,
                _ => null,
            };
        }
    }
}