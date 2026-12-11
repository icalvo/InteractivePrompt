namespace Icm.Commands;

public static class Utils {
    public static string EscapeChar(char c) => c switch
    {
        '\0' => @"\0",
        '\a' => @"\a",
        '\b' => @"\b",
        '\f' => @"\f",
        '\n' => @"\n",
        '\r' => @"\r",
        '\t' => @"\t",
        '\v' => @"\v",
        '\\' => @"\\",
        '\'' => @"\'",
        '"'  => "\\\"",
        _ when char.IsControl(c) => $@"\u{(int)c:X4}",
        _    => c.ToString(),
    };

    public static string EscapeString(string s) => string.Concat(s.Select(EscapeChar));
}
