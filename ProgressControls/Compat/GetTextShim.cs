namespace GetText;

/// <summary>
/// 1.4.5.6 适配：原插件依赖 GetText NuGet 包里的 FormattableStringAdapter，
/// 而服务器目录里没有 GetText.dll。这里提供一个等价的轻量替代，
/// 让 398 处 <c>I18n.GetString(...)</c> 调用点保持原样。
/// </summary>
public readonly struct FormattableStringAdapter
{
    public readonly string Text;

    private FormattableStringAdapter(string text) => Text = text;

    public static implicit operator FormattableStringAdapter(string text) => new FormattableStringAdapter(text);

    public override string ToString() => Text ?? string.Empty;
}
