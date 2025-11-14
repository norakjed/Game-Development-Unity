using UnityEngine;

public class DoorManager : MonoBehaviour
{
    public DoorScript[] doors;

    void Start()
    {
        // Close all doors first
        foreach (DoorScript door in doors)
        {
            door.isPassable = false;
        }

        // Randomly choose one door to be passable
        int randomIndex = Random.Range(0, doors.Length);
        doors[randomIndex].isPassable = true;

        Debug.Log($"{doors[randomIndex].name} is the correct door!");
    }
}
