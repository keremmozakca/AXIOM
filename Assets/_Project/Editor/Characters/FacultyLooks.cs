// The Academy's people of R5 (REDESIGN_PLAN §7): invented characters, each a nod to a great scientist.
//   Lenz  (Einstein) : wild white hair, bushy moustache, brown tweed over a grey waistcoat          (prologue)
//   Vale  (Curie)    : hair in buns, high white collar, short dark green jacket, long charcoal skirt (her office)
//   Hale  (Tesla)    : black three-piece suit, bow tie, parted black hair, thin moustache           (meeting room)
//   Marsh (Maxwell)  : dark brown suit, full brown beard                                             (meeting room)
//   Girls            : academy jacket, pleated skirt, knee socks; long or bound hair. Clara has red hair.
// Pieces: Tools/blender/build_wardrobe.py (MEN_ and WOMEN_Costume.fbx); the shirt collar is the older student set's. Everybody wears the SKIN_ piece instead of the whole body (CostumeKit.HideBody).
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using static Axiom.EditorTools.CostumeKit;

namespace Axiom.EditorTools
{
    public static class FacultyLooks
    {
        private const string Folder = "Assets/_Project/Art/Models/Characters/Costume/";
        public const string MenPath = Folder + "MEN_Costume.fbx";
        public const string WomenPath = Folder + "WOMEN_Costume.fbx";

        private static Material Shirt => Lit("M_STUDENT_Shirt", new Color(0.9f, 0.9f, 0.88f), 0f, 0.2f);
        private static Material Shoes => Lit("M_CIV_Shoes", new Color(0.03f, 0.03f, 0.03f), 0f, 0.5f);
        private static Material Brass => Lit("M_CIV_BrassButtons", new Color(0.75f, 0.6f, 0.3f), 0.9f, 0.6f);

        internal static Material Skin(CharacterModelKit.CharacterLook look) => AssetDatabase.LoadAssetAtPath<Material>(look.MaterialPath);

        // ---------- men ----------

        public static void DressLenz(Animator model) => Suit(model,
            Cloth("M_LENZ_Tweed", new Color(0.33f, 0.24f, 0.15f)), Cloth("M_LENZ_Waistcoat", new Color(0.36f, 0.35f, 0.33f)),
            Cloth("M_LENZ_Trousers", new Color(0.30f, 0.29f, 0.27f)), Lit("M_LENZ_Bow", new Color(0.32f, 0.07f, 0.06f), 0f, 0.3f),
            Lit("M_LENZ_Hair", new Color(0.86f, 0.85f, 0.82f), 0f, 0.25f), "LENZ_Hair", "MOUSTACHE_Bushy");

        public static void DressHale(Animator model) => Suit(model,
            Cloth("M_HALE_Suit", new Color(0.045f, 0.045f, 0.055f), 0.15f), Cloth("M_HALE_Waistcoat", new Color(0.16f, 0.16f, 0.19f), 0.15f),
            Cloth("M_HALE_Suit", new Color(0.045f, 0.045f, 0.055f), 0.15f), Lit("M_HALE_Bow", new Color(0.85f, 0.85f, 0.83f), 0f, 0.4f),
            Lit("M_HALE_Hair", new Color(0.03f, 0.025f, 0.025f), 0f, 0.5f), "HAIR_Parted", "MOUSTACHE_Thin");

        public static void DressMarsh(Animator model) => Suit(model,
            Cloth("M_MARSH_Suit", new Color(0.19f, 0.13f, 0.09f)), Cloth("M_MARSH_Waistcoat", new Color(0.26f, 0.23f, 0.15f)),
            Cloth("M_MARSH_Trousers", new Color(0.16f, 0.13f, 0.11f)), Lit("M_MARSH_Bow", new Color(0.12f, 0.18f, 0.14f), 0f, 0.3f),
            Lit("M_MARSH_Hair", new Color(0.24f, 0.13f, 0.07f), 0f, 0.3f), "HAIR_Parted", "HAIR_Beard");

