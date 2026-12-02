
#nullable enable

namespace Trae.Admin
{
    /// <summary>
    /// 产生用量的客户端：<br/>
    /// - `ide`：TRAE<br/>
    /// - `plugin`：TRAE Plugin<br/>
    /// - `cli`：TRAE CLI<br/>
    /// - `solo_desktop_code` / `solo_desktop_work` / `solo_desktop_design`：TraeWork 桌面版的 Code / Work / Design 模式<br/>
    /// - `solo_web_code` / `solo_web_work` / `solo_web_design`：TraeWork 网页版的 Code / Work / Design 模式<br/>
    /// - `solo_mobile_code` / `solo_mobile_work`：TRAE 移动端的 Code / Work 模式
    /// </summary>
    public enum UsageDetailItemClient
    {
        /// <summary>
        ///
        /// </summary>
        Cli,
        /// <summary>
        ///
        /// </summary>
        Ide,
        /// <summary>
        ///
        /// </summary>
        Plugin,
        /// <summary>
        ///
        /// </summary>
        SoloDesktopCode,
        /// <summary>
        ///
        /// </summary>
        SoloDesktopDesign,
        /// <summary>
        ///
        /// </summary>
        SoloDesktopWork,
        /// <summary>
        ///
        /// </summary>
        SoloMobileCode,
        /// <summary>
        ///
        /// </summary>
        SoloMobileWork,
        /// <summary>
        ///
        /// </summary>
        SoloWebCode,
        /// <summary>
        ///
        /// </summary>
        SoloWebDesign,
        /// <summary>
        ///
        /// </summary>
        SoloWebWork,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class UsageDetailItemClientExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this UsageDetailItemClient value)
        {
            return value switch
            {
                UsageDetailItemClient.Cli => "cli",
                UsageDetailItemClient.Ide => "ide",
                UsageDetailItemClient.Plugin => "plugin",
                UsageDetailItemClient.SoloDesktopCode => "solo_desktop_code",
                UsageDetailItemClient.SoloDesktopDesign => "solo_desktop_design",
                UsageDetailItemClient.SoloDesktopWork => "solo_desktop_work",
                UsageDetailItemClient.SoloMobileCode => "solo_mobile_code",
                UsageDetailItemClient.SoloMobileWork => "solo_mobile_work",
                UsageDetailItemClient.SoloWebCode => "solo_web_code",
                UsageDetailItemClient.SoloWebDesign => "solo_web_design",
                UsageDetailItemClient.SoloWebWork => "solo_web_work",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static UsageDetailItemClient? ToEnum(string value)
        {
            return value switch
            {
                "cli" => UsageDetailItemClient.Cli,
                "ide" => UsageDetailItemClient.Ide,
                "plugin" => UsageDetailItemClient.Plugin,
                "solo_desktop_code" => UsageDetailItemClient.SoloDesktopCode,
                "solo_desktop_design" => UsageDetailItemClient.SoloDesktopDesign,
                "solo_desktop_work" => UsageDetailItemClient.SoloDesktopWork,
                "solo_mobile_code" => UsageDetailItemClient.SoloMobileCode,
                "solo_mobile_work" => UsageDetailItemClient.SoloMobileWork,
                "solo_web_code" => UsageDetailItemClient.SoloWebCode,
                "solo_web_design" => UsageDetailItemClient.SoloWebDesign,
                "solo_web_work" => UsageDetailItemClient.SoloWebWork,
                _ => null,
            };
        }
    }
}