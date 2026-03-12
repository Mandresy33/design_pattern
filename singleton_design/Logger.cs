class Logger {
    private static Logger logger;
    private string logFile;
    private Logger() {
        Console.WriteLine("Je suis le log unique");
    }

    public static Logger logConst() {
        if(logger == null) {
            logger = new Logger();
        }
        return logger;
    }

    public void Log(string message) {
        Console.WriteLine("[LOG]:" + message);
    }
}