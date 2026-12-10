using UnityEngine;

public class FinalRoom : MonoBehaviour
{
    [SerializeField]
    private Enemy[] enemies;

    [SerializeField]
    private Door exitDoor;

    private bool finished = false;

    void Update()
    {
        if (!finished && AllEnemiesDead())
        {
            finished = true;
            exitDoor.ToggleDoor(true);
        }
    }

    private bool AllEnemiesDead()
    {
        foreach (Enemy enemy in enemies)
        {
            if (enemy != null)
            {
                return false;
            }
        }
        return true;
    }
}
