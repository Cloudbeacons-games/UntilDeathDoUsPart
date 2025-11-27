using UnityEngine;

public class backgroundMoving : MonoBehaviour
{
    [SerializeField] private float speed = 2f;
    Vector3 startPos;
    float repeatHeight;
    void Start()
    {
        startPos=transform.position;
    }

    // Update is called once per frame
    void Update()
    {
        transform.Translate(Vector3.down*speed*Time.deltaTime);

        if(transform.position.y < -30)
            transform.position = startPos;
    }
}
