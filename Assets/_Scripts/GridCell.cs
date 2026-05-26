using UnityEngine;

public class GridCell : MonoBehaviour
{
    public AnimalView currentAnimal;

    public bool IsEmpty()
    {
        return currentAnimal == null;
    }

    public void SetAnimal(AnimalView animal)
    {
        currentAnimal = animal;
    }

    public void Clear()
    {
        currentAnimal = null;
    }
}