using UnityEngine;

public class Obstacle : MonoBehaviour
{
    [SerializeField] private int damage = 1;   // урон от этого препятствия

    private bool hasDamagedPlayer = false;    // уже нанесло урон или нет

    private void OnCollisionEnter(Collision collision)
    {
        // если уже били игрока — выходим
        if (hasDamagedPlayer)
            return;

        // интересует только Player
        if (!collision.gameObject.CompareTag("Player"))
            return;

        PlayerController player = collision.gameObject.GetComponent<PlayerController>();
        if (player != null)
        {
            player.TakeDamage(damage);
            hasDamagedPlayer = true;   // помечаем, что уже ударили

            // опционально: выключаем коллайдер, чтобы вообще больше не сталкиваться
            Collider col = GetComponent<Collider>();
            if (col != null)
            {
                // col.enabled = false;
            }
        }
    }
}
