
#nullable enable

namespace Qoder.Admin
{
    /// <summary>
    /// 类型：`added`（新增）、`deleted`（删除）。
    /// </summary>
    public enum AiCodeRangeAnnotationGroupType
    {
        /// <summary>
        ///
        /// </summary>
        Added,
        /// <summary>
        ///
        /// </summary>
        Deleted,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class AiCodeRangeAnnotationGroupTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AiCodeRangeAnnotationGroupType value)
        {
            return value switch
            {
                AiCodeRangeAnnotationGroupType.Added => "added",
                AiCodeRangeAnnotationGroupType.Deleted => "deleted",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AiCodeRangeAnnotationGroupType? ToEnum(string value)
        {
            return value switch
            {
                "added" => AiCodeRangeAnnotationGroupType.Added,
                "deleted" => AiCodeRangeAnnotationGroupType.Deleted,
                _ => null,
            };
        }
    }
}