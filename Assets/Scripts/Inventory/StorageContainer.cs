using UnityEngine;

namespace DS
{
    /// <summary>
    /// A chest, crate or other storage object. Interacting opens its inventory beside the player's,
    /// so items can be dragged between them. Closes when the player walks away.
    /// </summary>
    [RequireComponent(typeof(InventoryHolder))]
    public class StorageContainer : MonoBehaviour, IInteractable
    {
        [Tooltip("The storage window closes when the player is farther than this.")]
        [SerializeField, Min(0)] private float closeDistance = 4f;

        private InventoryHolder holder;
        private Transform viewer;

        public InventoryHolder Holder => holder != null ? holder : holder = GetComponent<InventoryHolder>();

        public void OnInteract(CharacterManager interactor)
        {
            if (interactor == null) return;

            if (InventoryUI.Storage != null && InventoryUI.Storage.IsOpen && InventoryUI.Storage.Holder == Holder)
            {
                Close();
                return;
            }

            if (!InventoryUI.OpenStorage(Holder)) return;
            viewer = interactor.transform;
        }

        private void Update()
        {
            if (viewer == null) return;

            var storage = InventoryUI.Storage;
            if (storage == null || !storage.IsOpen || storage.Holder != Holder)
            {
                viewer = null;
                return;
            }

            if ((viewer.position - transform.position).sqrMagnitude > closeDistance * closeDistance) Close();
        }

        public void Close()
        {
            viewer = null;
            InventoryUI.CloseStorage();
        }

        private void OnDisable()
        {
            if (viewer != null) Close();
        }
    }
}
