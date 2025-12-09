using UnityEngine;

public class DestroyBehindPlayer : MonoBehaviour
{
    [SerializeField] private Transform player;     // тоже можно не заполнять
    [SerializeField] private float distanceBehind = 20f;

    private void Start()
    {
        if (player == null)
        {
            GameObject p = GameObject.FindGameObjectWithTag("Player");
            if (p != null)
            {
                player = p.transform;
            }
            else
            {
                Debug.LogError("DestroyBehindPlayer: не найден объект с тегом Player");
            }
        }
    }

    private void Update()
    {
        if (player == null) return;

        if (player.position.z - transform.position.z > distanceBehind)
        {
            Destroy(gameObject);
        }
    }
}
