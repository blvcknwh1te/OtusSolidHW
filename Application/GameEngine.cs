using OtusSolid.Domain;
using OtusSolid.Domain.Contracts;

namespace OtusSolid.Application;

public sealed class GameEngine : IGameEngine
{
    public GuessResult EvaluateGuess(int secretNumber, int guess)
    {
        if (guess < secretNumber)
        {
            return GuessResult.TooLow;
        }

        if (guess > secretNumber)
        {
            return GuessResult.TooHigh;
        }

        return GuessResult.Correct;
    }
}
