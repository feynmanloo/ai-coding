
#nullable enable

namespace WorkBuddy.Admin
{
    /// <summary>
    /// Example: scope_list
    /// </summary>
    public enum SetExpertVisibilityRequestType
    {
        /// <summary>
        ///
        /// </summary>
        All,
        /// <summary>
        ///
        /// </summary>
        ScopeList,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class SetExpertVisibilityRequestTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this SetExpertVisibilityRequestType value)
        {
            return value switch
            {
                SetExpertVisibilityRequestType.All => "all",
                SetExpertVisibilityRequestType.ScopeList => "scope_list",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static SetExpertVisibilityRequestType? ToEnum(string value)
        {
            return value switch
            {
                "all" => SetExpertVisibilityRequestType.All,
                "scope_list" => SetExpertVisibilityRequestType.ScopeList,
                _ => null,
            };
        }
    }
}