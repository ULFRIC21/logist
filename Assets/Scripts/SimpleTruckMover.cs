using System.Collections;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

public class SimpleTruckMover : MonoBehaviour
{
    public Transform[] waypoints;
    public float speed = 4f;
    public float pauseAtStop = 1.5f;

    [Header("Заказы")]
    public OrdersUI ordersUI;

    [Header("Выезд с парковки")]
    public bool useParkingExit = false;
    public Transform[] parkingExitPoints;

    [Header("Третий магазин")]
    public Transform store3Point;

    private Vector3 homePosition;
    private Quaternion homeRotation;

    private bool isDriving = false;
    public bool IsDriving => isDriving;

    // Заказы, которые игрок выбрал для этого фургона.
    private readonly List<int> draftOrderIds = new List<int>();

    private void Start()
    {
        // первый фургон начиает другие на склааде 
        if (!useParkingExit &&
            waypoints != null &&
            waypoints.Length > 0 &&
            waypoints[0] != null)
        {
            Vector3 start = waypoints[0].position;

            transform.position = new Vector3(
                start.x,
                transform.position.y,
                start.z
            );
        }

        homePosition = transform.position;
        homeRotation = transform.rotation;
    }

    // на старых кнопках были 
    public void SelectStore1()
    {
        SelectOrder(1);
    }

    public void SelectStore2()
    {
        SelectOrder(4);
    }

    public void SelectOrder(int orderId)
    {
        if (isDriving)
        {
            SetStatus("Фургон в пути. Дождись возвращения.");
            return;
        }

        if (ordersUI == null)
        {
            SetStatus("У фургона не подключён Orders UI.");
            return;
        }

        // Повторное нажатие убирает заказ из плана.
        if (draftOrderIds.Contains(orderId))
        {
            draftOrderIds.Remove(orderId);
            ShowDraft();
            return;
        }

        Order newOrder = ordersUI.GetOrder(orderId);

        if (newOrder == null)
        {
            SetStatus($"Заказ #{orderId} не найден.");
            return;
        }

        if (newOrder.status != "Ожидает")
        {
            SetStatus(
                $"Заказ #{orderId} недоступен: {newOrder.status}."
            );

            return;
        }

        if (GetStoreNumber(newOrder.storeName) == 0)
        {
            SetStatus(
                $"Магазин {newOrder.storeName} пока не подключён."
            );

            return;
        }

        if (!TryReadDraft(out List<Order> proposedOrders))
        {
            return;
        }

        proposedOrders.Add(newOrder);

        // Не добавляем заказ, если груз стал недопустимым.
        if (!ValidateLoad(proposedOrders))
        {
            return;
        }

        draftOrderIds.Add(orderId);
        ShowDraft();
    }

    public void LaunchRoute()
    {
        if (isDriving)
        {
            SetStatus("Фургон уже в пути!");
            return;
        }

        if (ordersUI == null)
        {
            SetStatus("У фургона не подключён Orders UI.");
            return;
        }

        if (draftOrderIds.Count == 0)
        {
            SetStatus("Сначала выбери хотя бы один заказ.");
            return;
        }

        // Перед отправкой ещё раз проверяем, не забрал ли
        // выбранный заказ другой фургон.
        if (!TryReadDraft(out List<Order> orders))
        {
            return;
        }

        if (!ValidateLoad(orders))
        {
            return;
        }

        if (!ValidateRoute(orders))
        {
            return;
        }

        List<Order> startedOrders = new List<Order>();

        foreach (Order order in orders)
        {
            if (!ordersUI.StartOrder(order.id))
            {
                // На случай непредвиденной ошибки возвращаем
                // уже отмеченные заказы в состояние ожидания.
                foreach (Order started in startedOrders)
                {
                    if (started.status == "В пути")
                    {
                        started.status = "Ожидает";
                    }
                }

                draftOrderIds.Clear();

                SetStatus(
                    "Один из заказов стал недоступен. " +
                    "Выбери груз заново."
                );

                return;
            }

            startedOrders.Add(order);
        }

        draftOrderIds.Clear();

        StartCoroutine(DriveOnce(orders));
    }

