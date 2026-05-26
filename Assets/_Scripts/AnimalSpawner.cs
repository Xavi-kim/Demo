using UnityEngine;
using System.Collections;

public class AnimalSpawner : MonoBehaviour
{
    [Header("Prefabs")]
    public GameObject animalPrefab;

    [Header("Test Data")]
    public AnimalData testAnimal;

    private GridCell[] cells;

    IEnumerator Start()
    {
        yield return null;

        cells = FindObjectsByType<GridCell>();

        if (cells.Length < 2)
        {
            Debug.LogError("Нужно минимум 2 GridCell для теста merge.");
            yield break;
        }

        if (animalPrefab == null)
        {
            Debug.LogError("Animal Prefab не назначен.");
            yield break;
        }

        if (testAnimal == null)
        {
            Debug.LogError("Test Animal не назначен.");
            yield break;
        }

        SpawnAnimalInCell(cells[0], testAnimal);
        SpawnAnimalInCell(cells[1], testAnimal);
    }

    void SpawnAnimalInCell(GridCell targetCell, AnimalData data)
    {
        GameObject animalObj = Instantiate(
            animalPrefab,
            targetCell.transform.position,
            Quaternion.identity
        );

        AnimalView animal = animalObj.GetComponent<AnimalView>();

        animal.Setup(data);
        animal.currentCell = targetCell;

        targetCell.SetAnimal(animal);
    }
}