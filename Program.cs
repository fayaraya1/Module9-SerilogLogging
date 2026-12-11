
using Serilog;

Log.Logger = new LoggerConfiguration()
    .WriteTo.Console()
    .WriteTo.File("logs/log.txt")
    .CreateLogger();

Log.Information("Student API started successfully.");
Log.Warning("Student record not found.");
Log.Error("An error occurred in the application.");

Console.WriteLine("Check the console and log file.");

Log.CloseAndFlush();
