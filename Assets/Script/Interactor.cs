using UnityEngine;
using UnityEngine.InputSystem;

public class Interactor : MonoBehaviour
{
    public Transform interactorSource;
    public float interactRange = 3f;
    public InputActionReference interactAction;

    private void OnEnable()
    {
        interactAction.action.performed += OnInteract;
        interactAction.action.Enable();
    }

    private void OnDisable()
    {
        interactAction.action.performed -= OnInteract;
        interactAction.action.Disable();
    }

    private void OnInteract(InputAction.CallbackContext context)
    {
        if (interactorSource == null) return;

        Ray ray = new Ray(interactorSource.position, interactorSource.forward);

        if (Physics.Raycast(ray, out RaycastHit hit, interactRange))
        {
            if (hit.collider.TryGetComponent<IInteractable>(out var interactable))
            {
                MonoBehaviour mb = interactable as MonoBehaviour;

                if (mb != null && mb.enabled)
                {
                    interactable.Interact();
                }
            }
        }
    }
}