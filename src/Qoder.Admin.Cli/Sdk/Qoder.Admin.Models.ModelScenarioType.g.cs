
#nullable enable

namespace Qoder.Admin
{
    /// <summary>
    /// 场景类型。
    /// </summary>
    public enum ModelScenarioType
    {
        /// <summary>
        ///
        /// </summary>
        Experts,
        /// <summary>
        ///
        /// </summary>
        General,
        /// <summary>
        ///
        /// </summary>
        Qoderwork,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class ModelScenarioTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ModelScenarioType value)
        {
            return value switch
            {
                ModelScenarioType.Experts => "experts",
                ModelScenarioType.General => "general",
                ModelScenarioType.Qoderwork => "qoderwork",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ModelScenarioType? ToEnum(string value)
        {
            return value switch
            {
                "experts" => ModelScenarioType.Experts,
                "general" => ModelScenarioType.General,
                "qoderwork" => ModelScenarioType.Qoderwork,
                _ => null,
            };
        }
    }
}