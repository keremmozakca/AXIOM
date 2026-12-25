// The states of the game loop inside a level. The main menu is its own scene (MainMenu.unity).
namespace Axiom.Core
{
    public enum GameState
    {
        Playing,
        Paused,
        GameOver,
        Victory, // the newspaper, after the closing film
        Closing, // the last objective is done (AXIOM escaped from the Clock Tower roof): the closing film plays
    }
}
