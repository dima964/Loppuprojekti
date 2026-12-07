using UnityEngine;

public class AccessCardInteractable : Interactable
{
    [SerializeField]
    private SecurityTerminalInteractable securityTerminal;

    public override void Interact()
    {
        if (!QuestManager.Instance.IsQuestActive(1))
            return;

        if (securityTerminal == null)
            return;

        if (securityTerminal.AddCard())
        {
            gameObject.SetActive(false);
        }
    }
}