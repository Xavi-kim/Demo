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

        cells = FindObjectsByType<GridCell>(FindObjectsInactive.Exclude, FindObjectsSortMode.None);

        if (cells.Length == 0)
        {
            Debug.LogError("GridCell не найдены. ѕроверь GridManager и prefab GridCell.");
            yield break;
        }

        if (animalPrefab == null)
        {
            Debug.LogError("Animal Prefab не назначен в Inspector.");
            yield break;
        }

        if (testAnimal == null)
        {
            Debug.LogError("Test Animal не назначен в Inspector.");
            yield break;
        }

        SpawnAnimalInFirstCell();
    }

    void SpawnAnimalInFirstCell()
    {
        GridCell targetCell = cells[0];

        GameObject animalObj = Instantiate(
            animalPrefab,
            targetCell.transform.position,
            Quaternion.identity
        );

        AnimalView animal = animalObj.GetComponent<AnimalView>();

        animal.Setup(testAnimal);
        animal.currentCell = targetCell;

        targetCell.SetAnimal(animal);
    }
}