    private bool TryReadDraft(out List<Order> orders)
    {
        orders = new List<Order>();

        for (int i = 0; i < draftOrderIds.Count; i++)
        {
            int orderId = draftOrderIds[i];
            Order order = ordersUI.GetOrder(orderId);

            if (order == null || order.status != "Ожидает")
            {
                draftOrderIds.Clear();

                SetStatus(
                    $"Заказ #{orderId} уже недоступен. " +
                    "Выбери груз заново."
                );

                return false;
            }

            orders.Add(order);
        }

        return true;
    }

    private bool ValidateLoad(List<Order> orders)
    {
        int totalBoxes = 0;
        bool hasFood = false;
        bool hasCleaning = false;

        foreach (Order order in orders)
        {
            if (order.boxes <= 0)
            {
                SetStatus(
                    $"У заказа #{order.id} неправильное количество коробок."
                );

                return false;
            }

            totalBoxes += order.boxes;

            if (order.goods == GoodsType.Food)
            {
                hasFood = true;
            }

            if (order.goods == GoodsType.Cleaning)
            {
                hasCleaning = true;
            }
        }

        if (totalBoxes > 120)
        {
            SetStatus(
                $"Груз не помещается: {totalBoxes}/120 коробок. " +
                "Заказ не добавлен."
            );

            return false;
        }

        if (hasFood && hasCleaning)
        {
            SetStatus(
                "Нельзя везти продовольствие П и моющие средства М вместе."
            );

            return false;
        }

        return true;
    }

    private void ShowDraft()
    {
        if (draftOrderIds.Count == 0)
        {
            SetStatus("В фургоне нет заказов. Выбери заказ.");
            return;
        }

        StringBuilder text = new StringBuilder();
        text.Append("Груз: ");

        int totalBoxes = 0;

        for (int i = 0; i < draftOrderIds.Count; i++)
        {
            if (i > 0)
            {
                text.Append(", ");
            }

            int orderId = draftOrderIds[i];
            text.Append("#");
            text.Append(orderId);

            Order order = ordersUI.GetOrder(orderId);

            if (order != null)
            {
                totalBoxes += order.boxes;
            }
        }

        text.Append($" | {totalBoxes}/120 коробок");

        SetStatus(text.ToString());
    }

    private int GetStoreNumber(string storeName)
    {
        switch (storeName)
        {
            case "Store_1":
                return 1;

            case "Store_2":
                return 2;

            case "Store_3":
                return 3;

            default:
                return 0;
        }
    }

    private Transform GetStorePoint(int storeNumber)
    {
        switch (storeNumber)
        {
            case 1:
                return waypoints[2];

            case 2:
                return waypoints[3];

            case 3:
                return store3Point;

            default:
                return null;
        }
    }

