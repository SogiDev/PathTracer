using System.Collections.Generic;
using System.Text;
using TMPro;
using UnityEngine;
using Unity.Scripting.LifecycleManagement;

namespace DS
{
    public enum InventoryUIRole
    {
        /// <summary>Shows the player's inventory.</summary>
        Player,
        /// <summary>Shows whichever storage object the player opened.</summary>
        Storage,
        /// <summary>Shows the holder set in the inspector or through Bind.</summary>
        Other
    }

    /// <summary>
    /// Shows an inventory as a grid of ItemSlots and keeps them in step with it. The inventory data lives on an
    /// InventoryHolder (the player, a chest), so two windows (player and storage) can show and swap items at once.
    /// </summary>
    public partial class InventoryUI : MonoBehaviour
    {
        [SerializeField] private InventoryUIRole role = InventoryUIRole.Player;

        [Tooltip("The inventory shown. Player: found on the player when empty. Storage: set when a storage object opens.")]
        [SerializeField] private InventoryHolder holder;

        [Header("Layout")]
        [Tooltip("Shown and hidden by Open and Close. Empty: this GameObject.")]
        [SerializeField] private GameObject panel;
        [Tooltip("Slots are made under this, one per inventory slot. Give it a GridLayoutGroup.")]
        [SerializeField] private RectTransform slotContainer;
        [SerializeField] private ItemSlot slotPrefab;
        [SerializeField] private TMP_Text title;

        [Header("Details (optional)")]
        [Tooltip("Shows the hovered item's name, type, element, cost and description.")]
        [SerializeField] private TMP_Text detailsText;

        [Header("Behaviour")]
        [Tooltip("Open: frees the cursor and stops player input and camera movement, as the Screen UI does.")]
        [SerializeField] private bool pauseGameplayWhileOpen = true;
        [SerializeField] private bool startOpen = true;

        [AutoStaticsCleanup]
        private static InventoryUI player, storage;
        [AutoStaticsCleanup]
        private static readonly List<InventoryUI> openWindows = new();
        [AutoStaticsCleanup]
        private static int gameplayPauses;
        [AutoStaticsCleanup]
        private static CursorLockMode cursorLockBeforePause;
        [AutoStaticsCleanup]
        private static bool cursorVisibleBeforePause;
        [AutoStaticsCleanup]

        [SerializeField] private readonly List<ItemSlot> slots = new();
        private Inventory inventory;
        private bool initialized;
        private bool pausedGameplay;
        private bool openedWithStorage;

        /// <summary>The window showing the player's inventory, inactive ones included.</summary>
        public static InventoryUI Player => player != null ? player : player = Find(InventoryUIRole.Player);
        /// <summary>The window storage objects open in, inactive ones included.</summary>
        public static InventoryUI Storage => storage != null ? storage : storage = Find(InventoryUIRole.Storage);
        public static IReadOnlyList<InventoryUI> OpenWindows => openWindows;

        public InventoryUIRole Role => role;
        public InventoryHolder Holder => holder;
        public Inventory Inventory => inventory;
        public bool IsOpen => Panel.activeInHierarchy && openWindows.Contains(this);
        private GameObject Panel => panel != null ? panel : gameObject;

        #region Setup

        // With Enter Play Mode domain reload off, statics survive between plays: start each play clean
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics()
        {
            player = storage = null;
            openWindows.Clear();
            gameplayPauses = 0;
        }

        private void Awake() => Initialize();

        private void Initialize()
        {
            if (initialized) return;
            initialized = true;

            if (role == InventoryUIRole.Player && player == null) player = this;
            if (role == InventoryUIRole.Storage && storage == null) storage = this;
            if (slotPrefab == null) Debug.LogError($"{name}: no Item Slot prefab.", this);
            if (slotContainer == null) slotContainer = transform as RectTransform;
        }

        private void Start()
        {
            if (holder == null && role == InventoryUIRole.Player) holder = FindPlayerHolder();
            if (holder != null && inventory == null) Bind(holder);

            if (startOpen) Open();
            else if (!openWindows.Contains(this)) Panel.SetActive(false);
        }

        private void OnDestroy()
        {
            Unbind();
            if (openWindows.Remove(this)) ReleaseGameplay();
            if (player == this) player = null;
            if (storage == this) storage = null;
        }

        private static InventoryUI Find(InventoryUIRole role)
        {
            foreach (var ui in FindObjectsByType<InventoryUI>(FindObjectsInactive.Include))
            {
                if (ui.role != role) continue;
                ui.Initialize();
                return ui;
            }
            return null;
        }

        private static InventoryHolder FindPlayerHolder()
        {
            var playerManager = PlayerManager.Instance;
            return playerManager != null ? playerManager.GetComponentInChildren<InventoryHolder>() : null;
        }

        #endregion

        #region Binding

        /// <summary>Shows this holder's inventory, replacing whatever was shown.</summary>
        public void Bind(InventoryHolder newHolder)
        {
            Initialize();
            Unbind();

            holder = newHolder;
            if (holder == null) return;

            inventory = holder.Inventory;
            inventory.SlotChanged += RefreshSlot;
            inventory.Rebuilt += Rebuild;

            if (title != null) title.text = holder.DisplayName;
            Rebuild();
        }

        public void Unbind()
        {
            if (inventory != null)
            {
                inventory.SlotChanged -= RefreshSlot;
                inventory.Rebuilt -= Rebuild;
            }
            inventory = null;
            ShowDetails(null);
        }

