using UnityEngine;

public class EvacuationInteractable : Interactable
{
    
    [SerializeField] private EvacuationInteractable terminal;

    private bool evacuationStarted;

    public override void Interact()
    {
        QuestManager quests = QuestManager.Instance;

        if (quests == null || !quests.IsQuestActive(4))
            return;

        if (terminal == null)
        {
            // The player pressed E on the terminal.
            evacuationStarted = true;
            return;
        }

        // The player pressed E on the hatch.
        if (terminal.evacuationStarted)
            quests.CompleteQuest(4);
    }
}