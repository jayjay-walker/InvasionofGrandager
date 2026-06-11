using UnityEngine;
using UnityEngine.UI;
using TMPro;

/// <summary>
/// Helper script to set up Card Selection UI structure in the scene.
/// This script creates the necessary UI hierarchy for card selection.
/// You can delete this after using it or keep it for reference.
/// </summary>
public class CardSelectionUISetup : MonoBehaviour
{
    [Tooltip("The main canvas that contains the card selection UI")]
    public Canvas mainCanvas;

    [Tooltip("The CardManager in your scene")]
    public CardManager cardManager;

    /// <summary>
    /// Call this method from the Editor to auto-setup the UI.
    /// This creates the proper hierarchy for card selection.
    /// </summary>
    public void SetupCardSelectionUI()
    {
        if (mainCanvas == null)
        {
            mainCanvas = FindFirstObjectByType<Canvas>();
            if (mainCanvas == null)
            {
                Debug.LogError("No Canvas found in scene! Please create a Canvas first.");
                return;
            }
        }

        if (cardManager == null)
        {
            cardManager = FindFirstObjectByType<CardManager>();
            if (cardManager == null)
            {
                Debug.LogError("No CardManager found in scene!");
                return;
            }
        }

        // Create CardSelectionUI Panel
        GameObject cardSelectionUIGo = new GameObject("CardSelectionUI");
        cardSelectionUIGo.transform.SetParent(mainCanvas.transform, false);
        Image panelImage = cardSelectionUIGo.AddComponent<Image>();
        panelImage.color = new Color(0, 0, 0, 0.8f); // Semi-transparent black background

        RectTransform panelRect = cardSelectionUIGo.GetComponent<RectTransform>();
        panelRect.anchorMin = Vector2.zero;
        panelRect.anchorMax = Vector2.one;
        panelRect.offsetMin = Vector2.zero;
        panelRect.offsetMax = Vector2.zero;

        // Create Title Text
        GameObject titleGo = new GameObject("Title");
        titleGo.transform.SetParent(cardSelectionUIGo.transform, false);
        TextMeshProUGUI titleText = titleGo.AddComponent<TextMeshProUGUI>();
        titleText.text = "SELECT A CARD";
        titleText.alignment = TextAlignmentOptions.Top;
        titleText.fontSize = 60;

        RectTransform titleRect = titleGo.GetComponent<RectTransform>();
        titleRect.anchoredPosition = new Vector2(0, -50);
        titleRect.sizeDelta = new Vector2(800, 100);

        // Create Card Position Containers
        Transform[] cardPositions = new Transform[3];
        Vector2[] positions = new Vector2[] { new Vector2(-400, -300), new Vector2(0, -300), new Vector2(400, -300) };

        for (int i = 0; i < 3; i++)
        {
            GameObject cardPosGo = new GameObject($"CardPosition{i + 1}");
            cardPosGo.transform.SetParent(cardSelectionUIGo.transform, false);

            RectTransform cardPosRect = cardPosGo.AddComponent<RectTransform>();
            cardPosRect.anchoredPosition = positions[i];
            cardPosRect.sizeDelta = new Vector2(200, 300);

            cardPositions[i] = cardPosGo.transform;
        }

        // Assign to CardManager
        cardManager.SetCardSelectionUI(cardSelectionUIGo, cardPositions[0], cardPositions[1], cardPositions[2]);

        Debug.Log("Card Selection UI setup complete! Remember to assign the Card.prefab to CardManager.");
    }
}
