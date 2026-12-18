using UnityEngine;
using UnityEngine.UI;

public class GameOverUI : MonoBehaviour
{
    [SerializeField] private Game game;
    [SerializeField] private GameObject panel;
    [SerializeField] private Button replayButton;

    private void Start()
    {
        panel.SetActive(false);
        replayButton.onClick.AddListener(game.Restart);
        game.StatusChanged += OnStatusChanged;
    }

    private void OnDestroy()
    {
        game.StatusChanged -= OnStatusChanged;
    }

    private void OnStatusChanged(GameStatus status)
    {
        panel.SetActive(status == GameStatus.Lost);
    }
}
