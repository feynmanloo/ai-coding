
#nullable enable

namespace WorkBuddy.Admin
{
    /// <summary>
    /// 作用范围：all=全员可见，specified=指定白名单<br/>
    /// Example: specified
    /// </summary>
    public enum SetModelVisibilityRequestScope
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
    public static class SetModelVisibilityRequestScopeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this SetModelVisibilityRequestScope value)
        {
            return value switch
            {
                SetModelVisibilityRequestScope.All => "all",
                SetModelVisibilityRequestScope.Specified => "specified",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static SetModelVisibilityRequestScope? ToEnum(string value)
        {
            return value switch
            {
                "all" => SetModelVisibilityRequestScope.All,
                "specified" => SetModelVisibilityRequestScope.Specified,
                _ => null,
            };
        }
    }
}