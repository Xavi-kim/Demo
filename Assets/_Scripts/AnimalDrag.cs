using UnityEngine;

public class AnimalDrag : MonoBehaviour
{
    private Camera mainCamera;
    private Vector3 offset;
    private Vector3 startPosition;

    private AnimalView animalView;

    void Awake()
    {
        mainCamera = Camera.main;
        animalView = GetComponent<AnimalView>();
    }

    void OnMouseDown()
    {
        startPosition = transform.position;

        Vector3 mouseWorld = mainCamera.ScreenToWorldPoint(Input.mousePosition);
        mouseWorld.z = transform.position.z;

        offset = transform.position - mouseWorld;
    }

    void OnMouseDrag()
    {
        Vector3 mouseWorld = mainCamera.ScreenToWorldPoint(Input.mousePosition);
        mouseWorld.z = transform.position.z;

        transform.position = mouseWorld + offset;
    }

    void OnMouseUp()
    {
        GridCell nearestCell = FindNearestCell();

        if (nearestCell == null)
        {
            transform.position = startPosition;
            return;
        }

        if (nearestCell.IsEmpty())
        {
            MoveToCell(nearestCell);
        }
        else
        {
            transform.position = startPosition;
        }
    }

    GridCell FindNearestCell()
    {
        GridCell[] cells = FindObjectsByType<GridCell>(FindObjectsInactive.Exclude, FindObjectsSortMode.None);

        GridCell nearest = null;
        float minDistance = 0.6f;

        foreach (GridCell cell in cells)
        {
            float distance = Vector3.Distance(transform.position, cell.transform.position);

            if (distance < minDistance)
            {
                minDistance = distance;
                nearest = cell;
            }
        }

        return nearest;
    }

    void MoveToCell(GridCell targetCell)
    {
        if (animalView.currentCell != null)
        {
            animalView.currentCell.Clear();
        }

        animalView.currentCell = targetCell;
        targetCell.SetAnimal(animalView);

        transform.position = targetCell.transform.position;
    }
}