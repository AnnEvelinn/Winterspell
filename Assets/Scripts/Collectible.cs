using UnityEngine;

public class Collectible : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            if (GameManager.instance != null)
            {
                GameManager.instance.AddCollectible();
            }
            else
            {
                Debug.LogWarning("GameManager is missing from the Scene!");
            }

            Destroy(gameObject);
        }
    }
}