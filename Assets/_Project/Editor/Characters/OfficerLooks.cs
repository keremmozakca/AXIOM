// The Concordat's looks of R5 (REDESIGN_PLAN §7), on top of the plain guard of CostumeLooks.DressGuard:
//   Greatcoat : knee-long field-grey wool coat with a high collar, belt and red armband, steel helmet (outdoor posts)
//   Officer   : the coat with a peaked cap (red band) and a cross strap, no helmet
//   Lantern   : the greatcoat guard with a gas lantern held up in the right hand (dark areas: he is seen from afar)
//   Kessler   : the officer's coat in black leather, black cap, monocle
// New pieces: Tools/blender/build_wardrobe.py. The weapons go on top of the coat: GuardArmory.
using System.Collections.Generic;
using Axiom.AI.Guard;
using UnityEngine;
using static Axiom.EditorTools.CostumeKit;

namespace Axiom.EditorTools
{
    public static class OfficerLooks
    {
        private static Material Red => Lit("M_GUARD_Red", new Color(0.62f, 0.07f, 0.05f), 0f, 0.25f);
        private static Material Leather => Lit("M_GUARD_Leather", new Color(0.05f, 0.04f, 0.035f), 0f, 0.45f);
        private static Material Brass => Lit("M_CIV_BrassButtons", new Color(0.75f, 0.6f, 0.3f), 0.9f, 0.6f);

        public static void DressGreatcoat(Animator model) =>
            Coat(model, Cloth("M_GUARD_Coat", new Color(0.2f, 0.22f, 0.21f), 0.05f), false, null, false);

        public static void DressOfficer(Animator model) =>
            Coat(model, Cloth("M_GUARD_Coat", new Color(0.2f, 0.22f, 0.21f), 0.05f), true, Lit("M_GUARD_CapWool", new Color(0.2f, 0.22f, 0.21f), 0f, 0.08f), false);

        public static void DressKessler(Animator model) =>
            Coat(model, Cloth("M_KESSLER_Coat", new Color(0.02f, 0.02f, 0.025f), 0.62f), true, Lit("M_KESSLER_Cap", new Color(0.025f, 0.025f, 0.03f), 0f, 0.3f), true);

        private static void Coat(Animator model, Material cloth, bool officer, Material cap, bool monocle)
        {
            CostumeLooks.SetBody(CharacterModelKit.Guard, CostumeLooks.GuardSkin);
            var coat = new Dictionary<string, Material>
            {
                { "SKIN_Men", FacultyLooks.Skin(CharacterModelKit.Guard) }, { "COAT_Body", cloth }, { "COAT_Tails", cloth }, { "COAT_Collar", cloth },
                { "COAT_Belt", Leather }, { "COAT_Buttons", Brass }, { "COAT_Armband", Red }, { "BREECHES", Cloth("M_GUARD_Breeches", new Color(0.17f, 0.18f, 0.18f)) }, { "BOOTS", Leather },
            };
            var uniform = new Dictionary<string, Material> { { "GUARD_Gloves", Leather } };
            if (officer)
            {
                coat["CAP_Crown"] = cap;
                coat["CAP_Band"] = Red;
                coat["CAP_Visor"] = Lit("M_GUARD_Visor", new Color(0.015f, 0.015f, 0.018f), 0f, 0.85f);
                coat["CAP_Badge"] = Brass;
                coat["STRAP"] = Leather;
                coat["HAIR_Buzzed"] = Lit("M_GUARD_Hair", new Color(0.1f, 0.075f, 0.05f), 0f, 0.2f);
            }
            else
            {
                uniform["GUARD_Helmet"] = Lit("M_GUARD_Steel", new Color(0.22f, 0.24f, 0.26f), 0.75f, 0.55f);
                uniform["GUARD_Crest"] = Red;
            }
            if (monocle) coat["MONOCLE"] = Brass;
            Dress(model, FacultyLooks.MenPath, coat, true);
            Dress(model, CostumeLooks.GuardCostumePath, uniform, true, append: true);
            HideBody(model);
        }

        // The lantern hangs from the right hand; the controller's last layer holds that arm up. In a fight it hangs on the belt.
        public static void GiveLantern(Animator model, GuardBrain brain, GuardProfile profile)
        {
            model.runtimeAnimatorController = NpcAnimatorBuilder.EnsureLantern(profile);
            GameObject pivot = LanternInHand(model, brain.transform, out Light flame);
            if (pivot == null) return;
            LightGameplayBuilder.Zone(brain.transform, "LanternLight", Vector3.zero, new Vector3(4.5f, 3f, 5f));
            Transform pool = brain.transform.Find("LanternLight");
            pool.SetLocalPositionAndRotation(new Vector3(0f, 1.2f, 2f), Quaternion.identity); // from 0.5 m behind him to 4.5 m ahead
            EditorAssetUtils.Wire(pivot.AddComponent<HangingLantern>(), ("brain", brain), ("animator", model), ("flame", flame), ("lightPool", pool.gameObject),
                ("beltHook", GuardArmory.OnBelt(model, "LanternHook", -62f)));
        }

        // Only the lantern and its light; somebody has to keep it upright (HangingLantern, PosedActor).
        public static GameObject LanternInHand(Animator model, Transform owner, out Light flame)
        {
            flame = null;
            Transform hand = Find(model.transform, "hand_r"), knuckle = Find(model.transform, "middle_01_r");
            if (hand == null || knuckle == null)
            {
                Debug.LogWarning("[AXIOM] No right hand found for the lantern.");
                return null;
            }
            var pivot = new GameObject("Lantern") { layer = owner.gameObject.layer };
            pivot.transform.SetParent(hand, false);
            pivot.transform.position = Vector3.Lerp(hand.position, knuckle.position, 0.85f) + Vector3.down * 0.035f;
            pivot.transform.rotation = owner.rotation;
            Vector3 size = hand.lossyScale;
            pivot.transform.localScale = new Vector3(1f / size.x, 1f / size.y, 1f / size.z);
            PropKit.Place(pivot.transform, "PROP_HandLantern", Vector3.zero);

            flame = new GameObject("Flame") { layer = owner.gameObject.layer }.AddComponent<Light>();
            flame.transform.SetParent(pivot.transform, false);
            flame.transform.localPosition = new Vector3(0f, -0.28f, 0f);
            flame.type = LightType.Point;
            flame.color = ZoneLightsBuilder.Gold;
            flame.intensity = 3.5f;
            flame.range = 6.5f;
            flame.shadows = LightShadows.None;
            return pivot;
        }

        private static Transform Find(Transform root, string name)
        {
            foreach (Transform t in root.GetComponentsInChildren<Transform>(true)) if (t.name == name) return t;
            return null;
        }
    }
}
