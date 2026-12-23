// The player's gadget belt: how many charges of each gadget are left.
// Gadget scripts ask TryUse before using a charge; pickups call AddCharges. Every change fires ChargesChanged,
// which the HUD listens to (nothing polls the charges).
// After a restart from a checkpoint the belt starts with the share of the charges that the difficulty allows (CheckpointCharges).
// Selected = the gadget in hand (the first one at the start). Only the selected gadget reacts to Use Gadget;
// Select / SelectNext change it and fire SelectionChanged (HUD).
using System;
using System.Collections.Generic;
using Axiom.Core;
using UnityEngine;

namespace Axiom.Gadgets
{
    public class GadgetBelt : MonoBehaviour
    {
        [SerializeField] private GadgetData[] gadgets = Array.Empty<GadgetData>();
        [SerializeField] private DifficultySettings difficulty;

        public event Action<GadgetData, int, int> ChargesChanged; // gadget, current, max
        public event Action<GadgetData> SelectionChanged;

        public GadgetData Selected { get; private set; }
        public IReadOnlyList<GadgetData> Gadgets => gadgets; // slot order: 1 = resonator, 2 = Volta (3 = Mesmer later)

        private int[] charges;

        private void Awake()
        {
            charges = new int[gadgets.Length];
            for (int i = 0; i < gadgets.Length; i++)
            {
                int start = CheckpointManager.StartsAtCheckpoint ? CheckpointCharges(gadgets[i].startCharges) : gadgets[i].startCharges;
                charges[i] = Mathf.Min(start, gadgets[i].maxCharges);
            }
            Selected = gadgets.Length > 0 ? gadgets[0] : null;
        }

        // Lets the HUD show the starting values once everything has subscribed in OnEnable.
        private void Start()
        {
            for (int i = 0; i < gadgets.Length; i++) ChargesChanged?.Invoke(gadgets[i], charges[i], gadgets[i].maxCharges);
            SelectionChanged?.Invoke(Selected);
        }

        public void Select(GadgetData gadget)
        {
            if (gadget == Selected || Array.IndexOf(gadgets, gadget) < 0) return;
            Selected = gadget;
            SelectionChanged?.Invoke(gadget);
        }

        // Slot by number (0-based); a slot with no gadget yet (the Mesmer Lens) is ignored.
        public void SelectIndex(int index)
        {
            if (index >= 0 && index < gadgets.Length) Select(gadgets[index]);
        }

        public void SelectNext() => Step(1);

        public void SelectPrevious() => Step(-1);

        private void Step(int direction)
        {
            if (gadgets.Length == 0) return;
            int index = (Array.IndexOf(gadgets, Selected) + direction + gadgets.Length) % gadgets.Length;
            Select(gadgets[index]);
        }

        // Hard: half of them, rounded up, so a gadget that was there never comes back empty.
        public int CheckpointCharges(int full) => Mathf.CeilToInt(full * difficulty.Active.checkpointCharges);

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
