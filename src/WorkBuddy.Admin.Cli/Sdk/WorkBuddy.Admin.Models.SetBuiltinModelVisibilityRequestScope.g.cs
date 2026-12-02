
#nullable enable

namespace WorkBuddy.Admin
{
    /// <summary>
    /// 可见范围：all=全员可见，specified=指定白名单<br/>
    /// Example: specified
    /// </summary>
    public enum SetBuiltinModelVisibilityRequestScope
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
    public static class SetBuiltinModelVisibilityRequestScopeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this SetBuiltinModelVisibilityRequestScope value)
        {
            return value switch
            {
                SetBuiltinModelVisibilityRequestScope.All => "all",
                SetBuiltinModelVisibilityRequestScope.Specified => "specified",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static SetBuiltinModelVisibilityRequestScope? ToEnum(string value)
        {
            return value switch
            {
                "all" => SetBuiltinModelVisibilityRequestScope.All,
                "specified" => SetBuiltinModelVisibilityRequestScope.Specified,
                _ => null,
            };
        }
    }
}