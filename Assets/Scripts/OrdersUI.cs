using System.Collections.Generic;
using System.Text;
using TMPro;
using UnityEngine;

public enum GoodsType
{
    Food,
    Cleaning,
    Drink
}

[System.Serializable]
public class Order
{
    public int id;
    public string storeName;
    public GoodsType goods;
    public int boxes;
    public string dueTime;
    public string status = "Ожидает";

    public Order(
        int id,
        string storeName,
        GoodsType goods,
        int boxes,
        string dueTime
    )
    {
        this.id = id;
        this.storeName = storeName;
        this.goods = goods;
        this.boxes = boxes;
        this.dueTime = dueTime;
    }

    public string GoodsShort()
    {
        switch (goods)
        {
            case GoodsType.Food:
                return "П";

            case GoodsType.Cleaning:
                return "М";

            default:
                return "Н";
        }
    }
}

public class OrdersUI : MonoBehaviour
{
    public TMP_Text ordersText;
    public TMP_Text vehiclesText;

    private List<Order> orders = new List<Order>();

    private int ownVehicles = 3;
    private int capacity = 120;

    void Start()
    {
        orders.Add(new Order(1, "Store_1", GoodsType.Food, 40, "10:00"));
        orders.Add(new Order(2, "Store_1", GoodsType.Drink, 30, "10:00"));
        orders.Add(new Order(3, "Store_1", GoodsType.Cleaning, 25, "12:00"));

        orders.Add(new Order(4, "Store_2", GoodsType.Food, 50, "11:00"));
        orders.Add(new Order(5, "Store_2", GoodsType.Cleaning, 20, "12:00"));
        orders.Add(new Order(6, "Store_2", GoodsType.Drink, 35, "13:00"));
        orders.Add(new Order(7, "Store_3", GoodsType.Drink, 30, "13:00"));
        orders.Add(new Order(8, "Store_3", GoodsType.Food, 20, "14:00"));
        orders.Add(new Order(9, "Store_1", GoodsType.Cleaning, 35, "15:00"));
        orders.Add(new Order(10, "Store_2", GoodsType.Drink, 25, "16:00"));
if (MissionPicker.OrderCount >= 14)
{
    orders.Add(new Order(11, "Store_1", GoodsType.Drink, 25, "14:00"));
    orders.Add(new Order(12, "Store_2", GoodsType.Food, 30, "15:00"));
    orders.Add(new Order(13, "Store_3", GoodsType.Cleaning, 20, "16:00"));
    orders.Add(new Order(14, "Store_3", GoodsType.Drink, 25, "17:00"));
}

if (MissionPicker.OrderCount >= 18)
{
    orders.Add(new Order(15, "Store_1", GoodsType.Food, 30, "15:00"));
    orders.Add(new Order(16, "Store_2", GoodsType.Drink, 20, "16:00"));
    orders.Add(new Order(17, "Store_3", GoodsType.Food, 30, "17:00"));
    orders.Add(new Order(18, "Store_2", GoodsType.Cleaning, 25, "18:00"));
}

if (MissionPicker.OrderCount >= 20)
{
    orders.Add(new Order(19, "Store_1", GoodsType.Drink, 25, "17:00"));
    orders.Add(new Order(20, "Store_3", GoodsType.Food, 20, "18:00"));
}

        ShowOrders();
        ShowVehicles();
    }

    // Найти заказ по номеру
    public Order GetOrder(int id)
    {
        return orders.Find(order => order.id == id);
    }

    // такс отмечам что заказ отправлен
    public bool StartOrder(int id)
    {
        Order order = GetOrder(id);

        if (order == null || order.status != "Ожидает")
        {
            return false;
        }

        order.status = "В пути";
        ShowOrders();

        return true;
    }

    //само отмечение заказа
    public bool CompleteOrder(int id, int storeNumber)
    {
        Order order = GetOrder(id);

        if (order == null ||
            order.status != "В пути" ||
            order.storeName != $"Store_{storeNumber}")
        {
            return false;
        }

        order.status = "Доставлен";

        //и отмечаем время лоставка 
        MissionProgress mission = GetComponent<MissionProgress>();

        if (mission != null)
        {
            mission.RecordDelivery(order);
        }

        ShowOrders();

        return true;
    }

    void ShowOrders()
    {
        if (ordersText == null)
        {
            return;
        }

        var sb = new StringBuilder();

        sb.AppendLine("<b>ЗАКАЗЫ</b>");
        sb.AppendLine("");

        foreach (var order in orders)
        {
            sb.AppendLine(
                $"#{order.id}  {order.storeName}  " +
                $"[{order.GoodsShort()}]  {order.boxes} кор.  " +
                $"до {order.dueTime}  ({order.status})"
            );
        }

        ordersText.text = sb.ToString();
    }

    void ShowVehicles()
    {
        if (vehiclesText == null)
        {
            return;
        }

        var sb = new StringBuilder();

        sb.AppendLine("<b>МАШИНЫ</b>");
        sb.AppendLine("");

        for (int i = 1; i <= ownVehicles; i++)
        {
            sb.AppendLine(
                $"Фургон {i} (свой)  вместимость {capacity}  свободен"
            );
        }

        sb.AppendLine("");
        sb.AppendLine("Наём доступен после назначения всех собственных машин");

        vehiclesText.text = sb.ToString();
    }
}