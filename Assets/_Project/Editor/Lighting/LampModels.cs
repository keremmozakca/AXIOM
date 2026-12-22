// Gives a lamp (ZoneLightsBuilder.Lamp: a Light with a glowing "Bulb" box) a real lamp model (phase R3). Each call
// replaces the previous model, so the lighting step can run again. The light stays where the model's flame is:
//   Wall       : gas lamp on the wall that a ray along `towards` hits; the light moves to 1.5 m in front of it
//   Chandelier : hangs in place, with a rod up to the ceiling above
//   Street     : cast-iron gas lamp, light 3.6 m above the ground      Torch : iron fire bowl, light 2.4 m above it
//   Desk       : green banker's lamp, light 0.25 m above the desk top
using UnityEngine;

namespace Axiom.EditorTools
{
    public static class LampModels
    {
        private const string ModelName = "LampModel";

        public static Light Wall(Light lamp, Vector3 towards)
        {
            Physics.SyncTransforms();
            Vector3 position = lamp.transform.position;
            if (!Physics.Raycast(position, towards, out RaycastHit hit, 3f, LayerMask.GetMask("Environment")))
            {
                Debug.LogWarning($"[AXIOM] No wall found for lamp {lamp.name} at {position}.");
                return lamp;
            }
            // The glass globe is 0.3 m off the wall; the light itself 1.5 m, so it does not burn the wall out to white.
            const float globe = 0.3f, source = 1.5f;
            lamp.transform.position = hit.point - towards * source;
            Model(lamp, "PROP_WallGasLamp", towards * (source - globe), Quaternion.LookRotation(-towards).eulerAngles.y);
            return lamp;
        }

        public static Light Chandelier(Light lamp)
        {
            const float rodStart = 0.45f;
            GameObject model = Model(lamp, "PROP_Chandelier", Vector3.zero, 0f);
            if (model == null) return lamp;
            Physics.SyncTransforms();
            Vector3 top = lamp.transform.position + Vector3.up * rodStart;
            if (Physics.Raycast(top, Vector3.up, out RaycastHit hit, 12f, LayerMask.GetMask("Environment")) && hit.distance > 0.02f)
            {
                GameObject rod = PropKit.Place(model.transform, "PROP_ChandelierRod", Vector3.up * rodStart);
                rod.transform.localScale = new Vector3(1f, hit.distance, 1f);
            }
            return lamp;
        }

        public static Light Street(Light lamp) => Stand(lamp, "PROP_StreetGasLamp", 3.6f);

        public static Light Torch(Light lamp) => Stand(lamp, "PROP_TorchStand", 2.4f);

        public static Light Desk(Light lamp)
        {
            Model(lamp, "PROP_BankerLamp", Vector3.down * 0.25f, 0f);
            Transform bulb = lamp.transform.Find("Bulb");
            bulb.gameObject.SetActive(true);
            bulb.localScale = new Vector3(0.07f, 0.05f, 0.07f);
            bulb.localPosition = new Vector3(0f, 0.095f, 0.03f); // at the model's bulb, under the shade
            return lamp;
        }

        private static Light Stand(Light lamp, string prop, float height)
        {
            Model(lamp, prop, Vector3.down * height, 0f);
            return lamp;
        }

        // The model's own glass or flames glow, so the placeholder bulb is switched off.
        private static GameObject Model(Light lamp, string prop, Vector3 localPosition, float yaw)
        {
            foreach (string name in new[] { ModelName, prop }) // `prop`: the child's name before R3
            {
                Transform old = lamp.transform.Find(name);
                if (old != null) Object.DestroyImmediate(old.gameObject);
            }
            GameObject model = PropKit.Place(lamp.transform, prop, localPosition, yaw);
            if (model == null) return null;
            model.name = ModelName;
            lamp.transform.Find("Bulb").gameObject.SetActive(false);
            return model;
        }
    }
}
