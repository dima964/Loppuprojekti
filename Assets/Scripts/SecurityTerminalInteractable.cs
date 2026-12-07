using System.Diagnostics;
using TMPro;
using UnityEngine;

public class SecurityTerminalInteractable : Interactable
{
    [SerializeField] private TMP_Text terminalText;

    private int collectedCards = 0;
    private const int requiredCards = 3;
    private bool systemRestored = false;

    private void Start()
    {
        UpdateTerminal();
    }

    public bool AddCard()
    {
        if (!QuestManager.Instance.IsQuestActive(1))
            return false;

        if (collectedCards >= requiredCards)
            return false;

        collectedCards++;
        UpdateTerminal();

        return true;
    }

    private void UpdateTerminal()
    {
        if (terminalText == null)
            return;

        terminalText.text =
            "SECURITY SYSTEM: OFFLINE\n" +
            "Access cards: " + collectedCards + "/3\n" +
            "AUTHORIZATION REQUIRED";
    }

    public override void Interact()
    {
        if (!QuestManager.Instance.IsQuestActive(1))
            return;

        if (systemRestored)
            return;

        if (collectedCards < requiredCards)
        {
            UnityEngine.Debug.Log("Missing access cards!");
            return;
        }

        systemRestored = true;

        if (terminalText != null)
        {
            terminalText.text =
                "SECURITY SYSTEM: ONLINE\n" +
                "AUTHORIZATION ACCEPTED\n\n" +
                "WARNING: CONTAINMENT BREACH\n" +
                "SUBJECT STATUS: MISSING";
        }

        QuestManager.Instance.CompleteQuest(1);
    }
}