using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;

    public int keysCollected = 0;
    public int totalKeys = 5;

    public GameObject door;

    void Awake()
    {
        instance = this;
    }

    public void AddKey()
    {
        keysCollected++;

        Debug.Log("Keys: " + keysCollected);

        if (keysCollected >= totalKeys)
        {
            OpenDoor();
        }
    }

    void OpenDoor()
    {
        door.SetActive(false); 
        Debug.Log("Door opened!");
    }
}

