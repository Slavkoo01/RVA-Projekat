using log4net;

namespace Common.Logging
{
    public static class Logger
    {
        private static readonly ILog _serverLog = LogManager.GetLogger("ServerLogger");
        private static readonly ILog _clientLog = LogManager.GetLogger("ClientLogger");

        // === SERVER LOGGING ===
        public static void ServerDebug(string msg) => _serverLog.Debug(msg);
        public static void ServerInfo(string msg) => _serverLog.Info(msg);
        public static void ServerWarn(string msg) => _serverLog.Warn(msg);
        public static void ServerError(string msg) => _serverLog.Error(msg);
        public static void ServerFatal(string msg) => _serverLog.Fatal(msg);

        // === CLIENT LOGGING ===
        public static void ClientDebug(string msg) => _clientLog.Debug(msg);
        public static void ClientInfo(string msg) => _clientLog.Info(msg);
        public static void ClientWarn(string msg) => _clientLog.Warn(msg);
        public static void ClientError(string msg) => _clientLog.Error(msg);
        public static void ClientFatal(string msg) => _clientLog.Fatal(msg);
    }
}
