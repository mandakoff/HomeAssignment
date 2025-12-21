using UnityEngine;

public class Bonus : MonoBehaviour
{
    public enum BonusType
    {
        Heal,
        SpeedBoost,
        Invulnerability
    }

    [SerializeField] private BonusType type = BonusType.Heal;

    [Header("Heal")]
    [SerializeField] private int healAmount = 1;

    [Header("Speed Boost")]
    [SerializeField] private float speedMultiplier = 2f;
    [SerializeField] private float speedDuration = 3f;

    [Header("Invulnerability")]
    [SerializeField] private float invulnerabilityDuration = 3f;

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player"))
            return;

        PlayerController player = other.GetComponent<PlayerController>();
        if (player == null)
            return;

        switch (type)
        {
            case BonusType.Heal:
                player.Heal(healAmount);
                break;

            case BonusType.SpeedBoost:
                player.ApplySpeedBonus(speedMultiplier, speedDuration);
                break;

            case BonusType.Invulnerability:
                player.ApplyInvulnerability(invulnerabilityDuration);
                break;
        }

        player.PlayBonusPickupFlash();
        Destroy(gameObject); // уничтожаем бонус после подбора
    }
}
