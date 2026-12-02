
#nullable enable

namespace Qoder.Admin
{
    /// <summary>
    /// 可导入状态。
    /// </summary>
    public enum MarketplaceCandidateStatus
    {
        /// <summary>
        ///
        /// </summary>
        ConfirmRequired,
        /// <summary>
        ///
        /// </summary>
        Importable,
        /// <summary>
        ///
        /// </summary>
        NotImportable,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class MarketplaceCandidateStatusExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this MarketplaceCandidateStatus value)
        {
            return value switch
            {
                MarketplaceCandidateStatus.ConfirmRequired => "confirm_required",
                MarketplaceCandidateStatus.Importable => "importable",
                MarketplaceCandidateStatus.NotImportable => "not_importable",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static MarketplaceCandidateStatus? ToEnum(string value)
        {
            return value switch
            {
                "confirm_required" => MarketplaceCandidateStatus.ConfirmRequired,
                "importable" => MarketplaceCandidateStatus.Importable,
                "not_importable" => MarketplaceCandidateStatus.NotImportable,
                _ => null,
            };
        }
    }
}