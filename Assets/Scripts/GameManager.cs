using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public enum TurnChoice
    {
        Rock,
        Paper,
        Scissors
    }
    private TurnChoice m_currentPlayerChoice;
    public TurnChoice CurrentPlayerChoice
    {
        get { return m_currentPlayerChoice; }
    }

    private TurnChoice m_currentCpuChoice;
    public TurnChoice CurrentCpuChoice
    {
        get { return m_currentCpuChoice; }
    }

    public enum Actor
    {
        Player,
        Cpu,
        None
    }

    public enum GameState
    {
        Start,
        PlayerTurn,
        CPUTurn,
        GameOver
    }

    private GameState m_state = GameState.Start;

    public GameState State
    {
        get { return m_state; }
    }

    private bool m_hasCpuChoiceStarted;
    public bool HasCpuChoiceStarted
    {
        get { return m_hasCpuChoiceStarted; }
    }

    public struct TurnResult
    {
        public TurnChoice PlayerChoice;
        public TurnChoice CpuChoice;

        public int PlayerScore;
        public int CPUScore;

        public Actor TurnWinner;

    }
    private int m_playerScore, m_cpuScore;

    public int PlayerScore
    {
        get { return m_playerScore; }
    }

    public int CpuScore
    {
        get { return m_cpuScore; }
    }


    private List<TurnResult> m_turnsHistory;
    public List<TurnResult> TurnsHistory
    {
        get { return m_turnsHistory; }
    }

    private Actor m_matchWinner;

    public UIManager m_uiManager;

    public Actor MatchWinner
    {
        get { return m_matchWinner; }
    }

    void Start()
    {
        ResetGame();
    }

    // Update is called once per frame
    void Update()
    {
        if (m_state == GameState.CPUTurn && !m_hasCpuChoiceStarted)
        {
            m_hasCpuChoiceStarted = true;
            // m_uiManager.UpdatePrompts();
            m_uiManager.UpdateUi();
            StartCoroutine(MakeCpuChoice());
        }
    }

    IEnumerator MakeCpuChoice()
    {
        yield return new WaitForSeconds(1);
        m_currentCpuChoice = (TurnChoice)UnityEngine.Random.Range(0, 3);
        Debug.Log(m_currentCpuChoice);
        ResolveChoices();

        if (m_playerScore == 5 || m_cpuScore == 5)
        {
            m_matchWinner = m_playerScore == 5 ? Actor.Player : Actor.Cpu;
            m_state = GameState.GameOver;
        }
        else
        {
            m_state = GameState.PlayerTurn;
        }
        m_hasCpuChoiceStarted = false;

        m_uiManager.UpdateUi();
        m_uiManager.SetCpuChoicesPanelImage(m_currentCpuChoice);
    }

    void ResetGame()
    {
        if (m_turnsHistory == null) m_turnsHistory = new List<TurnResult>();
        m_turnsHistory.Clear();
        m_state = GameState.Start;
        m_matchWinner = Actor.None;
        m_playerScore = 0;
        m_cpuScore = 0;
        m_uiManager.ResetUi();
    }

    void ResolveChoices()
    {
        /*
        This works because of the order of choice enum. 
        */
        int choice_diff = m_currentPlayerChoice - m_currentCpuChoice;
        Actor turnWinner;
        if (choice_diff == 0)
        {
            // Draw
            turnWinner = Actor.None;
        }
        else if (choice_diff == 1 || choice_diff == -2)
        {
            // player wins
            m_playerScore++;
            turnWinner = Actor.Player;
        }
        else
        {
            // cpu wins
            m_cpuScore++;
            turnWinner = Actor.Cpu;
        }

        m_turnsHistory.Add(
            new TurnResult
            {
                PlayerChoice = m_currentPlayerChoice,
                CpuChoice = m_currentCpuChoice,
                PlayerScore = m_playerScore,
                CPUScore = m_cpuScore,
                TurnWinner = turnWinner
            });
        // if (m_currentCpuChoice == m_currentPlayerChoice)
        //     {
        //         // its a draw
        //     }
        // switch (m_currentPlayerChoice)
        // {
        //     case TurnChoice.Rock:
        //         if (m_currentCpuChoice == TurnChoice.Scissors)
        //         {
        //             // player wins
        //         }
        //         else
        //         {
        //             // cpu wins        
        //         }
        //         break;
        //     case TurnChoice.Paper:
        //         if (m_currentCpuChoice == TurnChoice.Rock)
        //         {
        //             // player wins
        //         }
        //         else
        //         {
        //             // cpu wins        
        //         }
        //         break;
        //     case TurnChoice.Scissors:
        //         if (m_currentCpuChoice == TurnChoice.Paper)
        //         {
        //             // player wins
        //         }
        //         else
        //         {
        //             // cpu wins        
        //         }
        //         break;
        // }
    }

    public void PlayerChoice(int choice)
    {
        if (m_state == GameState.PlayerTurn)
        {
            m_currentPlayerChoice = (TurnChoice)choice;
            m_state = GameState.CPUTurn;
            m_uiManager.UpdateUi();
        }
    }

    public void StartButtonPressed()
    {
        if (m_state == GameState.Start)
        {
            m_state = GameState.PlayerTurn;
            // ResetGame();
            m_uiManager.ResetUi();
        }
        else //if (m_state == GameState.GameOver)
        {
            ResetGame();
            m_uiManager.ResetUi();
        }
    }
}
