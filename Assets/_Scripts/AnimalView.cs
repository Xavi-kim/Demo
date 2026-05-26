using UnityEngine;

public class AnimalView : MonoBehaviour
{
    public AnimalData data;
    public GridCell currentCell;

    private SpriteRenderer spriteRenderer;

    void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    public void Setup(AnimalData animalData)
    {
        data = animalData;

        if (data.sprite != null)
        {
            spriteRenderer.sprite = data.sprite;
        }

        gameObject.name = data.animalName;
    }
}