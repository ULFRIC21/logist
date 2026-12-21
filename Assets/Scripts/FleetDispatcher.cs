using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class FleetDispatcher : MonoBehaviour
{
    [Header("Фургоны")]
    public SimpleTruckMover[] trucks;

    [Header("Кнопки выбора фургонов")]
    public Button[] truckButtons;

    private int selectedIndex = -1;

    private void Start()
    {
        RefreshButtons();
        SetStatus("Выбери фургон, затем заказ.");
    }

    // Номер фургона: 1, 2, 3...
    public void SelectTruck(int number)
    {
        int index = number - 1;

        if (trucks == null ||
            index < 0 ||
            index >= trucks.Length ||
            trucks[index] == null ||
            !trucks[index].isActiveAndEnabled)
        {
            selectedIndex = -1;
            RefreshButtons();

            SetStatus($"Фургон {number} не подключён или выключен.");
            return;
        }

        selectedIndex = index;
        RefreshButtons();

        SetStatus($"Выбран фургон {number}. Теперь выбери заказ.");
    }

    // Выбрать заказ для выбранного фургона
    public void SelectOrder(int orderId)
    {
        SimpleTruckMover truck = GetSelectedTruck();

        if (truck != null)
        {
            truck.SelectOrder(orderId);
        }
    }

    // Отправить выбранный фургон
    public void LaunchSelectedTruck()
    {
        SimpleTruckMover truck = GetSelectedTruck();

        if (truck != null)
        {
            truck.LaunchRoute();
        }
    }

    private SimpleTruckMover GetSelectedTruck()
    {
        if (trucks != null &&
            selectedIndex >= 0 &&
            selectedIndex < trucks.Length &&
            trucks[selectedIndex] != null &&
            trucks[selectedIndex].isActiveAndEnabled)
        {
            return trucks[selectedIndex];
        }

        selectedIndex = -1;
        RefreshButtons();
        SetStatus("Сначала выбери фургон.");

        return null;
    }

    private void RefreshButtons()
    {
        if (truckButtons == null)
        {
            return;
        }

        for (int i = 0; i < truckButtons.Length; i++)
        {
            if (truckButtons[i] == null)
            {
                continue;
            }

            TMP_Text label =
                truckButtons[i].GetComponentInChildren<TMP_Text>();

            if (label == null)
            {
                continue;
            }

            label.text = i == selectedIndex
                ? $"Фургон {i + 1} — выбран"
                : $"Фургон {i + 1}";
        }
    }

    private void SetStatus(string message)
    {
        if (GameHUD.Instance != null)
        {
            GameHUD.Instance.SetStatus(message);
        }
    }
}