
#nullable enable

namespace WorkBuddy.Admin
{
    /// <summary>
    /// 限量类型：limited（有限量）、unlimited（不限量）<br/>
    /// Example: limited
    /// </summary>
    public enum UpdateUsageDepartmentQuotaRequestLimitType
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
    public static class UpdateUsageDepartmentQuotaRequestLimitTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this UpdateUsageDepartmentQuotaRequestLimitType value)
        {
            return value switch
            {
                UpdateUsageDepartmentQuotaRequestLimitType.Limited => "limited",
                UpdateUsageDepartmentQuotaRequestLimitType.Unlimited => "unlimited",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static UpdateUsageDepartmentQuotaRequestLimitType? ToEnum(string value)
        {
            return value switch
            {
                "limited" => UpdateUsageDepartmentQuotaRequestLimitType.Limited,
                "unlimited" => UpdateUsageDepartmentQuotaRequestLimitType.Unlimited,
                _ => null,
            };
        }
    }
}