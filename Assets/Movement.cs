using UnityEngine;

public class Movement : MonoBehaviour
{
    public float speed = 5f;

    void Update()
    {
        float MoveX = Input.GetAxis("Horizontal") * speed * Time.deltaTime;
        float MoveZ = Input.GetAxis("Vertical") * speed * Time.deltaTime;

        Vector3 movement = new Vector3(MoveX, 0f, MoveZ);
        transform.Translate(movement * speed * Time.deltaTime);
    }
}