    private bool ValidateRoute(List<Order> orders)
    {
        if (speed <= 0f)
        {
            SetStatus("У фургона Speed должен быть больше нуля.");
            return false;
        }

        if (waypoints == null || waypoints.Length != 5)
        {
            SetStatus("У фургона должно быть 5 основных точек.");
            return false;
        }

        for (int i = 0; i < waypoints.Length; i++)
        {
            if (waypoints[i] == null)
            {
                SetStatus($"Не заполнен Waypoints Element {i}.");
                return false;
            }
        }

        Vector3 previous = transform.position;

        if (useParkingExit)
        {
            if (parkingExitPoints == null ||
                parkingExitPoints.Length == 0)
            {
                SetStatus("Не заполнены точки выезда с парковки.");
                return false;
            }

            for (int i = 0; i < parkingExitPoints.Length; i++)
            {
                Transform point = parkingExitPoints[i];

                if (point == null)
                {
                    SetStatus(
                        $"Не заполнен Parking Exit Points Element {i}."
                    );

                    return false;
                }

                if (!CheckStraight(
                    previous,
                    point.position,
                    $"выезд, точка {i + 1}"
                ))
                {
                    return false;
                }

                previous = point.position;
            }
        }

        if (!CheckStraight(
            previous,
            waypoints[1].position,
            "путь к перекрёстку"
        ))
        {
            return false;
        }

        // Проверяем дорогу до каждого магазина в плане.
        foreach (Order order in orders)
        {
            int storeNumber = GetStoreNumber(order.storeName);
            Transform storePoint = GetStorePoint(storeNumber);

            if (storePoint == null)
            {
                SetStatus(
                    $"У фургона не подключена точка магазина {storeNumber}."
                );

                return false;
            }

            if (!CheckStraight(
                waypoints[1].position,
                storePoint.position,
                $"путь к магазину {storeNumber}"
            ))
            {
                return false;
            }

            if (!CheckStraight(
                storePoint.position,
                waypoints[4].position,
                $"возврат от магазина {storeNumber}"
            ))
            {
                return false;
            }
        }

        if (useParkingExit)
        {
            Transform lastExit =
                parkingExitPoints[parkingExitPoints.Length - 1];

            if (!CheckStraight(
                waypoints[4].position,
                lastExit.position,
                "возврат к парковке"
            ))
            {
                return false;
            }

            if (!CheckStraight(
                parkingExitPoints[0].position,
                homePosition,
                "заезд на место"
            ))
            {
                return false;
            }
        }
        else
        {
            if (!CheckStraight(
                waypoints[4].position,
                waypoints[0].position,
                "возврат на склад"
            ))
            {
                return false;
            }
        }

        return true;
    }

    private bool CheckStraight(
        Vector3 start,
        Vector3 end,
        string sectionName
    )
    {
        float differenceX = Mathf.Abs(start.x - end.x);
        float differenceZ = Mathf.Abs(start.z - end.z);

        if (differenceX <= 0.05f || differenceZ <= 0.05f)
        {
            return true;
        }

        SetStatus(
            $"Диагональный участок: {sectionName}. Проверь точки."
        );

        Debug.LogWarning(
            $"{name}: диагональный участок — {sectionName}.",
            this
        );

        return false;
    }

    private IEnumerator DriveOnce(List<Order> orders)
    {
        isDriving = true;

        SetStatus(
            $"Фургон выехал. Заказов в рейсе: {orders.Count}."
        );

        // Выезд со своего парковочного места.
        if (useParkingExit)
        {
            for (int i = 0; i < parkingExitPoints.Length; i++)
            {
                yield return MoveToPosition(
                    parkingExitPoints[i].position
                );
            }
        }

        yield return MoveToPosition(waypoints[1].position);

        HashSet<int> visitedStores = new HashSet<int>();
        bool allDelivered = true;

        // порядок дейстий. тоесть на какой магазаин нажался 
        foreach (Order order in orders)
        {
            int storeNumber = GetStoreNumber(order.storeName);

            // Если магазин уже посетили, второй раз туда не едем.
            if (!visitedStores.Add(storeNumber))
            {
                continue;
            }

            Transform storePoint = GetStorePoint(storeNumber);

            yield return MoveToPosition(storePoint.position);

            SetStatus($"Разгрузка у магазина {storeNumber}...");
            SetStatus($"Разгрузка у магазина {storeNumber}...");

                // время по тз 15 минут
                float unloadMinutes = 15f;

                foreach (Order item in orders)
                {
                    if (GetStoreNumber(item.storeName) == storeNumber)
                    {
                        unloadMinutes += item.boxes * 0.5f;
                    }
                }

                float unloadTimer = 0f;

                while (unloadTimer < unloadMinutes)
                {
                    // Одна секунда симуляции = 2 игровые минуты.
                    unloadTimer += GameHUD.SimDeltaTime * 2f;
                    yield return null;
}

            // Разгружаем все заказы для этого магазина.
            foreach (Order item in orders)
            {
                if (GetStoreNumber(item.storeName) != storeNumber)
                {
                    continue;
                }

                if (!ordersUI.CompleteOrder(item.id, storeNumber))
                {
                    allDelivered = false;

                    Debug.LogWarning(
                        $"Не удалось отметить заказ #{item.id}.",
                        this
                    );
                }
            }

            SetStatus(
                $"Магазин {storeNumber}: разгрузка окончена."
            );

            // запомнить бы 
            yield return MoveToPosition(waypoints[4].position);
        }

        SetStatus("Фургон возвращается на склад.");

        if (useParkingExit)
        {
            for (int i = parkingExitPoints.Length - 1; i >= 0; i--)
            {
                yield return MoveToPosition(
                    parkingExitPoints[i].position
                );
            }

            // не забыть бы на другие поставить, то задний ход грузовиков 
            yield return MoveToPosition(homePosition, true);
            yield return RotateToHome();
        }
        else
        {
            yield return MoveToPosition(waypoints[0].position);
        }

        isDriving = false;

        if (GameHUD.Instance != null)
        {
            GameHUD.Instance.AddCompletedTrip();
        }

        if (allDelivered)
        {
            SetStatus("Фургон вернулся. Можно выбрать новые заказы.");
        }
        else
        {
            SetStatus(
                "Фургон вернулся. Не все заказы отмечены — проверь Console."
            );
        }
    }

