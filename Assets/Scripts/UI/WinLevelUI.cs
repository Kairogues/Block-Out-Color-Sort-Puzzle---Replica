using System;
using UnityEngine;
using UnityEngine.UI;

public class WinLevelUI : MonoBehaviour
{
    [SerializeField] private Game game;
    [SerializeField] private GameObject panel;
    [SerializeField] private Button nextLevelButton;
    [SerializeField] private Button replayButton;

    public event Action NextLevelClicked;

    private void Start()
    {
        panel.SetActive(false);
        nextLevelButton.onClick.AddListener(() => NextLevelClicked?.Invoke());
        replayButton.onClick.AddListener(game.Restart);
        game.StatusChanged += OnStatusChanged;
    }

    private void OnDestroy()
    {
        game.StatusChanged -= OnStatusChanged;
    }

    private void OnStatusChanged(GameStatus status)
    {
        panel.SetActive(status == GameStatus.Won);
    }
}
