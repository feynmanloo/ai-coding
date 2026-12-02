
#nullable enable

namespace WorkBuddy.Admin
{
    /// <summary>
    /// 可见范围<br/>
    /// Example: specified
    /// </summary>
    public enum SetCustomModelVisibilityRequestScope
    {
        /// <summary>
        ///
        /// </summary>
        All,
        /// <summary>
        ///
        /// </summary>
        Specified,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class SetCustomModelVisibilityRequestScopeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this SetCustomModelVisibilityRequestScope value)
        {
            return value switch
            {
                SetCustomModelVisibilityRequestScope.All => "all",
                SetCustomModelVisibilityRequestScope.Specified => "specified",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static SetCustomModelVisibilityRequestScope? ToEnum(string value)
        {
            return value switch
            {
                "all" => SetCustomModelVisibilityRequestScope.All,
                "specified" => SetCustomModelVisibilityRequestScope.Specified,
                _ => null,
            };
        }
    }
}