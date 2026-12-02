
#nullable enable

namespace WorkBuddy.Admin
{
    /// <summary>
    /// 来源类型。<br/>
    /// fixedPackage=订阅包（月固定用量）；<br/>
    /// additionalPackage=加量包；<br/>
    /// enterpriseGiftPackage=企业权益赠送包；<br/>
    /// userExclusiveGiftPackage=用户独享赠送包（暂未接入，保留占位）<br/>
    /// Example: fixedPackage
    /// </summary>
    public enum GetResourcesOverviewResponseDataItemSourceSourceType
    {
        /// <summary>
        ///
        /// </summary>
        AdditionalPackage,
        /// <summary>
        ///
        /// </summary>
        EnterpriseGiftPackage,
        /// <summary>
        ///
        /// </summary>
        FixedPackage,
        /// <summary>
        ///
        /// </summary>
        UserExclusiveGiftPackage,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class GetResourcesOverviewResponseDataItemSourceSourceTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this GetResourcesOverviewResponseDataItemSourceSourceType value)
        {
            return value switch
            {
                GetResourcesOverviewResponseDataItemSourceSourceType.AdditionalPackage => "additionalPackage",
                GetResourcesOverviewResponseDataItemSourceSourceType.EnterpriseGiftPackage => "enterpriseGiftPackage",
                GetResourcesOverviewResponseDataItemSourceSourceType.FixedPackage => "fixedPackage",
                GetResourcesOverviewResponseDataItemSourceSourceType.UserExclusiveGiftPackage => "userExclusiveGiftPackage",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static GetResourcesOverviewResponseDataItemSourceSourceType? ToEnum(string value)
        {
            return value switch
            {
                "additionalPackage" => GetResourcesOverviewResponseDataItemSourceSourceType.AdditionalPackage,
                "enterpriseGiftPackage" => GetResourcesOverviewResponseDataItemSourceSourceType.EnterpriseGiftPackage,
                "fixedPackage" => GetResourcesOverviewResponseDataItemSourceSourceType.FixedPackage,
                "userExclusiveGiftPackage" => GetResourcesOverviewResponseDataItemSourceSourceType.UserExclusiveGiftPackage,
                _ => null,
            };
        }
    }
}