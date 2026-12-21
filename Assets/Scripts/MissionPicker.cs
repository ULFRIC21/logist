using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

[RequireComponent(typeof(TMP_Dropdown))]
public class MissionPicker : MonoBehaviour
{
    public static int CurrentMission { get; private set; } = 1;

    public static int OrderCount
    {
        get
        {
            switch (CurrentMission)
            {
                case 2:
                    return 14;

                case 3:
                    return 18;

                case 4:
                    return 20;

                default:
                    return 10;
            }
        }
    }

    private TMP_Dropdown dropdown;

    private void Awake()
    {
        dropdown = GetComponent<TMP_Dropdown>();

        dropdown.ClearOptions();

        dropdown.AddOptions(new List<string>
        {
            "Миссия 1 — 10 заказов",
            "Миссия 2 — 14 заказов",
            "Миссия 3 — 18 заказов",
            "Миссия 4 — 20 заказов"
        });

        dropdown.SetValueWithoutNotify(CurrentMission - 1);
        dropdown.onValueChanged.AddListener(ChooseMission);
    }

    private void ChooseMission(int option)
    {
        if (option < 0 || option > 3)
        {
            return;
        }

        int chosenMission = option + 1;

        if (chosenMission == CurrentMission)
        {
            return;
        }

        Scene scene = SceneManager.GetActiveScene();

        if (scene.buildIndex < 0)
        {
            dropdown.SetValueWithoutNotify(CurrentMission - 1);

            string message =
                "Добавь текущую сцену в Scene List в Build Profiles.";

            Debug.LogWarning(message);

            if (GameHUD.Instance != null)
            {
                GameHUD.Instance.SetStatus(message);
            }

            return;
        }

        CurrentMission = chosenMission;

        // Перезапускаем сцену с новым набором заказов.
        SceneManager.LoadScene(scene.buildIndex);
    }

    private void OnDestroy()
    {
        if (dropdown != null)
        {
            dropdown.onValueChanged.RemoveListener(ChooseMission);
        }
    }
}