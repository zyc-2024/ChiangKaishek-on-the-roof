using DancingLineFanmade.Level;
using UnityEngine;

namespace DancingLineFanmade.Auto
{
    [DisallowMultipleComponent]
    public class AutoPlay : MonoBehaviour
    {
        [SerializeField] private float triggerDistance = 0.3f;
        [SerializeField] private bool useHorizontalDistance = true;

        private Transform playerTransform;
        private Transform selfTransform;
        private bool triggered = false;

        private void Start()
        {
            selfTransform = transform;
            playerTransform = Player.Instance?.transform;
            if (playerTransform == null)
            {
                Debug.LogError("AutoPlay: Player.Instance is null!");
                enabled = false;
                return;
            }
            
            transform.localScale = new Vector3(1.0f, 3f, 10f);
            transform.localEulerAngles = new Vector3(0f, -45f, 0f);
        }

        private void OnTriggerStay(Collider other)
        {
            if (!enabled || triggered) return;
            if (!other.CompareTag("Player")) return;
            
            float distance;
            if (useHorizontalDistance)
            {
                Vector3 horizontalOffset = selfTransform.position - playerTransform.position;
                horizontalOffset.y = 0;
                distance = horizontalOffset.magnitude;
            }
            else
            {
                distance = Vector3.Distance(selfTransform.position, playerTransform.position);
            }
            
            if (distance <= triggerDistance)
            {
                triggered = true;
                Player.Instance?.Turn();
            }
        }
        
        public void ResetTrigger() => triggered = false;
        
        private void OnDrawGizmosSelected()
        {
            if (!Application.isPlaying) return;
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(transform.position, triggerDistance);
        }
    }
}