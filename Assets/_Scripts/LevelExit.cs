using UnityEngine;
using UnityEngine.SceneManagement; // SceneManager lives in this namespace
// LevelExit: the door at the end of a level. When Evren walks into it, the next
// level loads. Needs a Collider 2D with Is Trigger on the same GameObject. Only
// an object with the tag Player can open the door.
public class LevelExit : MonoBehaviour
{
    bool isLeaving; // true once Evren is on his way out: the door opens once
                    // Unity sends this message when another collider enters this trigger.
    void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return; // only Evren leaves the level
        if (isLeaving) return; // his second collider, or a second visit: ignore it
        isLeaving = true;
        // The level that is playing now, and its number in the Scene List.
        int currentSceneIndex = SceneManager.GetActiveScene().buildIndex;
        SceneManager.LoadScene(currentSceneIndex + 1); // the next one in the list
    }
}