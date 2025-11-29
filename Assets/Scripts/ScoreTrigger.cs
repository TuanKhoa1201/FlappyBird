using UnityEngine;

public class ScoreTrigger : MonoBehaviour
{
    private bool scored = false;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (scored) return;

        if (other.CompareTag("Player")) // Đảm bảo chim có Tag là "Player"
        {
            scored = true;

            if (GameManager.instance != null)
            {
                GameManager.instance.IncreaseScore();
            }
        }
    }
}
