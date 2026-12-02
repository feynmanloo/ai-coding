
#nullable enable

namespace WorkBuddy.Admin
{
    /// <summary>
    /// 限量类型：limited（有限量）、unlimited（不限量）<br/>
    /// Example: limited
    /// </summary>
    public enum UpdateUsageMemberQuotaRequestLimitType
    {
        /// <summary>
        ///
        /// </summary>
        Limited,
        /// <summary>
        ///
        /// </summary>
        Unlimited,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class UpdateUsageMemberQuotaRequestLimitTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this UpdateUsageMemberQuotaRequestLimitType value)
        {
            return value switch
            {
                UpdateUsageMemberQuotaRequestLimitType.Limited => "limited",
                UpdateUsageMemberQuotaRequestLimitType.Unlimited => "unlimited",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static UpdateUsageMemberQuotaRequestLimitType? ToEnum(string value)
        {
            return value switch
            {
                "limited" => UpdateUsageMemberQuotaRequestLimitType.Limited,
                "unlimited" => UpdateUsageMemberQuotaRequestLimitType.Unlimited,
                _ => null,
            };
        }
    }
}