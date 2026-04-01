using OtusSolid.Domain;

namespace OtusSolid.Domain.Contracts;

public interface IGameEngine
{
    GuessResult EvaluateGuess(int secretNumber, int guess);
}
