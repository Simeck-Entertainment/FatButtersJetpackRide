using UnityEngine;

public class ScreamBubbleZtickToDepth : MonoBehaviour
{
    [System.NonSerialized] public float depth;
    // Update is called once per frame
    void Start()
    {
        depth = transform.position.z;
    }
    void Update()
    {
        transform.position = new Vector3(transform.position.x,transform.position.y,depth);
    }
}
