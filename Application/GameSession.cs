using OtusSolid.Domain;
using OtusSolid.Domain.Contracts;

namespace OtusSolid.Application;

public sealed class GameSession : IGameSession
{
    private readonly IGameEngine _gameEngine;
    private readonly INumberGenerator _numberGenerator;
    private readonly IInputReader _inputReader;
    private readonly IOutputWriter _outputWriter;
    private readonly GameSettings _settings;

    public GameSession(
        IGameEngine gameEngine,
        INumberGenerator numberGenerator,
        IInputReader inputReader,
        IOutputWriter outputWriter,
        GameSettings settings)
    {
        _gameEngine = gameEngine;
        _numberGenerator = numberGenerator;
        _inputReader = inputReader;
        _outputWriter = outputWriter;
        _settings = settings;
    }

    public void Run()
    {
        ValidateSettings(_settings);

        var secretNumber = _numberGenerator.Next(_settings.MinNumber, _settings.MaxNumber);

        _outputWriter.WriteLine($"Я загадал число от {_settings.MinNumber} до {_settings.MaxNumber}.");
        _outputWriter.WriteLine($"У тебя {_settings.MaxAttempts} попыток.");

        var attemptsUsed = 0;

        while (attemptsUsed < _settings.MaxAttempts)
        {
            var attemptNumber = attemptsUsed + 1;
            _outputWriter.WriteLine($"Попытка {attemptNumber}/{_settings.MaxAttempts}. Введи число:");

            var rawValue = _inputReader.ReadLine();
            if (!int.TryParse(rawValue, out var guess))
            {
                _outputWriter.WriteLine("Некорректный ввод. Нужен целочисленный формат.");
                continue;
            }

            if (guess < _settings.MinNumber || guess > _settings.MaxNumber)
            {
                _outputWriter.WriteLine($"Число должно быть в диапазоне [{_settings.MinNumber}, {_settings.MaxNumber}].");
                continue;
            }

            attemptsUsed++;
            var result = _gameEngine.EvaluateGuess(secretNumber, guess);

            if (result == GuessResult.Correct)
            {
                _outputWriter.WriteLine($"Верно! Ты угадал за {attemptsUsed} попыток.");
                return;
            }

            _outputWriter.WriteLine(result == GuessResult.TooLow
                ? "Загаданное число больше."
                : "Загаданное число меньше.");
        }

        _outputWriter.WriteLine($"Попытки закончились. Было загадано число: {secretNumber}.");
    }

    private static void ValidateSettings(GameSettings settings)
    {
        if (settings.MinNumber > settings.MaxNumber)
        {
            throw new InvalidOperationException("MinNumber не может быть больше MaxNumber.");
        }

        if (settings.MaxAttempts <= 0)
        {
            throw new InvalidOperationException("MaxAttempts должен быть больше 0.");
        }
    }
}
