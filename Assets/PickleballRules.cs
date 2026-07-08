using UnityEngine;
using TMPro;

public class PickleballRules : MonoBehaviour
{
    public bool servePhase = true;
    public int rallyHits = 0;
    public int playerScore = 0;
    public int opponentScore = 0;
    public int winningScore = 11;
    public TextMeshProUGUI scoreText;
    public ScorePopup scorePopup;

    private string[] playerMessages = { "NICE SHOT!", "GREAT PLAY!" };
    private string[] opponentMessages = { "OPPONENT SCORES!", "NICE TRY!" };

    private Transform player;
    private Transform opponent;
    private Vector3 playerStart = new Vector3(-14.28f, 0.7f, -12.42f);
    private Vector3 opponentStart = new Vector3(2.87f, 0.7f, -11.5f);

    private float startDelay = 2f;
    private float timer = 0f;
    private bool gameStarted = false;
    private bool matchOver = false;

    public bool MatchOver => matchOver;
    public bool PlayerWonLastMatch { get; private set; }

    public event System.Action<bool> OnMatchEnded; // arg: playerWon

    void Start()
    {
        player = GameObject.Find("Player").transform;
        opponent = GameObject.Find("Opponent").transform;

        Debug.Log("PickleballRules Start - player: " + player + " opponent: " + opponent);
        Debug.Log("scorePopup assigned: " + (scorePopup != null));
        Debug.Log("gameStarted: " + gameStarted + " startDelay: " + startDelay);

        if (scorePopup == null)
            Debug.LogError("ScorePopup is NOT assigned!");

        UpdateScoreUI();
    }

    void Update()
    {
        if (!gameStarted && !matchOver)
        {
            timer += Time.deltaTime;
            if (timer >= startDelay) gameStarted = true;
        }
    }

    public void OnBounce(string side, int bounceCount)
    {
        if (!gameStarted || matchOver) return;
        if (bounceCount >= 2) { EndRally(GetOppositeSide(side), "Double Bounce"); return; }
        if (servePhase)
        {
            rallyHits++;
            if (rallyHits >= 2) servePhase = false;
        }
    }

    public void OnOutOfBounds(string lastSide)
    {
        if (!gameStarted || matchOver) return;
        EndRally(GetOppositeSide(lastSide), "Out of Bounds");
    }

    public void OnNetHit(string lastSide)
    {
        if (!gameStarted || matchOver) return;
        EndRally(GetOppositeSide(lastSide), "Net Fault");
    }

    void EndRally(string winner, string reason)
    {
        if (winner == "Player") playerScore++;
        else opponentScore++;

        Debug.Log($"Point to {winner} due to {reason}");
        UpdateScoreUI();

        if (playerScore >= winningScore) { EndMatch(true); return; }
        if (opponentScore >= winningScore) { EndMatch(false); return; }

        ResetRally();
    }

    void EndMatch(bool playerWon)
    {
        matchOver = true;
        PlayerWonLastMatch = playerWon;

        var dm = DifficultyManager.Instance;
        if (dm != null)
        {
            if (playerWon) dm.OnMatchWon();
            else dm.OnMatchLost();
        }

        if (scoreText != null)
            scoreText.text = playerWon ? "Player Wins!" : "Opponent Wins!";

        // Don't freeze with timeScale=0 -- the result UI uses real-time buttons
        OnMatchEnded?.Invoke(playerWon);
    }

    void UpdateScoreUI()
    {
        if (scoreText != null)
            scoreText.text = $"Player: {playerScore}   Opponent: {opponentScore}";
    }

    void ResetRally()
    {
        servePhase = true;
        rallyHits = 0;
        timer = 0f;
        gameStarted = false;

        FindFirstObjectByType<BallController>().ResetBall();

        if (player != null)
        {
            player.GetComponent<Rigidbody>().linearVelocity = Vector3.zero;
            player.position = playerStart;
        }
        if (opponent != null)
        {
            opponent.GetComponent<Rigidbody>().linearVelocity = Vector3.zero;
            opponent.position = opponentStart;
        }
    }

    public void RestartMatch()
    {
        playerScore = 0;
        opponentScore = 0;
        matchOver = false;
        Time.timeScale = 1f;
        UpdateScoreUI();
        ResetRally();
    }

    string GetOppositeSide(string side) => side == "Player" ? "Opponent" : "Player";
}