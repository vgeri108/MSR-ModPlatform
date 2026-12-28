using MinesweeperCore;
using System.Globalization;

namespace MinesweeperModAPI.Interfaces;

public interface IModContext
{
    Game Game { get; }

    IModManager ModManager { get; }
    CultureInfo Language { get; }

    void Draw();

    void HandleGameOver();

    void LoadGame(string path);

    IDisposable AddMenuItem(string menuId, string title, Action onClick);
}