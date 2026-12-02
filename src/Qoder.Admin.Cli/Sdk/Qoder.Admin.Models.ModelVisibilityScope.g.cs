
#nullable enable

namespace Qoder.Admin
{
    /// <summary>
    /// 可见范围：<br/>
    /// - `all`：全组织可见，`groupIds` 必须为空；<br/>
    /// - `group`：仅名单内群组成员可见，`groupIds` 至少 1 项；<br/>
    /// - `exclude_group`：名单内群组成员不可见、其他成员可见，`groupIds` 至少 1 项；<br/>
    /// - `none`：全组织不可见，`groupIds` 必须为空。<br/>
    /// 用户属于名单中任一群组即视为命中名单。
    /// </summary>
    public enum ModelVisibilityScope
    {
        /// <summary>
        ///
        /// </summary>
        All,
        /// <summary>
        ///
        /// </summary>
        ExcludeGroup,
        /// <summary>
        ///
        /// </summary>
        Group,
        /// <summary>
        ///
        /// </summary>
        None,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class ModelVisibilityScopeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ModelVisibilityScope value)
        {
            return value switch
            {
                ModelVisibilityScope.All => "all",
                ModelVisibilityScope.ExcludeGroup => "exclude_group",
                ModelVisibilityScope.Group => "group",
                ModelVisibilityScope.None => "none",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ModelVisibilityScope? ToEnum(string value)
        {
            return value switch
            {
                "all" => ModelVisibilityScope.All,
                "exclude_group" => ModelVisibilityScope.ExcludeGroup,
                "group" => ModelVisibilityScope.Group,
                "none" => ModelVisibilityScope.None,
                _ => null,
            };
        }
    }
}