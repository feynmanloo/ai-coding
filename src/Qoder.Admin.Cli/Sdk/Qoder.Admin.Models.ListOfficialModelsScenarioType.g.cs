
#nullable enable

namespace Qoder.Admin
{
    /// <summary>
    ///
    /// </summary>
    public enum ListOfficialModelsScenarioType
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
    public static class ListOfficialModelsScenarioTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ListOfficialModelsScenarioType value)
        {
            return value switch
            {
                ListOfficialModelsScenarioType.Experts => "experts",
                ListOfficialModelsScenarioType.General => "general",
                ListOfficialModelsScenarioType.Qoderwork => "qoderwork",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ListOfficialModelsScenarioType? ToEnum(string value)
        {
            return value switch
            {
                "experts" => ListOfficialModelsScenarioType.Experts,
                "general" => ListOfficialModelsScenarioType.General,
                "qoderwork" => ListOfficialModelsScenarioType.Qoderwork,
                _ => null,
            };
        }
    }
}