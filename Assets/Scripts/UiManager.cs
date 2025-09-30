using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEngine.UIElements;

public class UiManager : MonoBehaviour


{
    [SerializeField] private UnityEngine.UI.Slider progressBar;
    [SerializeField] private UnityEngine.UI.Slider fuelBar
        ;
    [SerializeField] TextMeshProUGUI SpeedText;
    [SerializeField] TextMeshProUGUI DistanceText;
    [SerializeField] TextMeshProUGUI ScoreText;
    [SerializeField] carController player;
    [SerializeField] Transform PlayerTransform;
    [SerializeField] GameObject GameOverPanel;
    [SerializeField] TextMeshProUGUI TotalScore;
    [SerializeField] TextMeshProUGUI TotalDistance;
    [SerializeField] TextMeshProUGUI Maxspeed;
    [SerializeField] GameObject GameWinPanel;
    [SerializeField] AudioSource EngineSound;

    public float TragetDistance = 1500f;

    private float speed = 0f;
    private float distance = 0f;
    private float score = 0f;
    private float MaxSpeed = 0f;
    private float displayedProgress;


    public void UpdateFuelUI(float normalizedValue) // value between 0 and 1
    {
        fuelBar.value = normalizedValue;
    }
    private void Start()
    {
        GameOverPanel.SetActive(false);
        Time.timeScale = 1f;   
        GameWinPanel.SetActive(false);
        
    }

    private void Update()
    {
         DistanceUi();
        
         ScoreUi();
        MaxSPeed();

    }

    private void DistanceUi() {

        float targetProgress = Mathf.Clamp01(PlayerTransform.position.z / 1000f / TragetDistance);

        // 2. smooth update displayedProgress
        displayedProgress = Mathf.MoveTowards(displayedProgress, targetProgress, 2f * Time.deltaTime);

        // 3. apply to slider
        progressBar.value = displayedProgress;

        // 4. update text
        DistanceText.text = (PlayerTransform.position.z / 1000f).ToString("0.00") + " Km";

        // 5. check win condition
        if (PlayerTransform.position.z / 1000f >= TragetDistance)
        {
            Gamewin();
        }

    }
    public void Gamewin()
    {
       
        
        Time.timeScale = 0f;
        EngineSound.Pause();
        TotalScore.text = score.ToString("0");
        TotalDistance.text = distance.ToString("0.00" + "Km");
        GameWinPanel.SetActive(true);
    }


    private void ScoreUi()
    {
        score = PlayerTransform.position.z * 6;
       ScoreText.text = score.ToString("0");

    }

    public void GameOver()
    {
        Time.timeScale = 0f;
        GameOverPanel.SetActive(true);
        TotalScore.text = score.ToString("0");
        TotalDistance.text = distance.ToString("0.00" + "Km");
    }

    private void MaxSPeed()
    {
        float currentspeed = player.Carspeed();
        if (currentspeed > MaxSpeed) { 
        
           MaxSpeed = currentspeed;
        
        
        }

        Maxspeed.text = MaxSpeed.ToString("0" + "Km/h");
    }
    public void TryAgain()
    {
        var CurrentScene = SceneManager.GetActiveScene();

        SceneManager.LoadScene(CurrentScene.name);
    }
}
