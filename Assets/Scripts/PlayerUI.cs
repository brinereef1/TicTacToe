using UnityEngine;

public class PlayerUI : MonoBehaviour
{
    [SerializeField] private GameObject crossArrow;
    [SerializeField] private GameObject circleArrow;
    [SerializeField] private GameObject crossText;
    [SerializeField] private GameObject circleText;

    void Awake()
    {
        crossArrow.SetActive(false);
        circleArrow.SetActive(false);
        crossText.SetActive(false);
        circleText.SetActive(false);
    }

    void Start()
    {
        GameManager.Instance.OnGameStarted += GameManager_OnGameStarted;
        GameManager.Instance.OnTurnChange += GameManager_OnTurnChange;

        if (GameManager.Instance.IsGameStarted())
        {
            UpdatePlayerText();
            UpdateArrow();
        }
    }

    void GameManager_OnTurnChange(object sender, System.EventArgs e)
    {
        UpdateArrow();
    }

    void GameManager_OnGameStarted(object sender, System.EventArgs e)
    {
        UpdatePlayerText();
        UpdateArrow();
    }

    void UpdatePlayerText()
    {
        if (GameManager.Instance.GetPlayerType() == GameManager.PlayerType.Cross)
        {
            crossText.SetActive(true);
        } else
        {
            circleText.SetActive(true);
        }
    }

    void UpdateArrow()
    {
        if (GameManager.Instance.GetCurrentPlayablePlayerType() == GameManager.PlayerType.Cross)
        {
            crossArrow.SetActive(true);
            circleArrow.SetActive(false);
        } else
        {
            circleArrow.SetActive(true);
            crossArrow.SetActive(false);
        }
    }
}
