
using UnityEngine;

public class PlayerInteractor : MonoBehaviour
{
    [Header("Interaction Settings")]
    [SerializeField] private float interactionRadius = 1.5f;
    [SerializeField] private LayerMask interactableLayers = ~0;

    private Interactable currentInteractable;
    private InteractionTestActions interactionActions;

    void Update()
    {
        FindNearestInteractable();

        if (currentInteractable != null && Input.GetKeyDown(KeyCode.E))
        {
            currentInteractable.Interact();
        }
    }

    void FindNearestInteractable()
    {
        Collider2D[] nearbyObjects = Physics2D.OverlapCircleAll(
            transform.position,
            interactionRadius,
            interactableLayers
        );

        currentInteractable = null;
        float closestDistance = float.MaxValue;

        foreach (Collider2D nearbyObject in nearbyObjects)
        {
            Interactable interactable =
                nearbyObject.GetComponentInParent<Interactable>();

            if (interactable == null || !interactable.CanInteract)
                continue;

            float distance = interactable.DistanceFrom(transform);

            if (distance < closestDistance)
            {
                closestDistance = distance;
                currentInteractable = interactable;
            }
        }
    }

    void OnGUI()
    {
       
        if (currentInteractable == null) return;

        GUIStyle style = new GUIStyle(GUI.skin.label);
        style.fontSize = 22;
        style.alignment = TextAnchor.MiddleCenter;
        style.normal.textColor = Color.white;

        GUI.Label(
            new Rect(0, Screen.height - 100, Screen.width, 40),
            currentInteractable.InteractionPrompt,
            style
        );
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, interactionRadius);
    }
    void Awake()
{
    interactionActions = GetComponent<InteractionTestActions>();
}
}
