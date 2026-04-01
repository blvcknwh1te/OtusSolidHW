using OtusSolid.Application;
using OtusSolid.Domain.Contracts;
using OtusSolid.Infrastructure.Config;
using OtusSolid.Infrastructure.Console;
using OtusSolid.Infrastructure.Random;
using OtusSolid.Domain;
using System.Text;

try
{
    ConfigureOutputEncoding();

    var settingsPath = Path.Combine(AppContext.BaseDirectory, "appsettings.json");
    IGameSettingsProvider settingsProvider = new JsonGameSettingsProvider(settingsPath);
    GameSettings settings = settingsProvider.Load();

    IGameEngine gameEngine = new GameEngine();
    INumberGenerator numberGenerator = new RandomNumberGenerator();
    IInputReader inputReader = new ConsoleInputReader();
    IOutputWriter outputWriter = new ConsoleOutputWriter();
    IGameSession gameSession = new GameSession(gameEngine, numberGenerator, inputReader, outputWriter, settings);

    gameSession.Run();
}
catch (Exception ex)
{
    Console.Error.WriteLine($"Ошибка запуска игры: {ex.Message}");
}

static void ConfigureOutputEncoding()
{
    try
    {
        Console.OutputEncoding = new UTF8Encoding(false);
    }
    catch
    {
        // В отдельных хостах консоли смена кодировки недоступна.
    }
}