    private IEnumerator MoveToPosition(
        Vector3 point,
        bool reverse = false
    )
    {
        Vector3 destination = new Vector3(
            point.x,
            transform.position.y,
            point.z
        );

        while (Vector3.Distance(transform.position, destination) > 0.01f)
        {
            float dt = GameHUD.SimDeltaTime;

            if (dt > 0f)
            {
                Vector3 direction = destination - transform.position;

                if (direction.sqrMagnitude > 0.0001f)
                {
                    Vector3 facingDirection =
                        reverse ? -direction : direction;

                    Quaternion targetRotation =
                        Quaternion.LookRotation(facingDirection);

                    transform.rotation = Quaternion.Slerp(
                        transform.rotation,
                        targetRotation,
                        dt * 10f
                    );
                }

                transform.position = Vector3.MoveTowards(
                    transform.position,
                    destination,
                    speed * dt
                );
            }

            yield return null;
        }

        transform.position = destination;
    }

    private IEnumerator RotateToHome()
    {
        while (Quaternion.Angle(transform.rotation, homeRotation) > 0.1f)
        {
            float dt = GameHUD.SimDeltaTime;

            if (dt > 0f)
            {
                transform.rotation = Quaternion.RotateTowards(
                    transform.rotation,
                    homeRotation,
                    180f * dt
                );
            }

            yield return null;
        }

        transform.rotation = homeRotation;
    }

    private void SetStatus(string message)
    {
        if (GameHUD.Instance != null)
        {
            GameHUD.Instance.SetStatus(message);
        }
    }

    private void OnDrawGizmosSelected()
    {
        if (!useParkingExit || parkingExitPoints == null)
        {
            return;
        }

        Gizmos.color = Color.cyan;

        Vector3 offset = Vector3.up * 0.2f;
        Vector3 previous = transform.position + offset;

        for (int i = 0; i < parkingExitPoints.Length; i++)
        {
            if (parkingExitPoints[i] == null)
            {
                return;
            }

            Vector3 current = parkingExitPoints[i].position + offset;

            Gizmos.DrawSphere(current, 0.12f);
            Gizmos.DrawLine(previous, current);

            previous = current;
        }

        if (waypoints != null &&
            waypoints.Length > 1 &&
            waypoints[1] != null)
        {
            Gizmos.DrawLine(
                previous,
                waypoints[1].position + offset
            );
        }
    }
}