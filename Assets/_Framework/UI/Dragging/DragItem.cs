using UnityEngine;
using UnityEngine.EventSystems;

namespace Framework.UI.Dragging
{
    /// <summary>
    /// Makes a UI element draggable between containers. Subclass it for the concrete item type and
    /// place it on the draggable UI object. During drag the item reparents to the canvas; on drop
    /// it returns to its slot and the resolved <see cref="IDragContainer{T}"/> updates the data
    /// (swap, transfer, or partial take-back). Ported from RPG-master's GameDev.tv drag system,
    /// with <c>[RequireComponent(typeof(CanvasGroup))]</c> added (it relies on one).
    /// </summary>
    /// <typeparam name="T">The type representing the item being dragged.</typeparam>
    [RequireComponent(typeof(CanvasGroup))]
    public class DragItem<T> : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
        where T : class
    {
        private Vector3 _startPosition;
        private Transform _originalParent;
        private IDragSource<T> _source;
        private Canvas _parentCanvas;

        private void Awake()
        {
            _parentCanvas = GetComponentInParent<Canvas>();
            _source = GetComponentInParent<IDragSource<T>>();
        }

        void IBeginDragHandler.OnBeginDrag(PointerEventData eventData)
        {
            _startPosition = transform.position;
            _originalParent = transform.parent;
            // Disable raycast blocking so the drop target underneath receives the pointer.
            GetComponent<CanvasGroup>().blocksRaycasts = false;
            transform.SetParent(_parentCanvas.transform, true);
        }

        void IDragHandler.OnDrag(PointerEventData eventData)
        {
            transform.position = eventData.position;
        }

        void IEndDragHandler.OnEndDrag(PointerEventData eventData)
        {
            transform.position = _startPosition;
            GetComponent<CanvasGroup>().blocksRaycasts = true;
            transform.SetParent(_originalParent, true);

            IDragDestination<T> container = !EventSystem.current.IsPointerOverGameObject()
                ? _parentCanvas.GetComponent<IDragDestination<T>>()
                : GetContainer(eventData);

            if (container != null) DropItemIntoContainer(container);
        }

        private IDragDestination<T> GetContainer(PointerEventData eventData)
        {
            return eventData.pointerEnter
                ? eventData.pointerEnter.GetComponentInParent<IDragDestination<T>>()
                : null;
        }

        private void DropItemIntoContainer(IDragDestination<T> destination)
        {
            if (ReferenceEquals(destination, _source)) return;

            var destinationContainer = destination as IDragContainer<T>;
            var sourceContainer = _source as IDragContainer<T>;

            // A swap isn't possible if either side isn't a container or the destination is empty.
            if (destinationContainer == null || sourceContainer == null ||
                destinationContainer.GetItem() == null ||
                ReferenceEquals(destinationContainer.GetItem(), sourceContainer.GetItem()))
            {
                AttemptSimpleTransfer(destination);
                return;
            }

            AttemptSwap(destinationContainer, sourceContainer);
        }

        private void AttemptSwap(IDragContainer<T> destination, IDragContainer<T> source)
        {
            // Provisionally remove items from both sides.
            int removedSourceNumber = source.GetNumber();
            T removedSourceItem = source.GetItem();
            int removedDestinationNumber = destination.GetNumber();
            T removedDestinationItem = destination.GetItem();

            source.RemoveItems(removedSourceNumber);
            destination.RemoveItems(removedDestinationNumber);

            int sourceTakeBackNumber = CalculateTakeBack(removedSourceItem, removedSourceNumber, source, destination);
            int destinationTakeBackNumber = CalculateTakeBack(removedDestinationItem, removedDestinationNumber, destination, source);

            if (sourceTakeBackNumber > 0)
            {
                source.AddItems(removedSourceItem, sourceTakeBackNumber);
                removedSourceNumber -= sourceTakeBackNumber;
            }
            if (destinationTakeBackNumber > 0)
            {
                destination.AddItems(removedDestinationItem, destinationTakeBackNumber);
                removedDestinationNumber -= destinationTakeBackNumber;
            }

            // Abort if the swap can't fully complete.
            if (source.MaxAcceptable(removedDestinationItem) < removedDestinationNumber ||
                destination.MaxAcceptable(removedSourceItem) < removedSourceNumber)
            {
                destination.AddItems(removedDestinationItem, removedDestinationNumber);
                source.AddItems(removedSourceItem, removedSourceNumber);
                return;
            }

            if (removedDestinationNumber > 0) source.AddItems(removedDestinationItem, removedDestinationNumber);
            if (removedSourceNumber > 0) destination.AddItems(removedSourceItem, removedSourceNumber);
        }

        private bool AttemptSimpleTransfer(IDragDestination<T> destination)
        {
            T draggingItem = _source.GetItem();
            int draggingNumber = _source.GetNumber();

            int acceptable = destination.MaxAcceptable(draggingItem);
            int toTransfer = Mathf.Min(acceptable, draggingNumber);

            if (toTransfer > 0)
            {
                _source.RemoveItems(toTransfer);
                destination.AddItems(draggingItem, toTransfer);
                return false;
            }

            return true;
        }

        private int CalculateTakeBack(T removedItem, int removedNumber, IDragContainer<T> removeSource, IDragContainer<T> destination)
        {
            int takeBackNumber = 0;
            int destinationMaxAcceptable = destination.MaxAcceptable(removedItem);

            if (destinationMaxAcceptable < removedNumber)
            {
                takeBackNumber = removedNumber - destinationMaxAcceptable;

                int sourceTakeBackAcceptable = removeSource.MaxAcceptable(removedItem);
                if (sourceTakeBackAcceptable < takeBackNumber) return 0; // abort and reset
            }
            return takeBackNumber;
        }
    }
}
