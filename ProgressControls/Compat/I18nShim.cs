using System.Globalization;
using GetText;

namespace Localizer;

/// <summary>
/// 1.4.5.6 适配：原实现通过反射读取 TShockAPI.I18n.TranslationCultureInfo 并加载
/// 内嵌的 i18n.*.mo 翻译文件（依赖 GetText.Catalog）。6.1.0 起该反射路径不稳定、
/// 且服务器不带 GetText.dll，这里改成直通实现：
/// 直接返回源码里的中文原文 / 用当前区域性格式化插值字符串。
/// 行为差异：非中文客户端不再得到 en-US/es-ES/ru-RU 翻译，统一回退中文原文。
/// </summary>
internal static class I18n
{
    public static string GetString(FormattableStringAdapter text) => text.Text ?? string.Empty;

    public static string GetString(FormattableStringAdapter text, params object[] args)
        => string.Format(CultureInfo.CurrentCulture, text.Text ?? string.Empty, args);

    public static string GetString(FormattableString text)
        => text?.ToString(CultureInfo.CurrentCulture) ?? string.Empty;

    public static string GetString(FormattableString text, params object[] args)
        => string.Format(CultureInfo.CurrentCulture, text?.Format ?? string.Empty, args);

    public static string GetPluralString(FormattableStringAdapter text, FormattableStringAdapter pluralText, long n)
        => n == 1 ? text.Text : pluralText.Text;

    public static string GetPluralString(FormattableStringAdapter text, FormattableStringAdapter pluralText, long n, params object[] args)
        => string.Format(CultureInfo.CurrentCulture, n == 1 ? text.Text : pluralText.Text, args);

    public static string GetPluralString(FormattableString text, FormattableString pluralText, long n)
        => (n == 1 ? text : pluralText)?.ToString(CultureInfo.CurrentCulture) ?? string.Empty;

    public static string GetParticularString(string context, FormattableStringAdapter text) => text.Text ?? string.Empty;

    public static string GetParticularString(string context, FormattableString text)
        => text?.ToString(CultureInfo.CurrentCulture) ?? string.Empty;

    public static string GetParticularString(string context, FormattableStringAdapter text, params object[] args)
        => string.Format(CultureInfo.CurrentCulture, text.Text ?? string.Empty, args);

    public static string GetParticularPluralString(string context, FormattableStringAdapter text, FormattableStringAdapter pluralText, long n)
        => n == 1 ? text.Text : pluralText.Text;

    public static string GetParticularPluralString(string context, FormattableString text, FormattableString pluralText, long n)
        => (n == 1 ? text : pluralText)?.ToString(CultureInfo.CurrentCulture) ?? string.Empty;
}
