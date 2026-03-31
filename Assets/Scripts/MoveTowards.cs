using UnityEngine;

public class MoveTowards : MonoBehaviour
{
    public GameObject MoveTowardsObject; 
    public float handspeed;
    private float speed;
    void Update()
    {
        speed = handspeed * Vector2.Distance(transform.position, MoveTowardsObject.transform.position);
        transform.position = Vector2.MoveTowards(transform.position, MoveTowardsObject.transform.position, speed * Time.deltaTime);
    }
}
