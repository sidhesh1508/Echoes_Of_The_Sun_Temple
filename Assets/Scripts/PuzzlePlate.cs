using UnityEngine;

public class PuzzlePlate : MonoBehaviour
{
    public int plateNumber;
    public GameObject puzzleGate;

    private static int nextPlate = 1;
    private static bool isSolved = false;

    private void OnTriggerEnter(Collider other)
    {
        Debug.Log($"{name} detected {other.name}");

        if (other.GetComponentInParent<CharacterController>() == null)
        {
            Debug.Log("Ignored: no CharacterController found.");
            return;
        }

        if (isSolved)
            return;

        if (plateNumber != nextPlate)
        {
            nextPlate = 1;
            Debug.Log($"Wrong order. Step on PuzzlePlate1 next. This plate is number {plateNumber}.");
            return;
        }

        Debug.Log($"Correct! Plate {plateNumber} activated.");
        nextPlate++;

        if (nextPlate <= 3)
            return;

        isSolved = true;

        if (puzzleGate != null)
            puzzleGate.SetActive(false);

        if (GameManager.Instance != null)
            GameManager.Instance.MarkPuzzleSolved();

        Debug.Log("Puzzle solved! The statue gate opened.");
    }
}