using TMPro;
using UnityEngine;

public class TimerUI : MonoBehaviour
{
    [SerializeField] private Game game;
    [SerializeField] private TMP_Text timerText;

    private void Start()
    {
        UpdateText(game.RemainingSeconds);
        game.TimerChanged += UpdateText;
    }

    private void OnDestroy()
    {
        game.TimerChanged -= UpdateText;
    }

    private void UpdateText(float seconds)
    {
        int totalSeconds = Mathf.CeilToInt(seconds);
        int minutes = totalSeconds / 60;
        int secs = totalSeconds % 60;
        timerText.text = $"{minutes:00}:{secs:00}";
    }
}
