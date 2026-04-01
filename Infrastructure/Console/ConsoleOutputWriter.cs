using OtusSolid.Domain.Contracts;

namespace OtusSolid.Infrastructure.Console;

public sealed class ConsoleOutputWriter : IOutputWriter
{
    public void WriteLine(string message)
    {
        System.Console.WriteLine(message);
    }
}
