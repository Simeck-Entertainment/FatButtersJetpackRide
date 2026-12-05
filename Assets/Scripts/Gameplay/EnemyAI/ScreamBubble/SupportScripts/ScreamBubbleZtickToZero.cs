using UnityEngine;

public class ScreamBubbleZtickToZero : MonoBehaviour
{

    // Update is called once per frame
    void Update()
    {
        transform.position = new Vector3(transform.position.x,transform.position.y,0.0f);
    }
}
