using UnityEngine;
using UnityEngine.UI;
using TMPro;

// i went for an event based approach for the ui so it doesn't need te get reset every frame.
public class UIManager : MonoBehaviour
{
    public GameObject m_playerChoicePanel, // player choice buttons parent.
                      m_scoresMenu; // scores menu parent

    public TMP_Text m_playerScoreText, // text used to show player score in the scores table
                    m_cpuScoreText, // text used to show cpu score in the score table
                    m_miniScoreText, // text used to show scores in the show scores table button
                    m_gameResultText, // used to show game result
                    m_promptText, // used to show game result
                    m_startButtonText; // start button text

    // prefab used to populate socres table.
    public GameObject m_scoresTableRowPrefab;
    // where scores tables row are instantiated
    public GameObject m_scoesTableContent;

    // used to show/hide scores table
    public Animator m_scoresTableAnimator;
    // used for a effect to show cpu choice
    public Animator m_cpuChoicesAnimator;
    private int m_openParamterId;
    private int m_sweepParameterId, m_rockParamId, m_paperParamId, m_scissorsParamId;

    // gameobjects of the cpu options in order they appear in the hierarchy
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

    // reset the ui based on the game state.
    public void UpdateUi()
    {
        UpdatePrompts();
        UpdateScoreUi();
        UpdateActorsChoicesUi();
    }

    // called when cpu makes a choice to activated the image of the choice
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

    // sets the visual of the choices of actors (player and cpu) based on game state.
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

    // updates game prompt text based on game state.
    void UpdatePrompts()
    {
        switch (m_gameManager.State)
        {
            case GameManager.GameState.Start:
                m_promptText.text = "Press Start When ready!";
                m_startButtonText.text = "Start";
                break;
            case GameManager.GameState.PlayerTurn:
                m_promptText.text = "Make a Choice!";
                m_startButtonText.text = "Restart";
                break;
            case GameManager.GameState.CPUTurn:
                m_promptText.text = "CPU is making a choice";
                m_startButtonText.text = "Restart";
                break;
            case GameManager.GameState.GameOver:
                if (m_gameManager.MatchWinner == GameManager.Actor.Player)
                    m_promptText.text = "Winner!";
                else
                    m_promptText.text = "You Lose! Better Luck Next Time!";
                m_startButtonText.text = "Restart";
                break;
        }
    }

    // updates scores table texts and visuals based on game state.
    void UpdateScoreUi()
    {
        UpdateScoresMenuTexts();
        UpdateScoreMenuTable();
    }

    // updates scores ui texts
    void UpdateScoresMenuTexts()
    {
        m_playerScoreText.text = "You\n" + m_gameManager.PlayerScore;
        m_cpuScoreText.text = "CPU\n" + m_gameManager.CpuScore;
        m_miniScoreText.text = "You - CPU\n" + m_gameManager.PlayerScore + " - " + m_gameManager.CpuScore;
    }

    // updates the game scores ui visuals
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

    // called when player presses scores button for more info.
    public void SetScoresTableMenuAnimState(bool open)
    {
        m_scoresTableAnimator.SetBool(m_openParamterId, open);
    }

    // bye bye!
    public void QuitButtonPressed()
    {
        Application.Quit();
    }
}
