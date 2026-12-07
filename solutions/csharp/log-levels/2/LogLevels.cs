static class LogLine
{
    public static string Message(string logLine)
    {
        string[] sub = logLine.Split(':');
        return $"{sub[1]}".Trim();
    }

    public static string LogLevel(string logLine)
    {
        int first = logLine.IndexOf('[') + "[".Length;
        int last = logLine.LastIndexOf(']');
        string lvl = logLine.Substring(first, last - first);
        return lvl.ToLower();
    }

    public static string Reformat(string logLine)
    {
        var msg = Message(logLine);
        var lvl = LogLevel(logLine);
        
        return $"{msg} ({lvl})";
    }
}
