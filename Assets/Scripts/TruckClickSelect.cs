using UnityEngine;
using UnityEngine.EventSystems;

public class TruckClickSelect : MonoBehaviour, IPointerClickHandler
{
    public FleetDispatcher dispatcher;
    public int truckNumber = 1;

    public void OnPointerClick(PointerEventData eventData)
    {
        // регистрация только на левую кнопку мыши 
        if (eventData.button != PointerEventData.InputButton.Left)
        {
            return;
        }

        if (dispatcher == null)
        {
            Debug.LogWarning(
                $"{name}: не подключён FleetManager.",
                this
            );

            return;
        }

        dispatcher.SelectTruck(truckNumber);
    }
}