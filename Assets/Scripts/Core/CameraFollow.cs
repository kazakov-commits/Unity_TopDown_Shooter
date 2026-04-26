using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    [SerializeField] private Transform target; // За кем следить (Игрок)
    [SerializeField] private Vector3 offset = new Vector3(0f, 15f, -10f); // Смещение
    [SerializeField] private float smoothSpeed = 5f; // Плавность полета

    private void LateUpdate()
    {
        // Если цель не назначена - ничего не делаем
        if (target == null) return;

        // Куда камера ДОЛЖНА прилететь
        Vector3 desiredPosition = target.position + offset;

        // Плавно летим из текущей точки в нужную (Vector3.Lerp)
        Vector3 smoothedPosition = Vector3.Lerp(transform.position, desiredPosition, smoothSpeed * Time.deltaTime);

        transform.position = smoothedPosition;
    }
}
