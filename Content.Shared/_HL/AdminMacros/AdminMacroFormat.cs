// Ported from HardLight (AGPL-3.0).
using System.Text;

namespace Content.Shared._HL.AdminMacros;

/// <summary>
/// Macro files hold one macro per line, fields separated by tabs.
/// </summary>
public static class AdminMacroFormat
{
    public static string Escape(string value)
    {
        return value
            .Replace("\\", "\\\\")
            .Replace("\r", "\\r")
            .Replace("\n", "\\n")
            .Replace("\t", "\\t");
    }

    public static string Unescape(string value)
    {
        var result = new StringBuilder(value.Length);
        var escaping = false;

        foreach (var ch in value)
        {
            if (!escaping)
            {
                if (ch == '\\')
                    escaping = true;
                else
                    result.Append(ch);

                continue;
            }

            result.Append(ch switch
            {
                'r' => '\r',
                'n' => '\n',
                't' => '\t',
                _ => ch,
            });
            escaping = false;
        }

        if (escaping)
            result.Append('\\');

        return result.ToString();
    }
}
