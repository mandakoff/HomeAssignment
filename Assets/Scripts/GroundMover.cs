using UnityEngine;

public class GroundMover : MonoBehaviour
{
    [SerializeField] private Transform player;
    [SerializeField] private float length = 100f; // длина пола (по Z)
    [SerializeField] private float offset = 50f;  // когда игрок пройдет половину длины

    private void Update()
    {
        if (player == null) return;

        // если игрок уехал дальше середины пола
        if (player.position.z > transform.position.z + offset)
        {
            // переносим пол вперед
            transform.position += new Vector3(0f, 0f, length);
        }
    }
}
