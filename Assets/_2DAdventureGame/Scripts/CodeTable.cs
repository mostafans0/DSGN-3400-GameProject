using UnityEngine;
using UnityEngine.InputSystem;

public class CodeTable : MonoBehaviour
{
    [Range(0, 2)]
    public int tableIndex = 0; // 0 = Table 1 (61----), 1 = Table 2 (--47--), 2 = Table 3 (----03)

    bool playerInRange = false;
    bool showingClue = false;

    void Update()
    {
        if (!playerInRange) return;

        bool interactPressed =
            (Keyboard.current != null && Keyboard.current.eKey.wasPressedThisFrame) ||
            (Gamepad.current != null && Gamepad.current.buttonSouth.wasPressedThisFrame);

        if (interactPressed && Level1PuzzleManager.instance != null)
        {
            showingClue = !showingClue;

            if (showingClue)
            {
                Level1PuzzleManager.instance.HideMessage();
                Level1PuzzleManager.instance.ShowClueImage(tableIndex);
            }
            else
            {
                Level1PuzzleManager.instance.HideClueImage();
                Level1PuzzleManager.instance.ShowMessage($"Table {tableIndex + 1}", "Press [E] to inspect the table.");
            }
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.GetComponent<PlayerController>() != null)
        {
            playerInRange = true;
            showingClue = false;
            if (Level1PuzzleManager.instance != null)
                Level1PuzzleManager.instance.ShowMessage($"Table {tableIndex + 1}", "Press [E] to inspect the table.");
        }
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.GetComponent<PlayerController>() != null)
        {
            playerInRange = false;
            showingClue = false;
            if (Level1PuzzleManager.instance != null)
            {
                Level1PuzzleManager.instance.HideMessage();
                Level1PuzzleManager.instance.HideClueImage();
            }
        }
    }
}