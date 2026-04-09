namespace AgenciaTurismo.Services;

public class LogService
{
    private static readonly List<string> _memoryLogs = new();
    private readonly string _logFilePath;
    private readonly Action<string> _logger;

    public LogService(IWebHostEnvironment env)
    {
        _logFilePath = Path.Combine(env.WebRootPath, "files", "system.log");

        _logger = LogToConsole;
        _logger += LogToFile;
        _logger += LogToMemory;
    }

    public void Registrar(string mensagem)
    {
        var entrada = $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] {mensagem}";
        _logger(entrada);
    }

    public IReadOnlyList<string> ObterLogsMemoria() => _memoryLogs.AsReadOnly();

    public void LimparLogsMemoria() => _memoryLogs.Clear();

    private void LogToConsole(string mensagem) =>
        Console.WriteLine($"[LOG-CONSOLE] {mensagem}");

    private void LogToFile(string mensagem)
    {
        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(_logFilePath)!);
            File.AppendAllText(_logFilePath, mensagem + Environment.NewLine);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[LOG-FILE ERROR] {ex.Message}");
        }
    }

    private static void LogToMemory(string mensagem) =>
        _memoryLogs.Add(mensagem);
}
