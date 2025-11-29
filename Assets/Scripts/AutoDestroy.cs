using UnityEngine;

public class AutoDestroy : MonoBehaviour
{
    public float lifetime = 1f; // Thời gian tồn tại trước khi tự huỷ (giây)

    void Start()
    {
        Destroy(gameObject, lifetime);
    }

    void Update()
    {
        transform.position = transform.position; // giữ cố định mỗi frame
    }

}
