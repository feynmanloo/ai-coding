
#nullable enable

namespace Qoder.Admin
{
    /// <summary>
    /// 失败原因：`not_found` 用户不存在；`not_in_org` 用户当前不是该组织成员；`not_unassigned` 成员已经属于正式计费组。
    /// </summary>
    public enum BillingGroupResolveFailureReason
    {
        /// <summary>
        ///
        /// </summary>
        NotFound,
        /// <summary>
        ///
        /// </summary>
        NotInOrg,
        /// <summary>
        ///
        /// </summary>
        NotUnassigned,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class BillingGroupResolveFailureReasonExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this BillingGroupResolveFailureReason value)
        {
            return value switch
            {
                BillingGroupResolveFailureReason.NotFound => "not_found",
                BillingGroupResolveFailureReason.NotInOrg => "not_in_org",
                BillingGroupResolveFailureReason.NotUnassigned => "not_unassigned",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static BillingGroupResolveFailureReason? ToEnum(string value)
        {
            return value switch
            {
                "not_found" => BillingGroupResolveFailureReason.NotFound,
                "not_in_org" => BillingGroupResolveFailureReason.NotInOrg,
                "not_unassigned" => BillingGroupResolveFailureReason.NotUnassigned,
                _ => null,
            };
        }
    }
}