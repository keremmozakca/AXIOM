// The script of the opening film (I11): what every shot shows, how long it lasts, how the camera moves and what is said. To
// change the film, change the numbers here and run setup step 23 again. All times are seconds from the start of the film.
//   Lucian tells it as a proof: the facts first (city, flag, weapon, people), then "Therefore:" and the sign of AXIOM.
//   Last shot: the camera glides over his shoulder and stops exactly where the lecture's first camera stands, so the lecture
//   (PrologueTimelineBuilder) goes on from there without a cut.
using Axiom.Story;
using UnityEngine;

namespace Axiom.EditorTools
{
    public static class OpeningScript
    {
        public const float Duration = 65.5f;
        public const float TitleAt = 55.2f, TitleEnd = 59.5f; // from the last stroke of the march to the lecture
        public static readonly Vector3 LectureEye = new Vector3(0f, 0.6f, 13f), LectureLook = new Vector3(0f, -1.3f, 2f);
        public const float LectureFieldOfView = 50f;

        public readonly struct Shot
        {
            public readonly string Set;
            public readonly float Start;
            public readonly CameraShot Camera;

            public Shot(string set, float start, CameraShot camera)
            {
                Set = set;
                Start = start;
                Camera = camera;
            }
        }

        // The shot lasts until the next one starts. Set = the people and lamps of OpeningSetBuilder ("" = the place as it is).
        public static readonly Shot[] Shots =
        {
            new Shot("", 0f, Move(At(26f, 31f, 26f), At(44f, 25f, 35f), At(118f, 3f, 70f), At(118f, 4f, 72f), 44f, 40f, 0f)),
            new Shot("", 5f, Move(At(91f, -4f, 65f), At(93f, -1.5f, 66f), At(106f, -1.5f, 70f), At(106f, 1.6f, 70f), 42f, 40f, 0f)),
            new Shot("", 8.5f, Move(At(-0.5f, 0.7f, 44.2f), At(1.6f, 1.1f, 45.6f), At(8.6f, 5.6f, 53f), At(9f, 6.8f, 53f), 44f, 40f, 0f)),
            new Shot("Kessler", 13f, Move(At(3.7f, 0.55f, 119.8f), At(3.3f, 1.5f, 120.1f), At(2.9f, 1.1f, 122f), At(2.6f, 1.6f, 122f), 48f, 36f, 1f, 2.2f, 1.9f)),
            new Shot("Hale", 20f, Move(At(24.6f, 1.5f, -3.6f), At(24.2f, 1.52f, -4.1f), At(22.85f, 1.42f, -6.9f), At(22.8f, 1.45f, -6.9f), 30f, 28f, 1f, 4f, 3.3f)),
            new Shot("Marsh", 23.5f, Move(At(23.4f, 1.5f, -4.9f), At(23.8f, 1.5f, -4.5f), At(25.15f, 1.42f, -1.7f), At(25.2f, 1.45f, -1.7f), 30f, 28f, 1f, 3.8f, 3.3f)),
            new Shot("Lenz", 27f, Move(At(21.75f, 0.98f, 15.68f), At(21.7f, 1.24f, 15.5f), At(23.5f, 0.96f, 16.02f), At(23.6f, 1.2f, 16.15f), 32f, 31f, 1f, 0.6f, 2.1f)),
            new Shot("Clara", 33.5f, Move(At(24f, 1.45f, 24.1f), At(23.5f, 1.45f, 24.15f), At(20.8f, 1.32f, 23.9f), At(20.8f, 1.36f, 23.95f), 36f, 33f, 1f, 2.6f, 2.2f)),
            new Shot("Lucian", 39.5f, Move(At(9f, 1.35f, -3.5f), At(8.55f, 1.42f, -3.6f), At(5.8f, 1.35f, -3.4f), At(5.9f, 1.42f, -3.45f), 36f, 33f, 1f, 2.2f, 1.8f)),
            new Shot("Mask", 46.5f, Move(At(6.35f, 1.45f, -2.95f), At(5.72f, 1.37f, -2.8f), At(5.06f, 1.36f, -2.78f), At(5.06f, 1.375f, -2.75f), 34f, 29f, 1f, 1.3f, 0.65f)),
            new Shot("Silhouette", 51f, Move(At(36.95f, 12.35f, 36.75f), At(37.3f, 12.5f, 37.25f), At(39.2f, 13.5f, 39.9f), At(39.3f, 13.75f, 40f), 42f, 38f, 0f)),
            new Shot("Reveal", 55f, Move(At(39.45f, 13.05f, 45.1f), At(39.2f, 13.2f, 44.75f), At(37.72f, 13.56f, 43.4f), At(37.82f, 13.58f, 43.4f), 33f, 30f, 1f, 2.2f, 1.9f)),
            new Shot("", 59.5f, Move(At(-7.6f, 2.2f, 17.6f), LectureEye, At(-3.6f, -0.6f, 5f), LectureLook, LectureFieldOfView, LectureFieldOfView, 0f, soft: true)),
        };

        // Lucian's thoughts at the bottom of the picture. Every line has time for the longer of its two recordings.
        public static readonly (float start, float end, string key)[] Lines =
        {
            (1.2f, 8.1f, "opening.city"), (8.7f, 13.3f, "opening.flag"), (13.6f, 20.1f, "opening.helios"), (20.3f, 26.8f, "opening.professors"),
            (27.6f, 33.2f, "opening.lenz"), (34f, 39.2f, "opening.clara"), (39.9f, 46.3f, "opening.lucian"), (46.6f, 51.2f, "opening.mask"),
            (52f, 54.9f, "opening.therefore"), (60.6f, 65f, "opening.lecture"),
        };

        // Name and role, at the left.
        public static readonly (float start, float end, string name, string role)[] Cards =
        {
            (14.4f, 19.6f, "card.kessler", "card.kessler_role"), (20.6f, 26.6f, "card.professors", "card.professors_role"),
            (28.8f, 33f, "card.lenz", "card.lenz_role"), (34.6f, 39.1f, "card.clara", "card.clara_role"),
            (40.3f, 46.2f, "card.lucian", "card.lucian_role"),
        };

        // The black between two parts: start, end, how long it closes and opens.
        public static readonly (float start, float end, float close, float open)[] Black =
        {
            (0f, 2f, 0f, 1.7f), (50.5f, 51.9f, 0.45f, 0.8f), (58.8f, 60.6f, 0.65f, 1f),
        };

        // The march comes for the Concordat and once more, with its last strokes, for AXIOM; between them Lenz's violin.
        // from = where in the piece it starts, so that its beats fall on the cuts.
        public static readonly (string source, float start, float end, float from, float fadeIn, float fadeOut)[] Music =
        {
            ("March", 0f, 27.6f, 14.9f, 1.5f, 1.8f), ("Violin", 26.2f, 49.5f, 13f, 1.5f, 2f), ("March", 48f, 58.8f, 56.9f, 1.2f, 0.5f),
        };

        internal static Vector3 At(float x, float y, float z) => new Vector3(x, y, z);

        internal static CameraShot Move(Vector3 from, Vector3 to, Vector3 lookFrom, Vector3 lookTo, float viewFrom, float viewTo,
            float blur, float focusFrom = 10f, float focusTo = 10f, bool soft = false) => new CameraShot
        {
            from = from, to = to, lookFrom = lookFrom, lookTo = lookTo, soft = soft, blur = blur,
            fieldOfView = new Vector2(viewFrom, viewTo), focus = new Vector2(focusFrom, focusTo), sway = soft ? 0f : 0.35f,
        };
    }
}
