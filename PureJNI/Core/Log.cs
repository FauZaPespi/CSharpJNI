namespace PureJNI.Core
{
    public static class Log
    {
        private static readonly object Lock = new();

        public static void Info(string message) => Write("INFO ", message);
        public static void Error(string message) => Write("ERROR", message);

        private static void Write(string level, string message)
        {
            lock (Lock)
            {
                string line = $"[{DateTime.Now:HH:mm:ss}] {level} {message}";
                try { Console.WriteLine(line); }
                catch { /* no console: ignore */ }
                // Also in %TEMP%\PureJNI.log: readable even when the console is hidden or the game froze.
                try { File.AppendAllText(Path.Combine(Path.GetTempPath(), "PureJNI.log"), line + Environment.NewLine); }
                catch { /* ignore */ }
            }
        }
    }
}
