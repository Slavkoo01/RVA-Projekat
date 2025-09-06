using log4net;


namespace Common.Logging
{
    public static class Logger
    {
        private static readonly ILog _log = LogManager.GetLogger(typeof(Logger));

        public static void Debug(string msg) => _log.Debug(msg);
        public static void Info(string msg) => _log.Info(msg);
        public static void Warn(string msg) => _log.Warn(msg);
        public static void Error(string msg) => _log.Error(msg);
        public static void Fatal(string msg) => _log.Fatal(msg);
    }
}
