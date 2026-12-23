// Base class for a menu panel that is always in the scene and only shown or hidden.
// Hiding uses a CanvasGroup (alpha 0, no clicks) instead of SetActive, so references never break.
// When a panel opens, its first button is selected, which makes keyboard and gamepad navigation work at once
// (a panel can choose another one: FirstSelected).
using UnityEngine;
using UnityEngine.EventSystems;

namespace Axiom.UI
{
    public abstract class MenuPanel : MonoBehaviour
    {
        [SerializeField] private CanvasGroup group;
        [SerializeField] private UnityEngine.UI.Selectable firstSelected;
        [SerializeField] private EventSystem eventSystem;

        protected virtual UnityEngine.UI.Selectable FirstSelected => firstSelected;

        protected void Show(bool visible)
        {
            group.alpha = visible ? 1f : 0f;
            group.interactable = visible;
            group.blocksRaycasts = visible;
            if (visible && FirstSelected != null) eventSystem.SetSelectedGameObject(FirstSelected.gameObject);
        }
    }
}
