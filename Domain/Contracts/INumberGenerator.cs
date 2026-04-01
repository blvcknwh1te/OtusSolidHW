namespace OtusSolid.Domain.Contracts;

public interface INumberGenerator
{
    int Next(int minInclusive, int maxInclusive);
}
