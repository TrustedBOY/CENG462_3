using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement; // SceneManager lives in this namespace
// GameSession: what the game remembers from one level to the next: for now,
// Evren's lives. There is one GameSession in every level, but only one of them
// lives on: the first one keeps itself through every scene load, and each later
// copy removes itself (a singleton). Put the GameSession prefab at the top level
// of every level's Hierarchy.
public class GameSession : MonoBehaviour
{
    [SerializeField] int playerLives = 3; // lives at the start of a game
    [SerializeField] float deathDelay = 1f;
    [SerializeField] private int _bankedCoins = 0;


    private int _levelCoins = 0;


    [SerializeField] TMP_Text livesText;
    [SerializeField] TMP_Text coinsText;


    // Awake runs as soon as the object is created: before any Start.
    void Awake()
    {
        // How many GameSessions exist right now, this one included?
        int numGameSessions = FindObjectsByType<GameSession>(FindObjectsSortMode.None).Length;
        if (numGameSessions > 1)
        {
            Destroy(gameObject); // one is in charge already: this copy goes
        }
        else
        {
            UpdateUI();
            DontDestroyOnLoad(gameObject); // the first one: keep it when scenes load
        }
    }
    // PlayerMovement calls this when Evren is caught. Public, so that other classes can call it.
    public void ProcessPlayerDeath()
    {
        StartCoroutine(RestartAfterDelay()); // the GameSession waits, not Evren
    }

    IEnumerator RestartAfterDelay()
    {
        // Let the dying pose and the death kick play for a moment.
        yield return new WaitForSecondsRealtime(deathDelay);
        if (playerLives > 1)
        {        
            TakeLife(); // lives to spare: lose one and try the level again
        }
        else
        {
            ResetGameSession(); // that was the last one: the whole game again
        }
    }
    void TakeLife()
    {
        playerLives--;
        _levelCoins = 0;
        UpdateUI();

        // The same level again, from the start.
        int currentSceneIndex = SceneManager.GetActiveScene().buildIndex;
        SceneManager.LoadScene(currentSceneIndex);
    }

    public void AddCoin(int count = 1)
    {
        if (count > 0)
        {
            _levelCoins++;
            UpdateUI();
        }

        Debug.Log("level Coins " + _levelCoins + "\nBanked " + _bankedCoins);
    }

    public void EndLevel()
    {
        _bankedCoins += _levelCoins;
        _levelCoins = 0;
    }
    public bool CoinsToLive()
    {
        if (_bankedCoins >= 3)
        {
            _bankedCoins -= 3;
            playerLives += 1;
            UpdateUI();

            return true;
        }

        return false;
    }
    void UpdateUI()
    {
        livesText.text = playerLives.ToString();
        coinsText.text = (_bankedCoins + _levelCoins).ToString();
    }
    void ResetGameSession()
    {
        _bankedCoins = 0;
        _levelCoins = 0;

        SceneManager.LoadScene(0); // the first scene in the Scene List: Level1
        Destroy(gameObject); // a fresh GameSession, in Level1, takes over
    }
}
    