// How tense the whole Academy is (GDD "AlertLevelManager"). The music layers and, later, the HUD alarm
// indicator listen to it. Kept apart from GameState: the game can be Playing at any alert level.
namespace Axiom.Core
{
    public enum AlertLevel
    {
        Calm,   // every guard patrols (or lies unconscious)
        Tense,  // a guard is suspicious, investigating or searching
        Alarm,  // a guard is chasing or shooting at the player
    }
}
