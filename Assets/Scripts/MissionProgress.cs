using System.Collections.Generic;
using TMPro;
using UnityEngine;

[RequireComponent(typeof(OrdersUI))]
public class MissionProgress : MonoBehaviour
{
    [Header("Перетащи объекты из Hierarchy")]
    public FleetDispatcher fleetManager;
    public TMP_Text missionText;

    private OrdersUI ordersUI;

private int TotalOrders => MissionPicker.OrderCount;

    // Номер заказа → игровое время его доставки в минутах.
    private readonly Dictionary<int, int> deliveryTimes =
        new Dictionary<int, int>();

    private void Awake()
    {
        ordersUI = GetComponent<OrdersUI>();
    }

    // Вызывается, когда заказ действительно разгружен.
    public void RecordDelivery(Order order)
    {
        if (order == null || deliveryTimes.ContainsKey(order.id))
        {
            return;
        }

        if (GameHUD.Instance == null)
        {
            Debug.LogWarning(
                $"Не удалось записать время доставки заказа #{order.id}: " +
                "GameHUD не найден.",
                this
            );

            return;
        }

        int deliveryMinute =
            Mathf.FloorToInt(GameHUD.Instance.GameMinutes);

        deliveryTimes.Add(order.id, deliveryMinute);
    }

    private void Update()
    {
        if (missionText == null)
        {
            return;
        }

        if (ordersUI == null)
        {
            SetText("Ошибка: не найден Orders UI.");
            return;
        }

        if (fleetManager == null)
        {
            SetText("Ошибка: не подключён Fleet Manager.");
            return;
        }

        int delivered = 0;
        int onTime = 0;
        int late = 0;
        int uncheckedOrders = 0;

        for (int id = 1; id <= TotalOrders; id++)
        {
            Order order = ordersUI.GetOrder(id);

            if (order == null)
            {
                SetText($"Не найден заказ #{id}.");
                return;
            }

            if (order.status != "Доставлен")
            {
                continue;
            }

            delivered++;

            if (!deliveryTimes.TryGetValue(id, out int deliveryMinute) ||
                !TryParseDeadline(order.dueTime, out int deadlineMinute))
            {
                uncheckedOrders++;
                continue;
            }

            if (deliveryMinute <= deadlineMinute)
            {
                onTime++;
            }
            else
            {
                late++;
            }
        }

        string counts =
            $"Доставлено: {delivered}/{TotalOrders}\n" +
            $"В срок: {onTime} | Поздно: {late}";

        if (uncheckedOrders > 0)
        {
            counts += $"\nНе проверено: {uncheckedOrders}";
        }

        if (delivered < TotalOrders)
        {
            SetText("ДЕМО-МИССИЯ\n" + counts);
            return;
        }

        if (fleetManager.trucks == null ||
            fleetManager.trucks.Length == 0)
        {
            SetText("Не подключены фургоны к Fleet Manager.");
            return;
        }

        foreach (SimpleTruckMover truck in fleetManager.trucks)
        {
            if (truck == null)
            {
                SetText("У Fleet Manager не заполнен фургон.");
                return;
            }

            if (truck.IsDriving)
            {
                SetText("ОЖИДАЕМ ФУРГОНЫ\n" + counts);
                return;
            }
        }

        if (uncheckedOrders > 0)
        {
            SetText("ИТОГ НЕ ОПРЕДЕЛЁН\n" + counts);
        }
        else if (late > 0)
        {
            SetText("ПОПРОБУЙ УЛУЧШИТЬ ПЛАН\n" + counts);
        }
        else
        {
            SetText("ДЕМО ПРОЙДЕНО!\n" + counts);
        }
    }

    private bool TryParseDeadline(string text, out int totalMinutes)
    {
        totalMinutes = 0;

        if (string.IsNullOrWhiteSpace(text))
        {
            return false;
        }

        string[] parts = text.Trim().Split(':');

        if (parts.Length != 2 ||
            !int.TryParse(parts[0], out int hours) ||
            !int.TryParse(parts[1], out int minutes))
        {
            return false;
        }

        if (hours < 0 || hours > 23 ||
            minutes < 0 || minutes > 59)
        {
            return false;
        }

        totalMinutes = hours * 60 + minutes;
        return true;
    }

    private void SetText(string message)
    {
        if (missionText.text != message)
        {
            missionText.text = message;
        }
    }
}