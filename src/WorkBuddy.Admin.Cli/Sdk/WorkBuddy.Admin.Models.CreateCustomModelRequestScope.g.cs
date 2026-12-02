
#nullable enable

namespace WorkBuddy.Admin
{
    /// <summary>
    /// 可见范围<br/>
    /// Example: all
    /// </summary>
    public enum CreateCustomModelRequestScope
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
    public static class CreateCustomModelRequestScopeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this CreateCustomModelRequestScope value)
        {
            return value switch
            {
                CreateCustomModelRequestScope.All => "all",
                CreateCustomModelRequestScope.Specified => "specified",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static CreateCustomModelRequestScope? ToEnum(string value)
        {
            return value switch
            {
                "all" => CreateCustomModelRequestScope.All,
                "specified" => CreateCustomModelRequestScope.Specified,
                _ => null,
            };
        }
    }
}