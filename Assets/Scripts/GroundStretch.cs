using UnityEngine;

public class GroundStretch : MonoBehaviour
{
    [SerializeField] Transform player;
    [SerializeField] float frontOffset = 50f; // сколько пола должно быть впереди игрока
    [SerializeField] float backOffset = 10f;  // сколько пола оставлять позади

    private float halfLength;

    private void Start()
    {
        // начальная половина длины
        halfLength = transform.localScale.z * 0.5f;
    }

    private void Update()
    {
        if (player == null) return;

        Vector3 pos = transform.position;
        Vector3 scale = transform.localScale;

        // расстояние от центра поля до игрока по Z
        float dist = player.position.z - pos.z;

        //
        // Если игрок слишком близко к переднему краю — удлиняем пол вперед
        //
        if (dist > scale.z * 0.5f - frontOffset)
        {
            scale.z += 1f; // или Time.deltaTime * speed для плавности
        }

        //
        // Если игрок слишком далеко от заднего края — укорачиваем сзади
        //
        if (dist < -scale.z * 0.5f + backOffset)
        {
            scale.z -= 1f;
            pos.z += 0.5f; // сдвигаем центр вперед, чтобы задний край уходил
        }

        transform.localScale = scale;
        transform.position = pos;
    }
}
