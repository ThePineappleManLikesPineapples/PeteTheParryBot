using JetBrains.Annotations;
using UnityEngine;
using System.Collections;
using UnityEngine.SearchService;

public class SimpleMove : MonoBehaviour
{
    public float speed;
    // Update is called once per frame
    public Vector3 MoveToObject = Vector2.zero;
    private void Awake()
    {
        float posX = Random.Range(-500, 500) / 100;
        MoveToObject = new Vector3 (posX, Package.Instance.transform.position.y, 0);
        float rotation = Random.Range(0, 360);    }
    void Update()
    {
        transform.position = Vector2.MoveTowards(transform.position, MoveToObject, speed * Time.deltaTime);
        if (transform.position == MoveToObject)
        {
            Package.Instance.DamagePackage();
            Destroy(gameObject);
        }
    }
}
