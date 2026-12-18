using UnityEngine;
using UnityEngine.UI;

public class ReplayUI : MonoBehaviour
{
    [SerializeField] private Game game;
    [SerializeField] private Button replayButton;

    private void Start()
    {
        replayButton.onClick.AddListener(game.Restart);
    }
}
