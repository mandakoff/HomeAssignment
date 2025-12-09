using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    [SerializeField] private Transform target; // за кем следим (Player)
    [SerializeField] private Vector3 offset = new Vector3(0f, 4f, -10f);

    private void LateUpdate()
    {
        if (target == null) return;

        // позиция камеры = позиция игрока + смещение
        transform.position = target.position + offset;

        // смотрим на игрока (можно отключить, если не нужно)
        transform.LookAt(target);
    }
}
