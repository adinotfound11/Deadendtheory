using UnityEngine;

// walk into the fuse to get it
public class Collectible : MonoBehaviour
{
    public float spinSpeed = 90;

    void Update()
    {
        transform.Rotate(0, spinSpeed * Time.deltaTime, 0);
    }

    // needs is trigger on the collider
    void OnTriggerEnter(Collider other)
    {
        // only the player can pick it up
        if (other.CompareTag("Player"))
        {
            // add the fuse and remove it
            GameManager.instance.CollectFuse();
            Destroy(gameObject);
        }
    }
}
