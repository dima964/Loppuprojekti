using System.Collections.Generic;
using System.Diagnostics;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class ResearchInvestigationManager : MonoBehaviour
{
    [Header("Document UI")]
    [SerializeField] private GameObject documentPanel;
    [SerializeField] private TMP_Text documentTitle;
    [SerializeField] private TMP_Text documentBody;
    [SerializeField] private TMP_Text progressText;
    [SerializeField] private ScrollRect documentScroll;

    [Header("Player Controls")]
    [SerializeField] private Behaviour playerController;

    private const int QuestIndex = 3;
    private const int RequiredDocuments = 3;

    private HashSet<int> readDocuments = new HashSet<int>();

    private bool isOpen;
    private bool playerWasEnabled;
    private bool previousCursorVisible;
    private CursorLockMode previousCursorLock;

    private void Start()
    {
        if (documentPanel != null)
            documentPanel.SetActive(false);

        UpdateProgress();
    }

    private void Update()
    {
        if (!isOpen)
            return;

        if (Keyboard.current != null &&
            Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            CloseDocument();
        }
    }

    public void OpenDocument(
        int documentID,
        string title,
        string body)
    {
        if (isOpen)
            return;

        if (QuestManager.Instance == null)
            return;

        if (!QuestManager.Instance.IsQuestActive(QuestIndex))
            return;

        if (documentPanel == null ||
            documentTitle == null ||
            documentBody == null)
        {
            UnityEngine.Debug.LogError(
                "Document UI references are missing!"
            );
            return;
        }

        isOpen = true;

        // Update document content.
        documentTitle.text = title;
        documentBody.text = body;

        // Count each unique document only once.
        readDocuments.Add(documentID);

        UpdateProgress();

        // Save the previous cursor state.
        previousCursorLock = Cursor.lockState;
        previousCursorVisible = Cursor.visible;

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        // Disable player movement.
        if (playerController != null)
        {
            playerWasEnabled = playerController.enabled;
            playerController.enabled = false;
        }

        // Open the document panel.
        documentPanel.SetActive(true);

        // Update text and scrolling layout.
        documentBody.ForceMeshUpdate();

        Canvas.ForceUpdateCanvases();

        if (documentScroll != null)
        {
            if (documentScroll.content != null)
            {
                LayoutRebuilder.ForceRebuildLayoutImmediate(
                    documentScroll.content
                );
            }

            Canvas.ForceUpdateCanvases();

            // Reset scrolling to the top.
            documentScroll.StopMovement();
            documentScroll.verticalNormalizedPosition = 1f;
        }
    }

    public void CloseDocument()
    {
        if (!isOpen)
            return;

        // Stop scrolling.
        if (documentScroll != null)
            documentScroll.StopMovement();

        // Hide the document panel.
        documentPanel.SetActive(false);

        // Restore cursor settings.
        Cursor.lockState = previousCursorLock;
        Cursor.visible = previousCursorVisible;

        // Restore player movement.
        if (playerController != null)
        {
            playerController.enabled = playerWasEnabled;
        }

        isOpen = false;

        // Complete Day 4 after reading all documents.
        if (readDocuments.Count >= RequiredDocuments)
        {
            if (QuestManager.Instance != null)
            {
                QuestManager.Instance.CompleteQuest(QuestIndex);
            }
        }
    }

    private void UpdateProgress()
    {
        if (progressText != null)
        {
            progressText.text =
                $"Documents read: {readDocuments.Count}/{RequiredDocuments}";
        }
    }
}