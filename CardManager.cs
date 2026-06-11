using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardManager : MonoBehaviour
{
    [SerializeField] private GameObject cardSelectionUI;
    [SerializeField] private GameObject cardPrefab;
    [SerializeField] private Transform cardPositionOne;
    [SerializeField] private Transform cardPositionTwo;
    [SerializeField] private Transform cardPositionThree;
    [SerializeField] private List<CardSO> deck;
    [SerializeField] private float uiShowDelay = 0.1f; // Small delay before showing UI

    private GameObject cardOne, cardTwo, cardThree;

    private List<CardSO> alreadySelectedCards = new List<CardSO>();

    public static CardManager Instance;

    private void Awake()
    {
        Instance = this;

        if (GameManager.instance != null)
            GameManager.instance.OnStateChanged += HandleGameStateChanged;

        // Validate setup
        ValidateSetup();
    }

    private void OnDisable()
    {
        if (GameManager.instance != null)
            GameManager.instance.OnStateChanged -= HandleGameStateChanged;
    }

    private void ValidateSetup()
    {
        if (cardSelectionUI == null)
        {
            // Try to auto-find the card selection UI
            cardSelectionUI = GameObject.Find("CardSelectionUI");
            if (cardSelectionUI == null)
                cardSelectionUI = GameObject.Find("CardSelection");
            if (cardSelectionUI == null)
                cardSelectionUI = GameObject.Find("CardPanel");
            if (cardSelectionUI == null)
                cardSelectionUI = GameObject.Find("CardSelectPanel");

            if (cardSelectionUI == null)
                Debug.LogError("CardManager: cardSelectionUI is not assigned and could not be auto-found! Please assign it in the Inspector or create a GameObject named 'CardSelectionUI', 'CardSelection', 'CardPanel', or 'CardSelectPanel'");
            else
                Debug.Log("CardManager: cardSelectionUI auto-found!");
        }

        if (cardPrefab == null)
            Debug.LogError("CardManager: cardPrefab is not assigned!");
        if (cardPositionOne == null || cardPositionTwo == null || cardPositionThree == null)
            Debug.LogError("CardManager: Not all card positions are assigned!");
        if (deck == null || deck.Count == 0)
            Debug.LogError("CardManager: deck is empty or not assigned!");
    }

    public void SetCardSelectionUI(GameObject ui, Transform pos1, Transform pos2, Transform pos3)
    {
        cardSelectionUI = ui;
        cardPositionOne = pos1;
        cardPositionTwo = pos2;
        cardPositionThree = pos3;
    }

    private void HandleGameStateChanged(GameManager.GameState state)
    {
        Debug.Log($"CardManager: HandleGameStateChanged() called with state: {state}");

        if (state == GameManager.GameState.CardSelection)
        {
            Debug.Log("CardManager: Entering CardSelection state, randomizing cards...");
            RandomizeNewCards();
            // Show UI with a small delay to ensure smooth transition
            StartCoroutine(ShowCardSelectionWithDelay(uiShowDelay));
        }
    }

    private IEnumerator ShowCardSelectionWithDelay(float delay)
    {
        // Allow one frame for the game state change to fully process
        yield return new WaitForSecondsRealtime(delay);
        ShowCardSelection();
    }

    private void RandomizeNewCards()
    {
        Debug.Log("CardManager: RandomizeNewCards() called");

        // Destroy old cards
        if (cardOne != null) Destroy(cardOne);
        if (cardTwo != null) Destroy(cardTwo);
        if (cardThree != null) Destroy(cardThree);

        List<CardSO> availableCards = new List<CardSO>(deck);
        Debug.Log($"CardManager: Total deck size: {deck.Count}, Available cards before filtering: {availableCards.Count}");

        // Remove cards that cannot appear again
        availableCards.RemoveAll(card =>
            card.isUnique && alreadySelectedCards.Contains(card)
         || card.unlockLevel > GameManager.instance.GetCurrentLevel()
        );

        Debug.Log($"CardManager: Available cards after filtering: {availableCards.Count}");

        if (availableCards.Count < 3)
        {
            Debug.LogError("CardManager: Not enough available cards! Need 3, have " + availableCards.Count);
            return;
        }

        // Randomize 3 unique cards
        List<CardSO> randomizedCards = new List<CardSO>();

        while (randomizedCards.Count < 3)
        {
            CardSO randomCard = availableCards[Random.Range(0, availableCards.Count)];

            if (!randomizedCards.Contains(randomCard))
            {
                randomizedCards.Add(randomCard);
            }
        }

        Debug.Log("CardManager: Randomized 3 cards, instantiating...");

        // Instantiate cards
        cardOne = InstantiateCard(randomizedCards[0], cardPositionOne);
        cardTwo = InstantiateCard(randomizedCards[1], cardPositionTwo);
        cardThree = InstantiateCard(randomizedCards[2], cardPositionThree);

        Debug.Log("CardManager: Cards instantiated successfully");
    }

    private GameObject InstantiateCard(CardSO cardSO, Transform position)
    {
        Debug.Log($"CardManager: InstantiateCard() called for card: {cardSO.cardText} at position: {position.name}");

        GameObject cardGo = Instantiate(cardPrefab, position.position, Quaternion.identity, position);
        Card card = cardGo.GetComponent<Card>();

        if (card == null)
        {
            Debug.LogError("CardManager: Card prefab does not have Card script attached!");
            return cardGo;
        }

        card.Setup(cardSO);
        Debug.Log($"CardManager: Card {cardSO.cardText} instantiated and setup complete");

        return cardGo;
    }

    public void SelectCard(CardSO selectedCard)
    {
        Debug.Log($"CardManager: SelectCard() called for: {selectedCard.cardText}");

        if (!alreadySelectedCards.Contains(selectedCard))
        {
            alreadySelectedCards.Add(selectedCard);
            Debug.Log($"CardManager: Card added to selected list. Total selected: {alreadySelectedCards.Count}");
        }

        // APPLY CARD EFFECT TO PLAYER STATS
        if (PlayerStats.Instance != null)
        {
            PlayerStats.Instance.ApplyCardEffect(selectedCard);
            Debug.Log($"CardManager: Card effect applied to player: {selectedCard.effectType}");
        }
        else
        {
            Debug.LogError("CardManager: PlayerStats.Instance is NULL! Card effect not applied!");
        }

        Debug.Log("CardManager: Changing state to Playing");
        GameManager.instance.ChangeState(GameManager.GameState.Playing);
    }

    public void ShowCardSelection()
    {
        Debug.Log($"CardManager: ShowCardSelection() called. cardSelectionUI is null: {cardSelectionUI == null}");

        if (cardSelectionUI == null)
        {
            // Try one more time to find it
            Debug.Log("CardManager: cardSelectionUI is null, attempting auto-find...");
            ValidateSetup();
        }

        if (cardSelectionUI != null)
        {
            cardSelectionUI.SetActive(true);
            Debug.Log($"CardManager: cardSelectionUI activated. Is active: {cardSelectionUI.activeSelf}");

            // Check if it has a Canvas
            Canvas canvas = cardSelectionUI.GetComponent<Canvas>();
            if (canvas != null)
            {
                Debug.Log($"CardManager: Canvas found. Render mode: {canvas.renderMode}, Sorting Order: {canvas.sortingOrder}");
            }

            // Check for CanvasGroup to ensure it's visible
            CanvasGroup canvasGroup = cardSelectionUI.GetComponent<CanvasGroup>();
            if (canvasGroup != null)
            {
                canvasGroup.alpha = 1f;
                canvasGroup.blocksRaycasts = true;
                canvasGroup.interactable = true;
                Debug.Log("CardManager: CanvasGroup configured for visibility");
            }
        }
        else
        {
            Debug.LogError("CardManager: cardSelectionUI is null! Cannot show card selection. Please create a GameObject named 'CardSelectionUI' and assign it.");
        }
    }

    public void HideCardSelection()
    {
        Debug.Log($"CardManager: HideCardSelection() called. cardSelectionUI is null: {cardSelectionUI == null}");
        if (cardSelectionUI != null)
        {
            cardSelectionUI.SetActive(false);
            Debug.Log($"CardManager: cardSelectionUI deactivated. Is active: {cardSelectionUI.activeSelf}");
        }
    }
}
