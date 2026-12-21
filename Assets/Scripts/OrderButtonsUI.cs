using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class OrderButtonsUI : MonoBehaviour
{
    [Header("Перетащи объекты из Hierarchy")]
    public FleetDispatcher fleetDispatcher;
    public Button buttonTemplate;

    [Header("Расположение кнопок")]
    public float topOffset = 18f;
    public float buttonHeight = 42f;
    public float buttonSpacing = 6f;

    [Header("Поиск заказов")]
    public int maxOrderId = 100;

    private class OrderRow
    {
        public Order order;
        public Button button;
        public TMP_Text label;
        public string lastStatus;
    }

    private readonly List<OrderRow> rows = new List<OrderRow>();

    private IEnumerator Start()
    {
        // Ждём, пока OrdersUI создаст тестовые заказы.
        yield return null;

        OrdersUI ordersUI = GetComponent<OrdersUI>();

        if (ordersUI == null)
        {
            Debug.LogError(
                "OrderButtonsUI нужно добавить на объект UIManager " +
                "рядом с компонентом OrdersUI.",
                this
            );

            yield break;
        }

        if (fleetDispatcher == null || buttonTemplate == null)
        {
            Debug.LogError(
                "В OrderButtonsUI не подключён Fleet Dispatcher " +
                "или Button Template.",
                this
            );

            yield break;
        }

        Transform panel = buttonTemplate.transform.parent;

        if (panel == null)
        {
            Debug.LogError(
                "У кнопки-шаблона не найдена родительская панель.",
                this
            );

            yield break;
        }

        // Ищем заказы по номерам и создаём кнопки.
        for (int id = 1; id <= maxOrderId; id++)
        {
            Order order = ordersUI.GetOrder(id);

            if (order == null)
            {
                continue;
            }

            Button button = Instantiate(buttonTemplate, panel);
            button.name = $"OrderButton_{order.id}";

            RectTransform rect = button.GetComponent<RectTransform>();

            rect.anchorMin = new Vector2(0f, 1f);
            rect.anchorMax = new Vector2(1f, 1f);
            rect.pivot = new Vector2(0.5f, 1f);

            rect.sizeDelta = new Vector2(-20f, buttonHeight);

            rect.anchoredPosition = new Vector2(
                0f,
                -topOffset - rows.Count * (buttonHeight + buttonSpacing)
            );

            rect.localScale = Vector3.one;
            rect.localRotation = Quaternion.identity;

            TMP_Text label = button.GetComponentInChildren<TMP_Text>(true);

            if (label == null)
            {
                Debug.LogError(
                    "В кнопке-шаблоне не найден TextMeshPro-текст.",
                    this
                );

                Destroy(button.gameObject);
                yield break;
            }

            label.enableAutoSizing = true;
            label.fontSizeMin = 12f;
            label.fontSizeMax = 20f;

            // Убираем старое действие скопированной кнопки
            // и назначаем выбор именно этого заказа.
            button.onClick = new Button.ButtonClickedEvent();

            int orderId = order.id;

            button.onClick.AddListener(
                () => fleetDispatcher.SelectOrder(orderId)
            );

            OrderRow row = new OrderRow
            {
                order = order,
                button = button,
                label = label,
                lastStatus = null
            };

            rows.Add(row);

            // Шаблон может быть выключен, но копию включаем.
            button.gameObject.SetActive(true);
        }

        if (rows.Count == 0)
        {
            Debug.LogWarning(
                "Кнопки не созданы: заказы не найдены.",
                this
            );
        }
    }

    private void Update()
    {
        foreach (OrderRow row in rows)
        {
            if (row.order.status == row.lastStatus)
            {
                continue;
            }

            row.lastStatus = row.order.status;

            string store = row.order.storeName.Replace(
                "Store_",
                "Маг. "
            );

            row.label.text =
                $"#{row.order.id} {store} " +
                $"[{row.order.GoodsShort()}] {row.order.boxes} кор. " +
                $"до {row.order.dueTime} | {row.order.status}";

            // Заказ в пути или доставленный выбрать повторно нельзя.
            row.button.interactable = row.order.status == "Ожидает";
        }
    }
}