// The script of the closing film (P5): what every shot shows, how the camera moves and what AXIOM says on the radio. To change
// the film, change the numbers here and run setup step 32 again. All times are seconds from the start of the film.
//   The radio in the dormitory (somebody listens) -> the Concordat's flag over the city -> the two flags in the courtyard ->
//   soldiers under the tower -> AXIOM on the tower roof -> his own flag -> black: ∴ Q.E.D.
using Axiom.Story;
using static Axiom.EditorTools.OpeningScript;

namespace Axiom.EditorTools
{
    public static class ClosingScript
    {
        public const float Duration = 40.5f;
        public const float SignAt = 37.4f; // ∴ Q.E.D. on the black, until the newspaper

        // The first one starts when the black has closed over the game. Set = the group of ClosingSetBuilder ("" = the place as it is).
        public static readonly Shot[] Shots =
        {
            new Shot("Radio", 0.65f, Move(At(10.08f, 1.06f, -1.35f), At(10.75f, 1.36f, -2.95f), At(10.2f, 1f, -0.6f), At(9.55f, 1.17f, -1f), 32f, 42f, 0.8f, 0.75f, 2.3f)),
            new Shot("City", 9f, Move(At(52.6f, 15.6f, 45.4f), At(54.4f, 16.6f, 46.6f), At(70f, 16.4f, 57f), At(70f, 16.6f, 57.6f), 44f, 42f, 0f)),
            new Shot("", 14.3f, Move(At(3.4f, 2f, 43.2f), At(4.6f, 2.6f, 44.6f), At(8.7f, 7.1f, 52.4f), At(11.2f, 6f, 50.4f), 34f, 24f, 0f, soft: true)),
            new Shot("Soldiers", 20.1f, Move(At(23.9f, 0.9f, 90.6f), At(24.3f, 2.3f, 91f), At(22f, 1.9f, 82f), At(22.2f, 2.6f, 82f), 46f, 42f, 0f)),
            new Shot("Tower", 25.6f, Move(At(33.4f, 12.8f, 36.7f), At(33.9f, 12.9f, 37.1f), At(39.7f, 15.5f, 42.5f), At(39.7f, 15.7f, 42.6f), 60f, 58f, 0f)),
            new Shot("Tower", 32.3f, Move(At(34.6f, 19.8f, 41.4f), At(35.2f, 19.3f, 41.8f), At(40.1f, 17.9f, 43f), At(40.1f, 18f, 43f), 36f, 30f, 0f)),
        };

        // The manifesto, in the lower bar. Every line has time for the longer of its two recordings.
        public static readonly (float start, float end, string key)[] Lines =
        {
            (2.9f, 8.7f, "closing.order"), (9.2f, 14.1f, "closing.fear"), (14.5f, 19.9f, "closing.books"), (20.3f, 25.5f, "closing.law"),
            (25.9f, 32.2f, "closing.ask"), (32.9f, 36.3f, "closing.chained"),
        };

        // Over the end of the game, and behind the sign at the end.
        public static readonly (float start, float end, float close, float open)[] Black = { (0f, 2.4f, 0.6f, 1.2f), (36.2f, Duration, 1f, 0f) };

        // Lenz's violin once more, up to its last note; and the radio, from the tuning to the switch at the end.
        public static readonly (string source, float start, float end, float from, float fadeIn, float fadeOut)[] Music =
        {
            ("Violin", 1f, Duration, 52f, 2.5f, 0.3f), ("Radio", 1f, 37f, 0f, 0f, 0f),
        };
    }
}
