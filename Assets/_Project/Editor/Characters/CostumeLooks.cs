// Which costume pieces and colours each character wears (CostumeKit does the re-binding):
//   AXIOM     : navy academy uniform with silver buttons, black high-collared cloak, porcelain mask, gold ∴, boots.
//   Student   : the academy's uniform for boys: jacket (navy, or burgundy for the second variant), waistcoat, tie.
//               Lucian wears the navy one until the mask.
//   Guard     : field-grey wool tunic, steel helmet with a red crest, leather boots/gloves/belt, armband, baton, pistol.
//   Janitor   : grey-blue work shirt, brown trousers, canvas apron, flat cap.
//   Professors and girls: FacultyLooks. Greatcoats, officers and Kessler: OfficerLooks.
// The clothes come from Tools/blender/build_wardrobe.py (R5); mask, cloak, helmet, gloves, caps and hair are older:
// Source files: AXIOM_RawAssets/blender/AXIOM_Costume, AXIOM_GuardCostume, AXIOM_CivilianCostume (.blend).
// Body materials become skin where clothes are separate pieces (only face, neck and hands show).
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace Axiom.EditorTools
{
    public static class CostumeLooks
    {
        private const string Folder = "Assets/_Project/Art/Models/Characters/Costume/";
        public const string AxiomCostumePath = Folder + "AXIOM_Costume.fbx";
        public const string GuardCostumePath = Folder + "GUARD_Costume.fbx";
        public const string StudentCostumePath = Folder + "STUDENT_Costume.fbx";
        public const string JanitorCostumePath = Folder + "JANITOR_Costume.fbx";

        // GDD: navy academy uniform with silver buttons, black high-collared cloak, white porcelain mask, gold ∴.
        public static readonly Color UniformNavy = new Color32(0x1F, 0x2D, 0x52, 0xFF);
        public static readonly Color StudentSkin = new Color32(0xC9, 0xA2, 0x86, 0xFF);
        public static readonly Color JanitorSkin = new Color32(0xA8, 0x80, 0x66, 0xFF);

        // Also called by CharacterSetupTool whenever the player's body is rebuilt.
        public static int DressAxiom(Animator model)
        {
            var body = AssetDatabase.LoadAssetAtPath<Material>(CharacterModelKit.Player.MaterialPath);
            if (body != null)
            {
                body.SetColor("_BaseColor", UniformNavy);
                EditorUtility.SetDirty(body);
            }
            var materials = new Dictionary<string, Material>
            {
                { "AXIOM_Mask", CostumeKit.Lit("M_AXIOM_Porcelain", new Color(0.93f, 0.92f, 0.88f), 0f, 0.75f) },
                { "AXIOM_MaskMark", CostumeKit.Glow(CostumeKit.Lit("M_AXIOM_Gold", new Color(1f, 0.72f, 0.36f), 1f, 0.7f), new Color(1f, 0.72f, 0.36f) * 1.5f) },
                { "AXIOM_Collar", CostumeKit.Lit("M_AXIOM_Cloak", new Color(0.03f, 0.03f, 0.04f), 0f, 0.15f) },
                { "AXIOM_Cape", CostumeKit.Lit("M_AXIOM_Cloak", new Color(0.03f, 0.03f, 0.04f), 0f, 0.15f) },
                { "AXIOM_Buttons", CostumeKit.Lit("M_AXIOM_Silver", new Color(0.8f, 0.82f, 0.86f), 1f, 0.8f) },
            };
            return CostumeKit.Dress(model, AxiomCostumePath, materials) + CostumeKit.Dress(model, FacultyLooks.MenPath, new Dictionary<string, Material>
            {
                { "BREECHES", CostumeKit.Cloth("M_AXIOM_Trousers", new Color(0.07f, 0.09f, 0.16f)) },
                { "BOOTS", CostumeKit.Lit("M_AXIOM_Boots", new Color(0.03f, 0.03f, 0.035f), 0f, 0.45f) },
            }, true, append: true);
        }

        // Lucian before the mask: the student cut (navy jacket, dark hair) on the player's body, in its own group.
        public const string LucianGroup = "Costume_Student";
        public const string PlayerSkinPath = "Assets/_Project/Art/Materials/M_Char_Player_Skin.mat";

        public static int DressLucian(Animator model) => AcademyUniform(model, false, "M_STUDENT_HairA", LucianGroup);

        // The academy's uniform for boys: open jacket (navy or burgundy), grey waistcoat, shirt and tie.
        private static int AcademyUniform(Animator model, bool burgundy, string hairMaterial, string group)
        {
            Material shirt = CostumeKit.Lit("M_STUDENT_Shirt", new Color(0.9f, 0.9f, 0.88f), 0f, 0.2f);
            var pieces = new Dictionary<string, Material>
            {
                { "SUIT_Jacket", burgundy ? CostumeKit.Cloth("M_GIRL_JacketB", new Color(0.36f, 0.08f, 0.10f), 0.1f)
                                          : CostumeKit.Cloth("M_GIRL_JacketA", new Color(0.10f, 0.14f, 0.30f), 0.1f) },
                { "SUIT_Vest", CostumeKit.Cloth("M_STUDENT_Waistcoat", new Color(0.2f, 0.2f, 0.23f)) },
                { "SUIT_Shirt", shirt }, { "SUIT_Buttons", CostumeKit.Lit("M_CIV_BrassButtons", new Color(0.75f, 0.6f, 0.3f), 0.9f, 0.6f) },
                { "NECKTIE", CostumeKit.Lit(burgundy ? "M_STUDENT_TieB" : "M_STUDENT_TieA", burgundy ? new Color(0.08f, 0.1f, 0.24f) : new Color(0.42f, 0.07f, 0.07f), 0f, 0.3f) },
                { "TROUSERS", CostumeKit.Cloth("M_STUDENT_TrousersCloth", new Color(0.13f, 0.13f, 0.14f)) },
                { "SHOES_Men", CostumeKit.Lit("M_CIV_Shoes", new Color(0.03f, 0.03f, 0.03f), 0f, 0.5f) },
            };
            pieces["SKIN_Men"] = group == LucianGroup ? EditorAssetUtils.LoadOrCreateLitMaterial(PlayerSkinPath, StudentSkin)
                : AssetDatabase.LoadAssetAtPath<Material>(CharacterModelKit.Student.MaterialPath);
            var hair = AssetDatabase.LoadAssetAtPath<Material>($"Assets/_Project/Art/Materials/{hairMaterial}.mat");
            return CostumeKit.Dress(model, FacultyLooks.MenPath, pieces, true, group) +
                   CostumeKit.Dress(model, StudentCostumePath, new Dictionary<string, Material> { { "STUDENT_Hair", hair }, { "STUDENT_Collar", shirt } },
                       true, group, true);
        }

        // PlayerCostumeSwitch on the player: the two costume groups and the body's renderers (its navy uniform). The scene
        // shows Lucian as he starts the game: student clothes on, AXIOM's costume and the navy body off.
        // The objective references are wired by the objectives step (14), which creates the mask objective.
        public static void WireCostumeSwitch(GameObject player, Animator model)
        {
            var uniform = AssetDatabase.LoadAssetAtPath<Material>(CharacterModelKit.Player.MaterialPath);
            var body = new List<Renderer>();
            var brows = AssetDatabase.LoadAssetAtPath<Material>("Assets/_Project/Art/Materials/M_STUDENT_HairA.mat");
            foreach (SkinnedMeshRenderer r in model.GetComponentsInChildren<SkinnedMeshRenderer>(true))
            {
                if (r.name.IndexOf("brow", System.StringComparison.OrdinalIgnoreCase) >= 0) r.sharedMaterial = brows;
                if (r.transform.parent != model.transform || !r.name.StartsWith("Super", System.StringComparison.OrdinalIgnoreCase)) continue;
                r.sharedMaterial = uniform;
                r.enabled = false;
                body.Add(r);
            }
            model.transform.Find("Costume")?.gameObject.SetActive(false);
            var view = EditorAssetUtils.GetOrAdd<Axiom.Player.PlayerCostumeSwitch>(player);
            EditorAssetUtils.Wire(view, ("studentCostume", model.transform.Find(LucianGroup)?.gameObject),
                ("axiomCostume", model.transform.Find("Costume")?.gameObject));
            EditorAssetUtils.WireArray(view, "bodyRenderers", body.ToArray());
        }

        public static readonly Color GuardSkin = new Color32(0xB8, 0x92, 0x7A, 0xFF);

        // The plain guard (indoor posts): tunic, breeches, boots, belt with holster and baton, helmet.
        public static int DressGuard(Animator model)
        {
            SetBody(CharacterModelKit.Guard, GuardSkin);
            Material leather = CostumeKit.Lit("M_GUARD_Leather", new Color(0.05f, 0.04f, 0.035f), 0f, 0.45f);
            Material red = CostumeKit.Lit("M_GUARD_Red", new Color(0.62f, 0.07f, 0.05f), 0f, 0.25f);
            Material steel = CostumeKit.Lit("M_GUARD_Steel", new Color(0.22f, 0.24f, 0.26f), 0.75f, 0.55f);
            int count = CostumeKit.Dress(model, FacultyLooks.MenPath, new Dictionary<string, Material>
            {
                { "SKIN_Men", AssetDatabase.LoadAssetAtPath<Material>(CharacterModelKit.Guard.MaterialPath) },
                { "TUNIC", CostumeKit.Cloth("M_GUARD_Wool", new Color(0.24f, 0.26f, 0.25f), 0.05f) }, // Concordat field grey
                { "TUNIC_Buttons", CostumeKit.Lit("M_CIV_BrassButtons", new Color(0.75f, 0.6f, 0.3f), 0.9f, 0.6f) },
                { "BREECHES", CostumeKit.Cloth("M_GUARD_Breeches", new Color(0.17f, 0.18f, 0.18f)) }, { "BOOTS", leather },
                { "COAT_Belt", leather }, { "COAT_Armband", red },
            }, true);
            count += CostumeKit.Dress(model, GuardCostumePath, new Dictionary<string, Material>
            {
                { "GUARD_Gloves", leather }, { "GUARD_Holster", leather }, { "GUARD_Baton", leather }, { "GUARD_Pistol", steel },
                { "GUARD_Helmet", steel }, { "GUARD_Crest", red },
            }, true, append: true);
            CostumeKit.HideBody(model);
            return count;
        }

        // variant 0: navy jacket, dark hair. variant 1: burgundy jacket, fair hair.
        public static int DressStudent(Animator model, int variant)
        {
            SetBody(CharacterModelKit.Student, StudentSkin);
            CostumeKit.Lit("M_STUDENT_HairA", new Color(0.12f, 0.08f, 0.05f), 0f, 0.3f);
            CostumeKit.Lit("M_STUDENT_HairB", new Color(0.45f, 0.33f, 0.18f), 0f, 0.3f);
            int count = AcademyUniform(model, variant == 1, variant == 1 ? "M_STUDENT_HairB" : "M_STUDENT_HairA", "Costume");
            CostumeKit.HideBody(model);
            return count;
        }

        public static int DressJanitor(Animator model)
        {
            SetBody(CharacterModelKit.Janitor, JanitorSkin);
            Material cap = CostumeKit.Lit("M_JANITOR_Cap", new Color(0.18f, 0.16f, 0.14f), 0f, 0.1f);
            int count = CostumeKit.Dress(model, FacultyLooks.MenPath, new Dictionary<string, Material>
            {
                { "SKIN_Men", AssetDatabase.LoadAssetAtPath<Material>(CharacterModelKit.Janitor.MaterialPath) },
                { "TUNIC", CostumeKit.Cloth("M_JANITOR_Shirt", new Color(0.30f, 0.33f, 0.36f), 0.1f) },
                { "TROUSERS", CostumeKit.Cloth("M_JANITOR_Trousers", new Color(0.25f, 0.18f, 0.12f), 0.1f) },
                { "APRON", CostumeKit.Cloth("M_JANITOR_Apron", new Color(0.55f, 0.48f, 0.36f), 0.1f) },
                { "SHOES_Men", CostumeKit.Lit("M_CIV_Shoes", new Color(0.03f, 0.03f, 0.03f), 0f, 0.5f) },
            }, true);
            count += CostumeKit.Dress(model, JanitorCostumePath, new Dictionary<string, Material> { { "JANITOR_Cap", cap }, { "JANITOR_CapBrim", cap } }, true, append: true);
            CostumeKit.HideBody(model);
            return count;
        }

        internal static void SetBody(CharacterModelKit.CharacterLook look, Color skin)
        {
            var body = AssetDatabase.LoadAssetAtPath<Material>(look.MaterialPath);
            if (body == null) return;
            body.SetColor("_BaseColor", skin);
            EditorUtility.SetDirty(body);
        }
    }
}
