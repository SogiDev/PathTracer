using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using Unity.Scripting.LifecycleManagement;

namespace DS
{
    /// <summary>
    /// One inventory slot on screen: shows the item's icon and amount. Drag it onto another slot, in the same window
    /// or another one (player and storage), to move, stack or swap the items.
    /// Left-drag moves the whole stack, right-drag half of it. Shift-click sends the stack to the other open window.
    /// </summary>
    public partial class ItemSlot : MonoBehaviour,
        IBeginDragHandler, IDragHandler, IEndDragHandler, IDropHandler,
        IPointerClickHandler, IPointerEnterHandler, IPointerExitHandler
    {
        [Tooltip("Shows the item's icon. Hidden when the slot is empty.")]
        [SerializeField] private Image icon;
        [Tooltip("Shows how many are in the stack. Hidden for a single item.")]
        [SerializeField] private TMP_Text amountText;
        [Tooltip("The slot's background: needs Raycast Target on so the slot can be dragged and dropped on.")]
        [SerializeField] private Image background;

        [Header("Colors")]
        [SerializeField] private Color normalColor = new(1f, 1f, 1f, 0.5f);
        [SerializeField] private Color hoverColor = new(1f, 1f, 1f, 0.85f);
        [SerializeField] private Color draggingIconColor = new(1f, 1f, 1f, 0.35f);
        [SerializeField] private Vector2 dragIconSize = new(64f, 64f);

        [AutoStaticsCleanup]
        private static ItemSlot dragSource;
        [AutoStaticsCleanup]
        private static int dragAmount;
        [AutoStaticsCleanup]
        private static RectTransform dragIcon;


        public InventoryUI Owner { get; private set; }
        public int Index { get; private set; }
        public Inventory Inventory => Owner != null ? Owner.Inventory : null;
        public ItemStack Stack => Inventory != null && Inventory.IsValidIndex(Index) ? Inventory[Index] : ItemStack.Empty;

        /// <summary>Called by InventoryUI when it makes or reuses the slot.</summary>
        public void Setup(InventoryUI owner, int index)
        {
            Owner = owner;
            Index = index;
            if (background != null) background.color = normalColor;
            Refresh();
        }

        public void Refresh()
        {
            var stack = Stack;

            if (icon != null)
            {
                icon.sprite = stack.IsEmpty ? null : stack.item.icon;
                icon.enabled = !stack.IsEmpty;
                icon.color = dragSource == this ? draggingIconColor : Color.white;
                icon.raycastTarget = false;
            }

            if (amountText != null)
            {
                amountText.text = !stack.IsEmpty && stack.amount > 1 ? stack.amount.ToString() : string.Empty;
                amountText.raycastTarget = false;
            }
        }

        #region Dragging

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics()
        {
            dragSource = null;
            dragAmount = 0;
            dragIcon = null;
        }

        public void OnBeginDrag(PointerEventData eventData)
        {
            var stack = Stack;
            if (stack.IsEmpty || eventData.button == PointerEventData.InputButton.Middle)
            {
                eventData.pointerDrag = null; // nothing to drag: don't send OnDrag / OnDrop for this press
                return;
            }

            dragSource = this;
            dragAmount = eventData.button == PointerEventData.InputButton.Right
                ? Mathf.CeilToInt(stack.amount / 2f)
                : stack.amount;

            CreateDragIcon(stack.item.icon);
            MoveDragIcon(eventData);
            Refresh();
        }

        public void OnDrag(PointerEventData eventData)
        {
            if (dragSource == this) MoveDragIcon(eventData);
        }

        public void OnEndDrag(PointerEventData eventData)
        {
            if (dragSource == this) CancelDrag();
        }

        /// <summary>Called on the slot the drag ends over: moves, stacks or swaps the dragged items into it.</summary>
        public void OnDrop(PointerEventData eventData)
        {
            var source = dragSource;
            if (source == null || source == this || source.Inventory == null || Inventory == null) return;

            var amount = dragAmount < source.Stack.amount ? dragAmount : -1;
            if (!Inventory.Move(source.Inventory, source.Index, Inventory, Index, amount))
            {
                // A split dropped on a different item can't swap: drop the whole stack in to swap instead
                Debug.Log($"Can't move {source.Stack.item} there.", this);
            }

            Owner.ShowDetails(this);
        }

        /// <summary>Ends any drag in progress without moving anything.</summary>
        public static void CancelDrag()
        {
            var source = dragSource;
            dragSource = null;
            dragAmount = 0;
            if (dragIcon != null) Destroy(dragIcon.gameObject);
            dragIcon = null;
            if (source != null) source.Refresh();
        }

        private void CreateDragIcon(Sprite sprite)
        {
            if (dragIcon != null) Destroy(dragIcon.gameObject);

            var canvas = GetComponentInParent<Canvas>();
            if (canvas == null) return;
            canvas = canvas.rootCanvas;

            var go = new GameObject("Dragged Item", typeof(RectTransform), typeof(CanvasGroup), typeof(Image));
            dragIcon = (RectTransform)go.transform;
            dragIcon.SetParent(canvas.transform, false);
            dragIcon.SetAsLastSibling();
            dragIcon.sizeDelta = icon != null ? icon.rectTransform.rect.size : dragIconSize;
            if (dragIcon.sizeDelta == Vector2.zero) dragIcon.sizeDelta = dragIconSize;

            // The icon follows the pointer: it must not catch the raycast meant for the slot under it
            var group = go.GetComponent<CanvasGroup>();
            group.blocksRaycasts = false;
            group.interactable = false;

            var image = go.GetComponent<Image>();
            image.sprite = sprite;
            image.preserveAspect = true;
            image.raycastTarget = false;
        }

        private void MoveDragIcon(PointerEventData eventData)
        {
            if (dragIcon == null) return;
            var parent = (RectTransform)dragIcon.parent;
            if (RectTransformUtility.ScreenPointToWorldPointInRectangle(parent, eventData.position, eventData.pressEventCamera, out var world))
            {
                dragIcon.position = world;
                dragIcon.rotation = parent.rotation;
            }
        }

        #endregion

        #region Pointer

        public void OnPointerClick(PointerEventData eventData)
        {
            if (eventData.dragging || eventData.button != PointerEventData.InputButton.Left || Stack.IsEmpty) return;

            var keyboard = Keyboard.current;
            if (keyboard != null && keyboard.shiftKey.isPressed) Owner.QuickTransfer(Index);
        }

        public void OnPointerEnter(PointerEventData eventData)
        {
            if (background != null) background.color = hoverColor;
            if (Owner != null) Owner.ShowDetails(this);
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            if (background != null) background.color = normalColor;
            if (Owner != null) Owner.ShowDetails(null);
        }

        private void OnDisable()
        {
            if (dragSource == this) CancelDrag();
            if (background != null) background.color = normalColor;
        }

        #endregion
    }
}
