using UnityEngine;
using UnityEngine.UI;

public class LevelManager : MonoBehaviour
{
    public static LevelManager Instance { get; private set; }

    [SerializeField] private Text counterText;
    [SerializeField] private GameObject checkpoint;

    private int totalEnemies;
    private int killedEnemies;

    private void Awake()
    {
        Instance = this;
        QualitySettings.vSyncCount = 0;

        Application.targetFrameRate = 120;
    }

    private void Start()
    {
        totalEnemies = FindObjectsOfType<Enemy>().Length;
        UpdateUI();
        if (checkpoint != null)
        {
            checkpoint.SetActive(false);
        }
    }
    public void OnEnemyKilled()
    {
        killedEnemies++;
        UpdateUI();

        if (killedEnemies >= totalEnemies && checkpoint != null)
        {
            checkpoint.SetActive(true);
        }
    }
    private void UpdateUI()
    {
        if (counterText != null)
        {
            counterText.text = $"Враги: {killedEnemies} / {totalEnemies}";
        }
    }
}
