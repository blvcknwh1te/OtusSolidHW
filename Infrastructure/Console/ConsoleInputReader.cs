using OtusSolid.Domain.Contracts;

namespace OtusSolid.Infrastructure.Console;

public sealed class ConsoleInputReader : IInputReader
{
    public string? ReadLine()
    {
        return System.Console.ReadLine();
    }
}
