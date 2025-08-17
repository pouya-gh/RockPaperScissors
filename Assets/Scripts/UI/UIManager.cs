using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System;

public class UIManager : MonoBehaviour
{
    public GameObject m_playerChoicePanel,
                      m_scoresMenu;

    public TMP_Text m_playerScoreText, m_cpuScoreText, m_miniScoreText, m_gameResultText, m_promptText;

    public GameObject m_scoresTableRowPrefab;
    public GameObject m_scoesTableContent;

    public Animator m_scoresTableAnimator;
    public Animator m_cpuChoicesAnimator;
    private int m_openParamterId;
    private int m_sweepParameterId, m_rockParamId, m_paperParamId, m_scissorsParamId;

    public GameObject[] m_cpuOptionsGameObjects;

    GameManager m_gameManager;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        m_gameManager = GameObject.Find("Main Camera").GetComponent<GameManager>();
        m_openParamterId = Animator.StringToHash("Open");

        m_sweepParameterId = Animator.StringToHash("Sweep");
        m_rockParamId = Animator.StringToHash("Rock");
        m_paperParamId = Animator.StringToHash("Paper");
        m_scissorsParamId = Animator.StringToHash("Scissors");
    }

    public void ResetUi()
    {
        UpdatePrompts();
        UpdateScoreUi();
        ResetActorsChoicesUi();
    }

    public void UpdateUi()
    {
        UpdatePrompts();
        UpdateScoreUi();
        UpdateActorsChoicesUi();
    }

    public void SetCpuChoicesPanelImage(GameManager.TurnChoice cpuChoice)
    {
        m_cpuChoicesAnimator.SetBool(m_sweepParameterId, false);
        switch (cpuChoice)
        {
            case GameManager.TurnChoice.Paper:
                m_cpuChoicesAnimator.SetBool(m_paperParamId, true);
                m_cpuChoicesAnimator.SetBool(m_rockParamId, false);
                m_cpuChoicesAnimator.SetBool(m_scissorsParamId, false);
                break;
            case GameManager.TurnChoice.Rock:
                m_cpuChoicesAnimator.SetBool(m_paperParamId, false);
                m_cpuChoicesAnimator.SetBool(m_rockParamId, true);
                m_cpuChoicesAnimator.SetBool(m_scissorsParamId, false);
                break;
            case GameManager.TurnChoice.Scissors:
                m_cpuChoicesAnimator.SetBool(m_paperParamId, false);
                m_cpuChoicesAnimator.SetBool(m_rockParamId, false);
                m_cpuChoicesAnimator.SetBool(m_scissorsParamId, true);
                break;
        }
    }

    void UpdateActorsChoicesUi()
    {
        switch (m_gameManager.State)
        {
            case GameManager.GameState.GameOver:
                for (int i = 0; i < m_playerChoicePanel.transform.childCount; i++)
                {
                    m_playerChoicePanel.transform.GetChild(i).GetComponent<Button>().interactable = false;
                }
                break;
            case GameManager.GameState.Start:
            case GameManager.GameState.PlayerTurn:
                for (int i = 0; i < m_playerChoicePanel.transform.childCount; i++)
                {
                    m_playerChoicePanel.transform.GetChild(i).GetComponent<Button>().interactable = true;
                }
                foreach (var op in m_cpuOptionsGameObjects)
                {
                    op.SetActive(false);
                }
                break;
            case GameManager.GameState.CPUTurn:
                var buttons = m_playerChoicePanel.GetComponentsInChildren<Button>();
                foreach (var b in buttons)
                {
                    b.interactable = false;
                }
                buttons[(int)m_gameManager.CurrentPlayerChoice].interactable = true;
                // for (int i = 0; i < m_playerChoicePanel.transform.childCount; i++)
                // {
                //     m_playerChoicePanel.transform.GetChild(i).GetComponent<Button>().interactable = false;
                // }
                // m_playerChoicePanel.transform.GetChild((int)m_gameManager.CurrentPlayerChoice).GetComponent<Button>().interactable = true;

                if (!m_cpuChoicesAnimator.GetBool(m_sweepParameterId) &&
                    m_gameManager.HasCpuChoiceStarted)
                {
                    m_cpuChoicesAnimator.SetBool(m_sweepParameterId, true);
                    m_cpuChoicesAnimator.SetBool(m_paperParamId, false);
                    m_cpuChoicesAnimator.SetBool(m_rockParamId, false);
                    m_cpuChoicesAnimator.SetBool(m_scissorsParamId, false);
                }
                break;
        }
    }

    void ResetActorsChoicesUi()
    {
        if (m_gameManager.State == GameManager.GameState.GameOver)
        {
            return;
        }
        for (int i = 0; i < m_playerChoicePanel.transform.childCount; i++)
        {
            m_playerChoicePanel.transform.GetChild(i).GetComponent<Button>().interactable = true;
        }

        foreach (var op in m_cpuOptionsGameObjects)
        {
            op.SetActive(false);
        }
        m_cpuOptionsGameObjects[(int)m_gameManager.CurrentCpuChoice].SetActive(true);


        if (m_gameManager.State == GameManager.GameState.CPUTurn)
        {
            if (m_gameManager.HasCpuChoiceStarted)
                m_cpuChoicesAnimator.SetBool(m_sweepParameterId, true);
            else
                m_cpuChoicesAnimator.SetBool(m_sweepParameterId, false);
        }
    }

    void UpdatePrompts()
    {
        switch (m_gameManager.State)
        {
            case GameManager.GameState.Start:
                m_promptText.text = "Press Start When ready!";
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

    void UpdateScoreUi()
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
            obj.transform.GetChild(0).GetComponentInChildren<TMP_Text>().text = h.PlayerScore.ToString();
            obj.transform.GetChild(1).GetComponentInChildren<TMP_Text>().text = h.CPUScore.ToString();
        }
    }

    public void SetScoresTableMenuAnimState(bool open)
    {
        m_scoresTableAnimator.SetBool(m_openParamterId, open);
    }

    

    // public void UpdateCpuChoice(GameManager.TurnChoice choice)
    // {
    //     foreach (var op in m_cpuOptionsGameObjects)
    //     {
    //         op.SetActive(false);
    //     }
    //     m_cpuOptionsGameObjects[(int)choice].SetActive(true);
    // }
}
