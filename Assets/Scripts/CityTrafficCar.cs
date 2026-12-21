using UnityEngine;

public class CityTrafficCar : MonoBehaviour
{
    [Header("Точки маршрута")]
    public Transform[] points;


    public bool loopRoute = false;

    [Header("Движение")]
    public float speed = 2f;
    public float turnSpeed = 180f;
    public float modelYawOffset = 0f;

    private int targetIndex;
    private int direction = 1;

    void Start()
    {
        if (points == null || points.Length < 2)
        {
            Debug.LogWarning(
                $"{name}: для городской машины нужно минимум 2 точки.",
                this
            );

            enabled = false;
            return;
        }

        for (int i = 0; i < points.Length; i++)
        {
            if (points[i] == null)
            {
                Debug.LogWarning(
                    $"{name}: не назначена точка Element {i}.",
                    this
                );

                enabled = false;
                return;
            }
        }


        if (speed <= 0f || turnSpeed <= 0f)
        {
            Debug.LogWarning(
                $"{name}: Speed и Turn Speed должны быть больше нуля.",
                this
            );

            enabled = false;
            return;
        }

        //проверка пока работает 
        bool hasDifferentPoint = false;
        Vector3 firstPoint = points[0].position;

        for (int i = 1; i < points.Length; i++)
        {
            Vector3 difference = points[i].position - firstPoint;
            difference.y = 0f;

            if (difference.sqrMagnitude > 0.001f)
            {
                hasDifferentPoint = true;
                break;
            }
        }

        if (!hasDifferentPoint)
        {
            Debug.LogWarning(
                $"{name}: точки маршрута стоят в одном месте.",
                this
            );

            enabled = false;
            return;
        }

        // запуск 
        // 
        transform.position = new Vector3(
            firstPoint.x,
            transform.position.y,
            firstPoint.z
        );

        targetIndex = 1;
    }

    void Update()
    {

        float dt = GameHUD.SimDeltaTime;

        if (dt <= 0f)
        {
            return;
        }

        Vector3 target = points[targetIndex].position;
        target.y = transform.position.y;

        Vector3 toTarget = target - transform.position;

        // Достигли точки — выбираем следующую
        if (toTarget.sqrMagnitude <= 0.0001f)
        {
            transform.position = target;
            ChooseNextPoint();
            return;
        }

        Quaternion targetRotation =
            Quaternion.LookRotation(toTarget, Vector3.up) *
            Quaternion.Euler(0f, modelYawOffset, 0f);

        transform.rotation = Quaternion.RotateTowards(
            transform.rotation,
            targetRotation,
            turnSpeed * dt
        );

        // Сначала поворачиваемся, затем едем
        if (Quaternion.Angle(transform.rotation, targetRotation) <= 1f)
        {
            transform.position = Vector3.MoveTowards(
                transform.position,
                target,
                speed * dt
            );
        }
    }

    private void ChooseNextPoint()
    {
        // Движение по кругу
        if (loopRoute)
        {
            targetIndex = (targetIndex + 1) % points.Length;
            return;
        }

        // Движение туда-обратно
        if (targetIndex == points.Length - 1)
        {
            direction = -1;
        }
        else if (targetIndex == 0)
        {
            direction = 1;
        }

        targetIndex += direction;
    }

    // маршрут рисуем тут стащили так как не понял надо прикнуть 
    void OnDrawGizmos()
    {
        if (points == null)
        {
            return;
        }

        Gizmos.color = Color.cyan;

        for (int i = 0; i < points.Length; i++)
        {
            if (points[i] == null)
            {
                continue;
            }

            Gizmos.DrawSphere(points[i].position, 0.2f);

            if (i > 0 && points[i - 1] != null)
            {
                Gizmos.DrawLine(
                    points[i - 1].position,
                    points[i].position
                );
            }
        }

        if (loopRoute &&
            points.Length > 2 &&
            points[0] != null &&
            points[points.Length - 1] != null)
        {
            Gizmos.DrawLine(
                points[points.Length - 1].position,
                points[0].position
            );
        }
    }
}