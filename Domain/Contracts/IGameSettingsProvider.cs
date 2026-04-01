using OtusSolid.Domain;

namespace OtusSolid.Domain.Contracts;

public interface IGameSettingsProvider
{
    GameSettings Load();
}
