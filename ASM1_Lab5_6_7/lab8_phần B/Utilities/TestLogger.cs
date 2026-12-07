namespace Lab8Capstone.Utilities
{
    public static class TestLogger
    {
        public static void Info(string message)
        {
            Write("INFO", message);
        }

        public static void Warn(string message)
        {
            Write("WARN", message);
        }

        public static void Error(string message)
        {
            Write("ERROR", message);
        }

        private static void Write(string level, string message)
        {
            string testName = TestContext.CurrentContext.Test.Name;
            string line = $"[{DateTime.Now:HH:mm:ss.fff}] [{level}] [T{Environment.CurrentManagedThreadId}] [{testName}] {message}";
            TestContext.Progress.WriteLine(line);
        }
    }
}
