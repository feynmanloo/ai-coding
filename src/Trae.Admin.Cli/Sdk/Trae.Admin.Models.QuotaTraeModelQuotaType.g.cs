
#nullable enable

namespace Trae.Admin
{
    /// <summary>
    /// 企业当前对 TRAE 内置模型采用的用量计算模式：<br/>
    /// - `token`：按 Token 计，仅对旧企业版套餐有效。<br/>
    /// - `price`：按金额计（单位：元），仅对新企业版套餐有效。
    /// </summary>
    public enum QuotaTraeModelQuotaType
    {
        /// <summary>
        ///
        /// </summary>
        Price,
        /// <summary>
        ///
        /// </summary>
        Token,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class QuotaTraeModelQuotaTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this QuotaTraeModelQuotaType value)
        {
            return value switch
            {
                QuotaTraeModelQuotaType.Price => "price",
                QuotaTraeModelQuotaType.Token => "token",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static QuotaTraeModelQuotaType? ToEnum(string value)
        {
            return value switch
            {
                "price" => QuotaTraeModelQuotaType.Price,
                "token" => QuotaTraeModelQuotaType.Token,
                _ => null,
            };
        }
    }
}