        private static void Suit(Animator model, Material jacket, Material waistcoat, Material trousers, Material bow, Material hair, params string[] head)
        {
            var pieces = new Dictionary<string, Material>
            {
                { "SKIN_Men", Skin(CharacterModelKit.Professor) }, { "SUIT_Jacket", jacket }, { "SUIT_Vest", waistcoat },
                { "SUIT_Shirt", Shirt }, { "SUIT_Bow", bow }, { "SUIT_Buttons", Brass }, { "TROUSERS", trousers }, { "SHOES_Men", Shoes },
            };
            foreach (string piece in head) pieces[piece] = hair;
            Dress(model, MenPath, pieces, true);
            Dress(model, CostumeLooks.StudentCostumePath, new Dictionary<string, Material> { { "STUDENT_Collar", Shirt } }, true, append: true);
            HideBody(model);
        }

        // ---------- women ----------

        public static void DressVale(Animator model)
        {
            Material blouse = Cloth("M_VALE_Blouse", new Color(0.86f, 0.84f, 0.78f), 0.2f);
            Dress(model, WomenPath, new Dictionary<string, Material>
            {
                { "SKIN_Women", Skin(CharacterModelKit.Vale) }, { "BLOUSE", blouse }, { "BLOUSE_Collar", blouse },
                { "SHORTJACKET", Cloth("M_VALE_Jacket", new Color(0.09f, 0.14f, 0.12f)) },
                { "SKIRT_Long", Cloth("M_VALE_Skirt", new Color(0.11f, 0.11f, 0.13f)) },
                { "SOCKS", Lit("M_VALE_Stockings", new Color(0.07f, 0.06f, 0.06f), 0f, 0.2f) }, { "SHOES", Shoes },
                { "HAIR_Buns", Lit("M_VALE_Hair", new Color(0.36f, 0.3f, 0.25f), 0f, 0.3f) },
            }, true);
            HideBody(model);
        }

        public static void DressGirlNavy(Animator model) => Girl(model, false, "HAIR_Long", Lit("M_GIRL_HairBrown", new Color(0.2f, 0.12f, 0.07f), 0f, 0.35f));
        public static void DressGirlBurgundy(Animator model) => Girl(model, true, "HAIR_Buns", Lit("M_GIRL_HairBlack", new Color(0.05f, 0.04f, 0.04f), 0f, 0.4f));
        public static void DressClara(Animator model) => Girl(model, false, "HAIR_Long", Lit("M_CLARA_Hair", new Color(0.46f, 0.15f, 0.05f), 0f, 0.35f));

        private static void Girl(Animator model, bool burgundy, string hairPiece, Material hair)
        {
            Dress(model, WomenPath, new Dictionary<string, Material>
            {
                { "SKIN_Women", Skin(CharacterModelKit.Girl) },
                { "ACADEMY_Jacket", burgundy ? Cloth("M_GIRL_JacketB", new Color(0.36f, 0.08f, 0.10f), 0.1f) : Cloth("M_GIRL_JacketA", new Color(0.10f, 0.14f, 0.30f), 0.1f) },
                { "ACADEMY_Shirt", Shirt }, { "ACADEMY_Buttons", Brass },
                { "ACADEMY_Ribbon", Lit("M_GIRL_Ribbon", burgundy ? new Color(0.08f, 0.1f, 0.24f) : new Color(0.5f, 0.07f, 0.07f), 0f, 0.35f) },
                { "SKIRT_Pleated", Cloth("M_GIRL_Skirt", new Color(0.14f, 0.14f, 0.17f)) },
                { "SOCKS", Lit("M_GIRL_Socks", new Color(0.78f, 0.77f, 0.74f), 0f, 0.1f) }, { "SHOES", Shoes }, { hairPiece, hair },
            }, true);
            HideBody(model);
        }
    }
}
