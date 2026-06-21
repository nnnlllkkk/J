using UnityEngine;

public class Key : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        Debug.Log("Collision with: " + other.name);

        if (other.CompareTag("Player"))
        {
            Debug.Log("KEY PICKED");

            GameManager.instance.AddKey();
            Destroy(gameObject);
        }
    }
}