        /// <summary>Makes one slot per inventory slot, reusing the ones already made.</summary>
        private void Rebuild()
        {
            var capacity = inventory != null ? inventory.Capacity : 0;

            while (slots.Count < capacity && slotPrefab != null)
            {
                var slot = Instantiate(slotPrefab, slotContainer);
                slot.name = $"{slotPrefab.name} {slots.Count}";
                slots.Add(slot);
            }

            for (var i = 0; i < slots.Count; i++)
            {
                var used = i < capacity;
                slots[i].gameObject.SetActive(used);
                if (used) slots[i].Setup(this, i);
            }
        }

        private void RefreshSlot(int index)
        {
            if (index >= 0 && index < slots.Count) slots[index].Refresh();
        }

        #endregion

        #region Opening

        public void Toggle()
        {
            if (IsOpen) Close();
            else Open();
        }

        public void Open()
        {
            Initialize();
            if (inventory == null)
            {
                if (holder == null && role == InventoryUIRole.Player) holder = FindPlayerHolder();
                if (holder != null) Bind(holder);
            }

            Panel.SetActive(true);
            if (!openWindows.Contains(this)) openWindows.Add(this);
            if (pauseGameplayWhileOpen && !pausedGameplay) PauseGameplay();
        }

        public void Close()
        {
            ItemSlot.CancelDrag();
            ShowDetails(null);

            Panel.SetActive(false);
            openWindows.Remove(this);
            if (pausedGameplay) ReleaseGameplay();

            // The storage window owns the player window it opened; closing the player window closes the storage too
            if (role == InventoryUIRole.Storage)
            {
                if (holder != null) Unbind();
                holder = null;
                var playerUI = Player;
                if (playerUI != null && playerUI.openedWithStorage)
                {
                    playerUI.openedWithStorage = false;
                    playerUI.Close();
                }
            }
            else if (role == InventoryUIRole.Player && Storage != null && Storage.IsOpen)
            {
                Storage.Close();
            }
        }

        /// <summary>Opens a storage object's inventory beside the player's. False if there's no storage window.</summary>
        public static bool OpenStorage(InventoryHolder storageHolder)
        {
            var storageUI = Storage;
            if (storageUI == null || storageHolder == null)
            {
                Debug.LogWarning("No InventoryUI with the Storage role to open the storage in.");
                return false;
            }

            storageUI.Bind(storageHolder);
            storageUI.Open();

            var playerUI = Player;
            if (playerUI != null && !playerUI.IsOpen)
            {
                playerUI.Open();
                playerUI.openedWithStorage = true;
            }
            return true;
        }

        public static void CloseStorage()
        {
            if (Storage != null && Storage.IsOpen) Storage.Close();
        }

        // Stops player input the way PlayerUI does for its screens, unless one of those screens already did
        private void PauseGameplay()
        {
            pausedGameplay = true;
            if (gameplayPauses++ > 0) return;

            cursorLockBeforePause = Cursor.lockState;
            cursorVisibleBeforePause = Cursor.visible;
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;

            if (UIAlreadyPausing()) return;
            SetGameplayInput(false);
        }

        private void ReleaseGameplay()
        {
            if (!pausedGameplay) return;
            pausedGameplay = false;
            if (--gameplayPauses > 0) return;
            gameplayPauses = 0;

            Cursor.lockState = cursorLockBeforePause;
            Cursor.visible = cursorVisibleBeforePause;

            if (UIAlreadyPausing()) return;
            SetGameplayInput(true);
        }

        private static bool UIAlreadyPausing()
        {
            var ui = PlayerUI.Instance;
            return ui != null && (ui.screenPause || ui.worldPause);
        }

        private static void SetGameplayInput(bool enabled)
        {
            if (PlayerCamera.Instance != null) PlayerCamera.Instance.ToggleCameraMovement(true, enabled);

            var input = PlayerInputManager.Instance;
            if (input == null) return;
            input.ToggleUIMap(true, !enabled);
            input.TogglePlayerMap(true, enabled);
        }

        #endregion

        #region Slot actions

        /// <summary>The other open window items are quick-moved to: storage from the player's, the player's from storage.</summary>
        public InventoryUI Counterpart
        {
            get
            {
                var other = role == InventoryUIRole.Storage ? Player : Storage;
                if (other != null && other != this && other.IsOpen && other.inventory != null) return other;

                foreach (var window in openWindows)
                {
                    if (window != this && window.inventory != null) return window;
                }
                return null;
            }
        }

        /// <summary>Moves a slot's whole stack to the other open window (shift-click).</summary>
        public bool QuickTransfer(int index)
        {
            var other = Counterpart;
            return other != null && Inventory.Transfer(inventory, index, other.inventory);
        }

        public void ShowDetails(ItemSlot slot)
        {
            if (detailsText == null) return;

            if (slot == null || slot.Stack.IsEmpty)
            {
                detailsText.text = string.Empty;
                return;
            }

            var item = slot.Stack.item;
            var text = new StringBuilder();
            text.AppendLine($"<b>{item}</b>");
            text.AppendLine($"{item.rarity} {item.ItemType}");
            if (item.element != AbilityElement.None) text.AppendLine($"Element: {item.element}");
            text.AppendLine($"Cost: {item.cost}");
            if (item.IsStackable) text.AppendLine($"Amount: {slot.Stack.amount} / {item.MaxStack}");
            if (!string.IsNullOrEmpty(item.description)) text.Append(item.description);
            detailsText.text = text.ToString();
        }

        #endregion
    }
}
