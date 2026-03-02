using UnityEngine;

public class Elevator : MonoBehaviour
{
    public float height = 5f;
    public float speed = 2f;

    private Vector3 startPos;
    private Vector3 endPos;
    private bool goingUp = true;

    void Start()
    {
        startPos = transform.position;
        endPos = startPos + Vector3.up * height;
    }

    void Update()
    {
        if (goingUp)
        {
            transform.position = Vector3.MoveTowards(transform.position, endPos, speed * Time.deltaTime);

            if (transform.position == endPos)
                goingUp = false;
        }
        else
        {
            transform.position = Vector3.MoveTowards(transform.position, startPos, speed * Time.deltaTime);

            if (transform.position == startPos)
                goingUp = true;
        }
    }
}
