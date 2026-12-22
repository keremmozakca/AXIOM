// Which costume pieces and colours each character wears (CostumeKit does the re-binding):
//   AXIOM     : navy academy uniform with silver buttons, black high-collared cloak, porcelain mask, gold ∴.
//   Guard     : field-grey wool uniform, steel helmet with a red crest, leather boots/gloves/belt, red armband
//               and badge, baton and holstered pistol.
//   Student   : academy jacket (navy, or burgundy for the second variant), charcoal trousers, white collar,
//               black shoes, satchel, hair (dark brown, or fair for the second variant).
//   Janitor   : grey-blue work shirt with rolled sleeves, brown trousers, canvas apron, flat cap.
//   Lenz      : the student cut in a worn brown tweed jacket, grey trousers, white hair (prologue).
//   Kessler   : the guard set in black leather with a black helmet, red crest and armband, no baton or pistol.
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
            return CostumeKit.Dress(model, AxiomCostumePath, materials);
        }

        // Lucian before the mask: the student cut (navy jacket, dark hair) on the player's body, in its own group.
        public const string LucianGroup = "Costume_Student";
        public const string PlayerSkinPath = "Assets/_Project/Art/Materials/M_Char_Player_Skin.mat";

        public static int DressLucian(Animator model)
        {
            var materials = new Dictionary<string, Material>
            {
                { "STUDENT_Jacket", CostumeKit.Lit("M_STUDENT_JacketA", new Color(0.10f, 0.14f, 0.30f), 0f, 0.1f) },
                { "STUDENT_Hair", CostumeKit.Lit("M_STUDENT_HairA", new Color(0.12f, 0.08f, 0.05f), 0f, 0.3f) },
                { "STUDENT_Trousers", CostumeKit.Lit("M_STUDENT_Trousers", new Color(0.13f, 0.13f, 0.14f), 0f, 0.08f) },
                { "STUDENT_Collar", CostumeKit.Lit("M_STUDENT_Shirt", new Color(0.9f, 0.9f, 0.88f), 0f, 0.2f) },
                { "STUDENT_Shoes", CostumeKit.Lit("M_CIV_Shoes", new Color(0.03f, 0.03f, 0.03f), 0f, 0.5f) },
            };
            return CostumeKit.Dress(model, StudentCostumePath, materials, true, LucianGroup);
        }

        // PlayerCostumeSwitch on the player: the two costume groups, the body renderers and their two materials.
        // The objective references are wired by the objectives step (14), which creates the mask objective.
        public static void WireCostumeSwitch(GameObject player, Animator model)
        {
            var uniform = AssetDatabase.LoadAssetAtPath<Material>(CharacterModelKit.Player.MaterialPath);
            Material skin = EditorAssetUtils.LoadOrCreateLitMaterial(PlayerSkinPath, StudentSkin);
            var body = new List<Renderer>();
            foreach (Renderer r in model.GetComponentsInChildren<Renderer>(true))
                if (r.sharedMaterial == uniform || r.sharedMaterial == skin) body.Add(r);
            var view = EditorAssetUtils.GetOrAdd<Axiom.Player.PlayerCostumeSwitch>(player);
            EditorAssetUtils.Wire(view, ("studentCostume", model.transform.Find(LucianGroup)?.gameObject),
                ("axiomCostume", model.transform.Find("Costume")?.gameObject), ("skinMaterial", skin), ("uniformMaterial", uniform));
            EditorAssetUtils.WireArray(view, "bodyRenderers", body.ToArray());
        }

        // The uniform is its own piece now, so the guard's body material is only his face, neck and the gaps: skin.
        public static readonly Color GuardSkin = new Color32(0xB8, 0x92, 0x7A, 0xFF);

        public static int DressGuard(Animator model)
        {
            var body = AssetDatabase.LoadAssetAtPath<Material>(CharacterModelKit.Guard.MaterialPath);
            if (body != null)
            {
                body.SetColor("_BaseColor", GuardSkin);
                EditorUtility.SetDirty(body);
            }
            Material leather = CostumeKit.Lit("M_GUARD_Leather", new Color(0.05f, 0.04f, 0.035f), 0f, 0.45f);
            Material red = CostumeKit.Lit("M_GUARD_Red", new Color(0.62f, 0.07f, 0.05f), 0f, 0.25f);
            Material steel = CostumeKit.Lit("M_GUARD_Steel", new Color(0.22f, 0.24f, 0.26f), 0.75f, 0.55f);
            Material wool = CostumeKit.Lit("M_GUARD_Wool", new Color(0.24f, 0.26f, 0.25f), 0f, 0.05f); // Concordat field grey
            var materials = new Dictionary<string, Material>
            {
                { "GUARD_Boots", leather }, { "GUARD_Gloves", leather }, { "GUARD_Belt", leather },
                { "GUARD_Holster", leather }, { "GUARD_Baton", leather },
                { "GUARD_Armband", red }, { "GUARD_Crest", red }, { "GUARD_Emblem", red },
                { "GUARD_Helmet", steel }, { "GUARD_Pistol", steel }, { "GUARD_Tunic", wool },
            };
            return CostumeKit.Dress(model, GuardCostumePath, materials);
        }

        // variant 0: navy jacket, dark hair. variant 1: burgundy jacket, fair hair.
        public static int DressStudent(Animator model, int variant)
        {
            SetBody(CharacterModelKit.Student, StudentSkin);
            bool second = variant == 1;
            var materials = new Dictionary<string, Material>
            {
                { "STUDENT_Jacket", second ? CostumeKit.Lit("M_STUDENT_JacketB", new Color(0.36f, 0.08f, 0.10f), 0f, 0.1f)
                                           : CostumeKit.Lit("M_STUDENT_JacketA", new Color(0.10f, 0.14f, 0.30f), 0f, 0.1f) },
                { "STUDENT_Hair", second ? CostumeKit.Lit("M_STUDENT_HairB", new Color(0.45f, 0.33f, 0.18f), 0f, 0.3f)
                                         : CostumeKit.Lit("M_STUDENT_HairA", new Color(0.12f, 0.08f, 0.05f), 0f, 0.3f) },
                { "STUDENT_Trousers", CostumeKit.Lit("M_STUDENT_Trousers", new Color(0.13f, 0.13f, 0.14f), 0f, 0.08f) },
                { "STUDENT_Collar", CostumeKit.Lit("M_STUDENT_Shirt", new Color(0.9f, 0.9f, 0.88f), 0f, 0.2f) },
                { "STUDENT_Shoes", CostumeKit.Lit("M_CIV_Shoes", new Color(0.03f, 0.03f, 0.03f), 0f, 0.5f) },
                { "STUDENT_Bag", CostumeKit.Lit("M_STUDENT_Bag", new Color(0.30f, 0.18f, 0.09f), 0f, 0.35f) },
            };
            return CostumeKit.Dress(model, StudentCostumePath, materials);
        }

        public static int DressJanitor(Animator model)
        {
            SetBody(CharacterModelKit.Janitor, JanitorSkin);
            Material cap = CostumeKit.Lit("M_JANITOR_Cap", new Color(0.18f, 0.16f, 0.14f), 0f, 0.1f);
            var materials = new Dictionary<string, Material>
            {
                { "JANITOR_Shirt", CostumeKit.Lit("M_JANITOR_Shirt", new Color(0.30f, 0.33f, 0.36f), 0f, 0.1f) },
                { "JANITOR_Trousers", CostumeKit.Lit("M_JANITOR_Trousers", new Color(0.25f, 0.18f, 0.12f), 0f, 0.1f) },
                { "JANITOR_Apron", CostumeKit.Lit("M_JANITOR_Apron", new Color(0.55f, 0.48f, 0.36f), 0f, 0.1f) },
                { "JANITOR_Cap", cap }, { "JANITOR_CapBrim", cap },
                { "JANITOR_Shoes", CostumeKit.Lit("M_CIV_Shoes", new Color(0.03f, 0.03f, 0.03f), 0f, 0.5f) },
            };
            return CostumeKit.Dress(model, JanitorCostumePath, materials);
        }

        // GDD: worn tweed jacket, wild white hair (Einstein-like physicist). Student body and costume, older colours.
        public static int DressLenz(Animator model)
        {
            SetBody(CharacterModelKit.Student, StudentSkin);
            var materials = new Dictionary<string, Material>
            {
                { "STUDENT_Jacket", CostumeKit.Lit("M_LENZ_Tweed", new Color(0.33f, 0.24f, 0.15f), 0f, 0.05f) },
                { "STUDENT_Hair", CostumeKit.Lit("M_LENZ_Hair", new Color(0.86f, 0.85f, 0.82f), 0f, 0.25f) },
                { "STUDENT_Trousers", CostumeKit.Lit("M_LENZ_Trousers", new Color(0.30f, 0.29f, 0.27f), 0f, 0.08f) },
                { "STUDENT_Collar", CostumeKit.Lit("M_STUDENT_Shirt", new Color(0.9f, 0.9f, 0.88f), 0f, 0.2f) },
                { "STUDENT_Shoes", CostumeKit.Lit("M_LENZ_Shoes", new Color(0.18f, 0.10f, 0.05f), 0f, 0.4f) },
            };
            return CostumeKit.Dress(model, StudentCostumePath, materials, true);
        }

        // GDD: long black leather coat, red armband. The guard cut in black leather; an officer's black helmet.
        // The professors of the meeting room (REDESIGN_PLAN §8.3; R5 gives each his own look): the student cut in a
        // charcoal frock coat, grey hair, a white shirt collar.
        public static int DressProfessor(Animator model)
        {
            SetBody(CharacterModelKit.Student, StudentSkin);
            var materials = new Dictionary<string, Material>
            {
                { "STUDENT_Jacket", CostumeKit.Lit("M_PROF_Coat", new Color(0.13f, 0.13f, 0.15f), 0f, 0.08f) },
                { "STUDENT_Hair", CostumeKit.Lit("M_PROF_Hair", new Color(0.52f, 0.5f, 0.47f), 0f, 0.25f) },
                { "STUDENT_Trousers", CostumeKit.Lit("M_PROF_Trousers", new Color(0.2f, 0.19f, 0.18f), 0f, 0.08f) },
                { "STUDENT_Collar", CostumeKit.Lit("M_STUDENT_Shirt", new Color(0.9f, 0.9f, 0.88f), 0f, 0.2f) },
                { "STUDENT_Shoes", CostumeKit.Lit("M_LENZ_Shoes", new Color(0.18f, 0.10f, 0.05f), 0f, 0.4f) },
            };
            return CostumeKit.Dress(model, StudentCostumePath, materials, true);
        }

        public static int DressKessler(Animator model)
        {
            var body = AssetDatabase.LoadAssetAtPath<Material>(CharacterModelKit.Guard.MaterialPath);
            if (body != null)
            {
                body.SetColor("_BaseColor", GuardSkin);
                EditorUtility.SetDirty(body);
            }
            Material leather = CostumeKit.Lit("M_KESSLER_Leather", new Color(0.02f, 0.02f, 0.025f), 0f, 0.6f);
            Material red = CostumeKit.Lit("M_GUARD_Red", new Color(0.62f, 0.07f, 0.05f), 0f, 0.25f);
            var materials = new Dictionary<string, Material>
            {
                { "GUARD_Tunic", leather }, { "GUARD_Boots", leather }, { "GUARD_Gloves", leather }, { "GUARD_Belt", leather },
                { "GUARD_Helmet", CostumeKit.Lit("M_KESSLER_Helmet", new Color(0.04f, 0.04f, 0.045f), 0.6f, 0.7f) },
                { "GUARD_Armband", red }, { "GUARD_Crest", red }, { "GUARD_Emblem", red },
            };
            return CostumeKit.Dress(model, GuardCostumePath, materials, true);
        }

        private static void SetBody(CharacterModelKit.CharacterLook look, Color skin)
        {
            var body = AssetDatabase.LoadAssetAtPath<Material>(look.MaterialPath);
            if (body == null) return;
            body.SetColor("_BaseColor", skin);
            EditorUtility.SetDirty(body);
        }
    }
}
