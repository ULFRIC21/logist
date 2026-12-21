using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public class GameHUD : MonoBehaviour
{
    public static GameHUD Instance;

    
    public TextMeshProUGUI headerText;
    public SimpleTruckMover truck;

    private float gameMinutes = 8f * 60f; // часы 
    public float GameMinutes => gameMinutes;
    private float speedMultiplier = 1f;


   // private bool isPaused = true; // для теста это у меня пауза 
    private bool isPaused = false;


    private int completedTrips = 0;
    private string status = "На складе: ждёт отправки";

    // 
    public static float SimDeltaTime =>
        Instance == null ? Time.deltaTime :
        (Instance.isPaused ? 0f : Time.deltaTime * Instance.speedMultiplier);

    void Awake()
    {
        Instance = this;
    }

    void Update()
    {
        // тут сделан пробел 
        if (Keyboard.current != null && Keyboard.current.spaceKey.wasPressedThisFrame)
            TogglePause();

        gameMinutes += SimDeltaTime * 2f; // 1f 2f 3f игровая минута 

        int total = Mathf.FloorToInt(gameMinutes);
        string clock = $"{total / 60:00}:{total % 60:00}";
        string mode = isPaused ? "ПАУЗА" : $"x{speedMultiplier:0}";

        if (headerText != null)
            headerText.text = $"{clock} [{mode}]   |   Рейсов: {completedTrips}   |   {status}";
    }

    public void SetStatus(string s) => status = s;
    public void AddCompletedTrip() => completedTrips++;

    public void LaunchTruck()
    {
        if (truck != null) truck.LaunchRoute();
    }

    public void TogglePause()
    {
        isPaused = !isPaused;
    }

    public void CycleSpeed()
    {
        isPaused = false;
        if (speedMultiplier < 1.5f) speedMultiplier = 2f;
        else if (speedMultiplier < 3f) speedMultiplier = 4f;
        else speedMultiplier = 1f;
    }
}