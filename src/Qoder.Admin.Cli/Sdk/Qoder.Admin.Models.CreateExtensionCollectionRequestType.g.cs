
#nullable enable

namespace Qoder.Admin
{
    /// <summary>
    /// 集合类型；创建后不可修改。
    /// </summary>
    public enum CreateExtensionCollectionRequestType
    {
        /// <summary>
        ///
        /// </summary>
        Connector,
        /// <summary>
        ///
        /// </summary>
        Plugin,
        /// <summary>
        ///
        /// </summary>
        Skill,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class CreateExtensionCollectionRequestTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this CreateExtensionCollectionRequestType value)
        {
            return value switch
            {
                CreateExtensionCollectionRequestType.Connector => "connector",
                CreateExtensionCollectionRequestType.Plugin => "plugin",
                CreateExtensionCollectionRequestType.Skill => "skill",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static CreateExtensionCollectionRequestType? ToEnum(string value)
        {
            return value switch
            {
                "connector" => CreateExtensionCollectionRequestType.Connector,
                "plugin" => CreateExtensionCollectionRequestType.Plugin,
                "skill" => CreateExtensionCollectionRequestType.Skill,
                _ => null,
            };
        }
    }
}