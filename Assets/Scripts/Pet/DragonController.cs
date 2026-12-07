
using UnityEngine;

namespace DragonPet.Pet
{
    [RequireComponent(typeof(Collider))]
    public class DragonController : MonoBehaviour
    {
        [Header("Movement")]
        [SerializeField] private float moveSpeed = 0.7f;
        [SerializeField] private float rotationSpeed = 180f;
        [SerializeField] private float stopDistance = 0.08f;

        [Header("References")]
        [SerializeField] private Animator animator;
        [SerializeField] private Transform visualRoot;

        private Vector3 destination;
        private bool moving;
        private bool sleeping;

        private static readonly int SpeedHash =
            Animator.StringToHash("Speed");

        private static readonly int WalkingHash =
            Animator.StringToHash("IsWalking");

        private static readonly int SleepingHash =
            Animator.StringToHash("IsSleeping");

        private void Awake()
        {
            destination = transform.position;
        }

        private void Update()
        {
            if (moving && !sleeping)
                MoveToDestination();
        }

        public void SetDestination(Vector3 point)
        {
            if (sleeping)
                WakeUp();

            destination = point;
            moving = true;
        }

        private void MoveToDestination()
        {
            Vector3 direction = destination - transform.position;
            direction.y = 0f;

            if (direction.magnitude <= stopDistance)
            {
                moving = false;
                SetWalkingAnimation(false);
                return;
            }

            Quaternion targetRotation =
                Quaternion.LookRotation(direction.normalized);

            transform.rotation = Quaternion.RotateTowards(
                transform.rotation,
                targetRotation,
                rotationSpeed * Time.deltaTime
            );

            transform.position = Vector3.MoveTowards(
                transform.position,
                destination,
                moveSpeed * Time.deltaTime
            );

            SetWalkingAnimation(true);
        }

        private void SetWalkingAnimation(bool value)
        {
            if (animator == null)
                return;

            animator.SetBool(WalkingHash, value);
            animator.SetFloat(
                SpeedHash,
                value ? moveSpeed : 0f
            );
        }

        public void Sleep()
        {
            moving = false;
            sleeping = true;

            if (animator != null)
                animator.SetBool(SleepingHash, true);
        }

        public void WakeUp()
        {
            sleeping = false;

            if (animator != null)
                animator.SetBool(SleepingHash, false);
        }

        public void PlayAnimation(string animationName)
        {
            if (animator == null)
                return;

            animator.SetTrigger(animationName);
        }

        public void FaceCamera(Transform cameraTransform)
        {
            if (cameraTransform == null)
                return;

            Vector3 direction =
                cameraTransform.position - transform.position;

            direction.y = 0;

            if (direction.sqrMagnitude > 0.001f)
            {
                transform.rotation = Quaternion.LookRotation(
                    direction.normalized
                );
            }
        }

        public bool IsSleeping => sleeping;
        public bool IsMoving => moving;
    }
}
