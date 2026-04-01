using OtusSolid.Domain.Contracts;

namespace OtusSolid.Infrastructure.Random;

public sealed class RandomNumberGenerator : INumberGenerator
{
    public int Next(int minInclusive, int maxInclusive)
    {
        return System.Random.Shared.Next(minInclusive, maxInclusive + 1);
    }
}
