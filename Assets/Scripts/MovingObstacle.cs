using TMPro;
using UnityEngine;
using UnityEngine.UIElements;

public class MovingObstacle : MonoBehaviour
{
    [SerializeField] private Transform p_start;
    [SerializeField] private Transform p_end;
    [SerializeField] private float p_speed = 5;

    private Transform p_target;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        p_target = p_start;
    }

    // Update is called once per frame
    void Update()
    {
        transform.position = Vector2.MoveTowards(transform.position, p_target.position, p_speed * Time.deltaTime);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("MovingObstacleWaypoint"))
        {
            ChangeTarget();
        }
    }
    
    void ChangeTarget()
    {
        if (p_target == p_end)
        {
            p_target = p_start;
        }
        else
        {
            p_target = p_end;
        }
    }
}
