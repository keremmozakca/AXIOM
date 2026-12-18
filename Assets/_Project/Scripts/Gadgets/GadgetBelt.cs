// The player's gadget belt: how many charges of each gadget are left.
// Gadget scripts ask TryUse before using a charge; pickups call AddCharges. Every change fires ChargesChanged,
// which the HUD listens to (nothing polls the charges).
using System;
using UnityEngine;

namespace Axiom.Gadgets
{
    public class GadgetBelt : MonoBehaviour
    {
        [SerializeField] private GadgetData[] gadgets = Array.Empty<GadgetData>();

        public event Action<GadgetData, int, int> ChargesChanged; // gadget, current, max

        private int[] charges;

        private void Awake()
        {
            charges = new int[gadgets.Length];
            for (int i = 0; i < gadgets.Length; i++) charges[i] = Mathf.Min(gadgets[i].startCharges, gadgets[i].maxCharges);
        }

        // Lets the HUD show the starting values once everything has subscribed in OnEnable.
        private void Start()
        {
            for (int i = 0; i < gadgets.Length; i++) ChargesChanged?.Invoke(gadgets[i], charges[i], gadgets[i].maxCharges);
        }

        public int GetCharges(GadgetData gadget)
        {
            int index = Array.IndexOf(gadgets, gadget);
            return index >= 0 ? charges[index] : 0;
        }

        // Spends one charge. Returns false (and spends nothing) when the gadget is empty or not on the belt.
        public bool TryUse(GadgetData gadget)
        {
            int index = Array.IndexOf(gadgets, gadget);
            if (index < 0 || charges[index] <= 0) return false;
            SetCharges(index, charges[index] - 1);
            return true;
        }

        // Adds charges up to the maximum. Returns false when the belt is already full (the pickup then stays).
        public bool AddCharges(GadgetData gadget, int amount)
        {
            int index = Array.IndexOf(gadgets, gadget);
            if (index < 0 || charges[index] >= gadget.maxCharges) return false;
            SetCharges(index, Mathf.Min(gadget.maxCharges, charges[index] + amount));
            return true;
        }

        private void SetCharges(int index, int value)
        {
            charges[index] = value;
            ChargesChanged?.Invoke(gadgets[index], value, gadgets[index].maxCharges);
        }
    }
}
