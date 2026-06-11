using UnityEngine;

[CreateAssetMenu(fileName = "New Card", menuName = "Card")]

public class CardSO : ScriptableObject
{
    public Sprite cardImage; //image of card
    public string cardText; // text on card
    public CardEffect effectType; //the effect
    public float effectValue; //Value of effect
    public bool isUnique; //if the card can be picked multiple times
    public int unlockLevel; //locks card behind certain level
}

public enum CardEffect
{
    DamageIncrease,
    HealthIncrease,
    SpeedIncrease,
    AttackSpeedIncrease,
    AreaIncrease
}
