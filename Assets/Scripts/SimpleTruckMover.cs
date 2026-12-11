using UnityEngine;

public class SimpleTruckMover : MonoBehaviour
{
    public Transform[] waypoints; // Список точек маршрута
    public float speed = 4f;      // Скорость машины
    public float pauseAtStop = 1f;// Пауза на разгрузку (1 секунда)

    private int currentIndex = 0;
    private float waitTimer = 0f;

    void Update()
    {
        if (waypoints == null || waypoints.Length == 0) return;

        // Если машина сейчас "разгружается" — ждём и никуда не едем
        if (waitTimer > 0f)
        {
            waitTimer -= Time.deltaTime;
            return;
        }

        Transform target = waypoints[currentIndex];
        if (target == null) return;

        // Берём координаты цели на уровне земли
        Vector3 targetPos = new Vector3(target.position.x, transform.position.y, target.position.z);

        // Плавно поворачиваем нос фургона в сторону, куда едем
        Vector3 direction = targetPos - transform.position;
        if (direction.sqrMagnitude > 0.001f)
        {
            Quaternion targetRotation = Quaternion.LookRotation(direction);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, Time.deltaTime * 8f);
        }

        // Двигаем фургон к цели
        transform.position = Vector3.MoveTowards(transform.position, targetPos, speed * Time.deltaTime);

        // Если доехали до точки — ждём 1 секунду и переключаемся на следующую точку
        if (Vector3.Distance(transform.position, targetPos) < 0.1f)
        {
            waitTimer = pauseAtStop;
            currentIndex = (currentIndex + 1) % waypoints.Length;
        }
    }
}