using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class MainMenu : MonoBehaviour
{
    public Slider slider;
    public TextMeshProUGUI carText;
    public Button playButton;

    public GameObject player;
    public GameObject enemy1;
    public GameObject enemy2;
    public GameObject enemy3;
    public GameObject inGameHud;

    public static MainMenu instance;

    public enum GameState
    {
        Pause,
        Play  
    }

    public GameState state;

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
    }

    private int AiNumber = 1;

    public int GetNumberofPlayers()
    {
        return AiNumber + 1;
    }
    void UpdateText(float value)
    {
        carText.text = value.ToString();
        AiNumber = (int)value;
    }

    public void StartPlay()
    {
        player.SetActive(true);
        inGameHud.SetActive(true);

        if(AiNumber == 1)
        {
            enemy1.SetActive(true);
        }
        else if(AiNumber == 2)
        {
            enemy1.SetActive(true);
            enemy2.SetActive(true);
        }
        else if(AiNumber==3)
        {
            enemy1.SetActive(true);
            enemy2.SetActive(true);
            enemy3.SetActive(true);
        }

        state = GameState.Play;

        this.gameObject.SetActive(false);
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        UpdateText(slider.value);
        slider.onValueChanged.AddListener(UpdateText);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
