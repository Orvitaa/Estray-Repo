using UnityEngine;
using UnityEngine.Rendering;

public class LoopMove : MonoBehaviour
{
    private Vector2 startPos;
    private float width;
    public float spd;
    private float distance;

    private void Start()
    {
        width = GetComponent<SpriteRenderer>().bounds.size.x;
        startPos = transform.position;
    }

    private void Update()
    {
        if (distance < width / 2)
        {
            distance += spd * Time.deltaTime;
            transform.position -= new Vector3(spd * Time.deltaTime, 0, 0);
        }
        else
        {
            distance = 0;
            transform.position = startPos;
        }
    }
}
