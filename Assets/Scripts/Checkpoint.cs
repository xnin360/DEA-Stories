using UnityEngine;

public class Checkpoint : MonoBehaviour
{
    [SerializeField] private GameObject victoryPanel;
    [SerializeField] private GameObject healthBar;
    [SerializeField] private GameObject counter;
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            victoryPanel.SetActive(true);
            healthBar.SetActive(false);
            counter.SetActive(false);

            Time.timeScale = 0f;
        }
    }
}
