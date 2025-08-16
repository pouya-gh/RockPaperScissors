using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class UIManager : MonoBehaviour
{
    public GameObject m_playerChoicePanel,
                      m_scoresMenu;

    public TMP_Text m_playerScoreText, m_cpuScoreText, m_miniScoreText, m_gameResultText, m_promptText;

    public GameObject m_scoresTableRowPrefab;
    public GameObject m_scoesTableContent;

    public Animator m_scoresTableAnimator;

    private int m_openParamterId;

    GameManager m_gameManager;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        m_gameManager = GameObject.Find("Main Camera").GetComponent<GameManager>();
        m_openParamterId = Animator.StringToHash("Open");
    }

    // Update is called once per frame
    void Update()
    {

    }

    public void ResetUi()
    {
        UpdatePrompts();
        UpdateScoreUi();
        ResetPlayerChoicesUi();
    }

    public void ResetPlayerChoicesUi()
    {
        for (int i = 0; i < m_playerChoicePanel.transform.childCount; i++)
        {
            m_playerChoicePanel.transform.GetChild(i).GetComponent<Button>().interactable = true;
        }
    }

    public void UpdatePrompts()
    {
        switch (m_gameManager.State)
        {
            case GameManager.GameState.Start:
                m_promptText.text = "Press When ready!";
                break;
            case GameManager.GameState.PlayerTurn:
                m_promptText.text = "Make a Choice!";
                break;
            case GameManager.GameState.CPUTurn:
                m_promptText.text = "CPU is making a choice";
                break;
            case GameManager.GameState.GameOver:
                if (m_gameManager.MatchWinner == GameManager.Actor.Player)
                    m_promptText.text = "Winner!";
                else
                    m_promptText.text = "You Lose! Better Luck Next Time!";
                break;
        }
    }

    public void UpdateScoreUi()
    {
        UpdateScoresMenuTexts();
        UpdateScoreMenuTable();

    }

    void UpdateScoresMenuTexts()
    {
        m_playerScoreText.text = "You\n" + m_gameManager.PlayerScore;
        m_cpuScoreText.text = "CPU\n" + m_gameManager.CpuScore;
        m_miniScoreText.text = "You - CPU\n" + m_gameManager.PlayerScore + " - " + m_gameManager.CpuScore;
    }

    void UpdateScoreMenuTable()
    {
        for (int i = 0; i < m_scoesTableContent.transform.childCount; i++)
        {
            Destroy(m_scoesTableContent.transform.GetChild(i).gameObject);
        }

        foreach (var h in m_gameManager.TurnsHistory)
        {
            var obj = Instantiate(m_scoresTableRowPrefab, m_scoesTableContent.transform);
            var playerImage = obj.transform.GetChild(0).GetComponent<Image>();
            var cpuImage = obj.transform.GetChild(1).GetComponent<Image>();
            if (h.TurnWinner == GameManager.Actor.Player)
            {
                playerImage.color = Color.green;
                cpuImage.color = Color.red;
            }
            else if (h.TurnWinner == GameManager.Actor.Cpu)
            {
                playerImage.color = Color.red;
                cpuImage.color = Color.green;
            }
            else
            {
                playerImage.color = Color.yellow;
                cpuImage.color = Color.yellow;
            }
        }
    }

    public void SetScoresTableMenuAnimState(bool open)
    {
        m_scoresTableAnimator.SetBool(m_openParamterId, open);
    }
}
