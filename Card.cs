using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

public class Card : MonoBehaviour, IPointerClickHandler
{
    [SerializeField] private SpriteRenderer cardImageRenderer;
    [SerializeField] private TextMeshPro cardTextRenderer;

    private CardSO cardInfo;

    private void Start()
    {
        Debug.Log("Card: Start() called for card: " + (cardInfo != null ? cardInfo.cardText : "NULL"));
    }

    public void Setup(CardSO card)
    {
        Debug.Log("Card: Setup() called with card: " + card.cardText);
        cardInfo = card;

        if (cardImageRenderer != null)
            cardImageRenderer.sprite = card.cardImage;
        else
            Debug.LogError("Card: cardImageRenderer is NULL!");

        if (cardTextRenderer != null)
            cardTextRenderer.text = card.cardText;
        else
            Debug.LogError("Card: cardTextRenderer is NULL!");
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        Debug.Log("Card: OnPointerClick() detected!");
        OnCardClicked();
    }

    private void OnCardClicked()
    {
        if (cardInfo == null)
        {
            Debug.LogError("Card: OnCardClicked() called but cardInfo is NULL!");
            return;
        }

        Debug.Log("Card Clicked: " + cardInfo.cardText);

        if (CardManager.Instance != null)
            CardManager.Instance.SelectCard(cardInfo);
        else
            Debug.LogError("Card: CardManager.Instance is NULL!");
    }
}
