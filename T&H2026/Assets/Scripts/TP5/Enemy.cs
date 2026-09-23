using UnityEngine;

public class EnemyChase : MonoBehaviour
{
    [SerializeField] private Transform player;
    [SerializeField] private float detectionDistance = 10f;
    [SerializeField] private float speed = 5f;

    private void FixedUpdate()
    {
        if (player == null)
            return;

        float distance = Vector3.Distance(transform.position, player.position);

        if (distance <= detectionDistance)
        {
            Vector3 direction = (player.position - transform.position).normalized;

            GetComponent<Rigidbody>().MovePosition(
                transform.position + direction * speed * Time.fixedDeltaTime
            );
        }
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;

        Gizmos.DrawWireSphere(
            transform.position,
            detectionDistance
        );
    }
}