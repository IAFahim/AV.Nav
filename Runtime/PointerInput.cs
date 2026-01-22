using AV.InputAdapters.Runtime;
using UnityEngine;
using UnityEngine.InputSystem;

namespace AV.Nav.Runtime
{
    /// <summary>
    /// Handles pointer input for navigation using Input System.
    /// Follows naming guidelines: descriptive variable names, no abbreviations.
    /// </summary>
    public class PointerInput : MonoBehaviour
    {
        public Component positionReceiverComponent;
        public Component hitProviderComponent;
        public NavCharacterController characterController;

        private IPositionReceiver _positionReceiver;
        private IHitProvider _hitProvider;

        private InputAction positionAction;
        private InputAction clickAction;

        private void OnValidate()
        {
            if (positionReceiverComponent == null) positionReceiverComponent = GetComponent<IPositionReceiver>() as Component;
            if (positionReceiverComponent == null) positionReceiverComponent = GetComponentInChildren<IPositionReceiver>() as Component;

            if (hitProviderComponent == null) hitProviderComponent = GetComponent<IHitProvider>() as Component;
            if (hitProviderComponent == null) hitProviderComponent = GetComponentInChildren<IHitProvider>() as Component;

            if (characterController == null) characterController = FindAnyObjectByType<NavCharacterController>();
        }

        private void Awake()
        {
            positionAction = new InputAction(type: InputActionType.Value, binding: "<Pointer>/position");
            clickAction = new InputAction(type: InputActionType.Button, binding: "<Pointer>/press");

            clickAction.performed += OnClick;
        }

        private void OnEnable()
        {
            positionAction.Enable();
            clickAction.Enable();
            InitializeAdapters(in positionReceiverComponent, in hitProviderComponent, out _positionReceiver, out _hitProvider);
        }

        private void OnDisable()
        {
            positionAction.Disable();
            clickAction.Disable();
        }

        private void InitializeAdapters(
            in Component positionSource, in Component hitSource,
            out IPositionReceiver positionReceiver, out IHitProvider hitProvider
        )
        {
            positionReceiver = positionSource.GetComponent<IPositionReceiver>();
            hitProvider = hitSource.GetComponent<IHitProvider>();
        }

        private void Update()
        {
            // Fail Loud: _positionReceiver must be assigned.
            _positionReceiver.Position = positionAction.ReadValue<Vector2>();
        }

        private void OnClick(InputAction.CallbackContext context)
        {
            // Fail Loud: _hitProvider and characterController must be assigned.
            characterController.MoveTo(_hitProvider.Hit.point);
        }
    }
}
