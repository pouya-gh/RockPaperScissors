using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class GameManager : MonoBehaviour
{   
    // an enum for actors choices.
    public enum TurnChoice
    {
        Rock,
        Paper,
        Scissors
    }

    // an enum to show who is who. used for turn history.
    public enum Actor
    {
        Player,
        Cpu,
        None
    }

    // used for a simple FSM to decide which state of the game we are in. 
    public enum GameState
    {
        Start,
        PlayerTurn,
        CPUTurn,
        GameOver
    }

    // used for saving the result of each turn in a array
    public struct TurnResult
    {
        public TurnChoice PlayerChoice;
        public TurnChoice CpuChoice;

        public int PlayerScore;
        public int CPUScore;

        public Actor TurnWinner;

    }

    // player's choice for the current turn.
    private TurnChoice m_currentPlayerChoice;
    public TurnChoice CurrentPlayerChoice
    {
        get { return m_currentPlayerChoice; }
    }

    // cpu's choice for the current turn.
    private TurnChoice m_currentCpuChoice;
    public TurnChoice CurrentCpuChoice
    {
        get { return m_currentCpuChoice; }
    }
    

    // Game state to decied what must be done.
    private GameState m_state = GameState.Start;

    public GameState State
    {
        get { return m_state; }
    }

    // used when game is in CPUTurn state to decide whether the proccess of cpu making decition have started or not. 
    private bool m_hasCpuChoiceStarted;
    public bool HasCpuChoiceStarted
    {
        get { return m_hasCpuChoiceStarted; }
    }

    // actors' scores so far.
    private int m_playerScore, m_cpuScore;

    public int PlayerScore
    {
        get { return m_playerScore; }
    }

    public int CpuScore
    {
        get { return m_cpuScore; }
    }

    // a simple list to save the result of each turn for visual presentation.
    private List<TurnResult> m_turnsHistory;
    public List<TurnResult> TurnsHistory
    {
        get { return m_turnsHistory; }
    }

    // set at the end of each match to show who won.
    private Actor m_matchWinner;
    public Actor MatchWinner
    {
        get { return m_matchWinner; }
    }

    // reference to ui manager to update ui if neccessary.
    public UIManager m_uiManager;
    

    void Start()
    {
        ResetGame();
    }

    // Update is called once per frame
    void Update()
    {
        // cpu makes a choice if it's cpu's turn and it hasn't started to make a choice yet.
        if (m_state == GameState.CPUTurn && !m_hasCpuChoiceStarted)
        {
            m_hasCpuChoiceStarted = true;
            // m_uiManager.UpdatePrompts();
            m_uiManager.UpdateUi();
            StartCoroutine(MakeCpuChoice());
        }
    }

    // delays the cpu choice to have some time for a simple waiting animation.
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

    // resets game to the initial state.
    void ResetGame()
    {
        if (m_turnsHistory == null) m_turnsHistory = new List<TurnResult>();
        m_turnsHistory.Clear();
        m_state = GameState.Start;
        m_matchWinner = Actor.None;
        m_playerScore = 0;
        m_cpuScore = 0;
        m_uiManager.UpdateUi();
    }

    // when both actors have made their choices, this is called to see who wins the turn.
    void ResolveChoices()
    {
        // This works because of the order of choice enum and the game rules.
        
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
    }

    // called by buttons and only works if it is players choice.
    public void PlayerChoice(int choice)
    {
        if (m_state == GameState.PlayerTurn)
        {
            m_currentPlayerChoice = (TurnChoice)choice;
            m_state = GameState.CPUTurn;
            m_uiManager.UpdateUi();
        }
    }

    // called when start button is pressed. Starts the game if game is in start state. otherwise, resets it to the initial state.
    public void StartButtonPressed()
    {
        if (m_state == GameState.Start)
        {
            m_state = GameState.PlayerTurn;
            m_uiManager.UpdateUi();
        }
        else // reset the states for a new game.
        {
            ResetGame();
            m_uiManager.UpdateUi();
        }
    }
}
