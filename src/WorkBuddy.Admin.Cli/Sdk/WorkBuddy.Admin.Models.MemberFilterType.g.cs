
#nullable enable

namespace WorkBuddy.Admin
{
    /// <summary>
    /// 筛选类型<br/>
    /// Example: all
    /// </summary>
    public enum MemberFilterType
    {
        /// <summary>
        ///
        /// </summary>
        All,
        /// <summary>
        ///
        /// </summary>
        Selected,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class MemberFilterTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this MemberFilterType value)
        {
            return value switch
            {
                MemberFilterType.All => "all",
                MemberFilterType.Selected => "selected",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static MemberFilterType? ToEnum(string value)
        {
            return value switch
            {
                "all" => MemberFilterType.All,
                "selected" => MemberFilterType.Selected,
                _ => null,
            };
        }
    }
}