using UnityEngine;

[CreateAssetMenu(fileName = "NewAnimalData", menuName = "ClickAndCare/Animal Data")]
public class AnimalData : ScriptableObject
{
    public string animalName;
    public int level;
    public Sprite sprite;
    public float pawsPerSecond;
    public int mergeCost;

    public AnimalData nextLevel;

    [TextArea(3, 5)]
    public string story;
}