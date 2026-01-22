using UnityEngine;
using UnityEngine.AI;

namespace AV.Nav.Runtime
{
    /// <summary>
    /// Controls character navigation using Unity's NavMeshAgent system.
    /// Follows naming guidelines: descriptive names, no abbreviations, clear intent.
    /// </summary>
    [RequireComponent(typeof(NavMeshAgent))]
    [RequireComponent(typeof(Animator))]
    public class NavCharacterController : MonoBehaviour
    {
        [Tooltip("Reference to the NavMeshAgent component for pathfinding")]
        public NavMeshAgent agent;

        [Tooltip("Reference to the Animator component for character animation")]
        public Animator characterAnimator;

        [Tooltip("Current target position for navigation")]
        public Vector3 targetPosition;

        private void OnValidate()
        {
            if (agent == null) agent = GetComponent<NavMeshAgent>();
            if (characterAnimator == null) characterAnimator = GetComponent<Animator>();
        }

        private void OnEnable()
        {
            InitializeAgent(agent, characterAnimator);
        }

        /// <summary>
        /// Initializes the navigation agent with required components.
        /// </summary>
        private void InitializeAgent(NavMeshAgent navigationAgent, Animator animator)
        {
            // Initialization logic can be added here when needed
            // For now, components are auto-assigned via RequireComponent
        }

        /// <summary>
        /// Commands the character to move to the specified position.
        /// </summary>
        public void MoveTo(Vector3 destination)
        {
            targetPosition = destination;
            if (agent.isOnNavMesh)
            {
                agent.SetDestination(targetPosition);
            }
        }

        /// <summary>
        /// Updates animation parameters based on agent movement.
        /// Called every frame by Unity.
        /// </summary>
        private void Update()
        {
            UpdateAnimationParameters();
        }

        /// <summary>
        /// Synchronizes animation parameters with agent velocity.
        /// </summary>
        private void UpdateAnimationParameters()
        {
            if (characterAnimator == null) return;

            var velocity = agent.velocity;
            var isMoving = velocity.magnitude > 0.1f;

            // TODO: Set animation parameters based on movement
            // Example: characterAnimator.SetBool("IsMoving", isMoving);
            // Example: characterAnimator.SetFloat("Speed", velocity.magnitude);
        }
    }
}
