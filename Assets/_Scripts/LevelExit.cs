using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement; // SceneManager lives in this namespace

// LevelExit: the door at the end of a level. When Evren walks into it, the next
// level loads. Needs a Collider 2D with Is Trigger on the same GameObject. Only
// an object with the tag Player can open the door.
public class LevelExit : MonoBehaviour
{
    bool isLeaving; // true once Evren is on his way out: the door opens once
                    // Unity sends this message when another collider enters this trigger.

    [SerializeField] float levelLoadDelay = 1f;

    [SerializeField] AudioClip levelEndSFX;
    [SerializeField] float sfxVolume = 0.5f;

    void OnTriggerEnter2D(Collider2D other)
    { 
        if (!other.CompareTag("Player")) return; // only Evren leaves the level
        if (isLeaving) return; // his second collider, or a second visit: ignore it
        isLeaving = true;

        AudioSource.PlayClipAtPoint(levelEndSFX, gameObject.transform.position, sfxVolume);

        StartCoroutine(LoadNextLevel()); // start it, and carry on at once
    
}
    IEnumerator LoadNextLevel()
    {
        // Wait here for levelLoadDelay seconds; the game runs on meanwhile.
        yield return new WaitForSecondsRealtime(levelLoadDelay);

        FindAnyObjectByType<GameSession>().EndLevel();

        // The level that is playing now, and its number in the Scene List.
        int currentSceneIndex = SceneManager.GetActiveScene().buildIndex;
        SceneManager.LoadScene(currentSceneIndex + 1); // the next one in the list

        int nextSceneIndex = currentSceneIndex + 1;
        // The Scene List holds sceneCountInBuildSettings scenes, numbered from 0.
        // One past the last number? Then the game starts again at the first level.
        if (nextSceneIndex == SceneManager.sceneCountInBuildSettings)
        {
            nextSceneIndex = 0;
        }
        SceneManager.LoadScene(nextSceneIndex);
    }
}