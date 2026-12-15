using System.Reflection;
using UnityEditor;

public static class ConsoleUtility
{
    public static void Clear()
    {
        var assembly = typeof(Editor).Assembly;

        var logEntries = assembly.GetType("UnityEditor.LogEntries");

        var clearMethod = logEntries?.GetMethod(
            "Clear",
            BindingFlags.Static |
            BindingFlags.Public |
            BindingFlags.NonPublic
        );

        clearMethod?.Invoke(null, null);
    }
}
