using UnityEngine;
using UnityEngine.AI;
using UnityEngine.EventSystems;
public class Movement : MonoBehaviour
{
    private NavMeshAgent agent;
    private Camera mainCamera;
    [SerializeField] private Animator animator;
    [SerializeField] private SpriteRenderer spriteRenderer;

    [Header("Perspectiva y Escala ")]

    public float limitYBack = 1.5f;
    public float limitYFront = -3.5f;
    [Tooltip("Escala al fondo ")]
    public float scaleBack = 0.6f;
    [Tooltip("Escala al frente ")]
    public float scaleFront = 1.2f;

    private const string WALKING_CONST = "isWalking";

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        mainCamera = Camera.main;
        agent.updateRotation = false;
        agent.updateUpAxis = false;
    }

    void Update()
    {

        if (Input.GetMouseButtonDown(0))
        {
            ClicToScreen();
        }

        bool isWalking = agent.velocity.sqrMagnitude > 0.05f && agent.remainingDistance > agent.stoppingDistance;


        if (isWalking)
        {
            if (agent.velocity.x > 0.1f)
            {
                spriteRenderer.flipX = false; // Derecha
            }
            else if (agent.velocity.x < -0.1f)
            {
                spriteRenderer.flipX = true;  // Izquierda
            }
        }

        if (animator != null)
        {
            animator.SetBool(WALKING_CONST, isWalking);
        }

        FixScale();
    }

    void ClicToScreen()
    {
        if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject())
        {
            return;
        }

        Vector3 positionMouse = mainCamera.ScreenToWorldPoint(Input.mousePosition);
        positionMouse.z = 0f;

        NavMeshHit hit;
        if (NavMesh.SamplePosition(positionMouse, out hit, 2.0f, NavMesh.AllAreas))
        {
            agent.SetDestination(hit.position);
        }
    }

    void FixScale()
    {
        float t = Mathf.InverseLerp(limitYFront, limitYBack, transform.position.y);
        float scale = Mathf.Lerp(scaleFront, scaleBack, t);
        transform.localScale = new Vector3(scale, scale, 1f);
    }
}
