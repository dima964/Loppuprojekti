using UnityEngine;

public class ResearchDocumentInteractable : Interactable
{
    [Header("Document Settings")]
    [SerializeField] private int documentID;

    [SerializeField] private string documentTitle;

    [TextArea(8, 20)]
    [SerializeField] private string documentBody;

    [Header("Manager")]
    [SerializeField]
    private ResearchInvestigationManager investigationManager;

    public override void Interact()
    {
        if (QuestManager.Instance == null)
            return;

        if (!QuestManager.Instance.IsQuestActive(3))
            return;

        if (investigationManager == null)
            return;

        investigationManager.OpenDocument(
            documentID,
            documentTitle,
            documentBody
        );
    }
}