
using System.Collections;
using UnityEngine;

public class InteractionTestActions : MonoBehaviour
{
    private string lastMessage = "";
    public bool IsShowingMessage => !string.IsNullOrEmpty(lastMessage);
    private Coroutine messageRoutine;

    public void InspectBackpack()
    {
        ShowMessage("Backpack inspected!\nLockpick and note discovered.");
        Debug.Log("Backpack inspected! Lockpick and note discovered.");
    }

    public void OpenDoor()
    {
        ShowMessage("You tried to open the door!");
        Debug.Log("Door interaction triggered!");
    }

    private void ShowMessage(string message)
    {
        lastMessage = message;

        if (messageRoutine != null)
        {
            StopCoroutine(messageRoutine);
        }

        messageRoutine = StartCoroutine(ClearMessageAfterDelay());
    }

    private IEnumerator ClearMessageAfterDelay()
    {
        yield return new WaitForSeconds(3f);

        lastMessage = "";
        messageRoutine = null;
    }

    private void OnGUI()
    {
        if (string.IsNullOrEmpty(lastMessage)) return;

        GUIStyle style = new GUIStyle(GUI.skin.label);
        style.fontSize = 22;
        style.alignment = TextAnchor.MiddleCenter;
        style.normal.textColor = Color.white;

        GUI.Label(
          new Rect(0, 40, Screen.width, 60),
            lastMessage,
            style
        );
    }
}
