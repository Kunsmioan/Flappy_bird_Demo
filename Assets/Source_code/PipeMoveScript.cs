using UnityEngine;

public class PipeMoveScript : MonoBehaviour
{
    public float moveSpeed;
    public float deadZone = -45;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        transform.position += Vector3.left * moveSpeed * Time.deltaTime; //Time.deltaTime = khoảng thời gian(tính bằng giây) trôi qua giữa hai khung hình(frame) liên tiếp.

        if (transform.position.x < deadZone)
        {
            Debug.Log("Pipe Deleted"); 
            Destroy(gameObject); // use to delete game objects in unity, in here we delete the pipe object for optimization
        }
    }
}
