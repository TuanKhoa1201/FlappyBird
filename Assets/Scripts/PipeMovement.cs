using UnityEngine;

public class PipeMovement : MonoBehaviour
{
    public float speed = 2f;

    void Update()
    {
        // Di chuyển ống sang trái
        transform.position += Vector3.left * speed * Time.deltaTime;

        // Nếu ống ra khỏi màn hình thì tự hủy
        if (transform.position.x < -15f)
        {
            Destroy(gameObject);
        }
    }
}
