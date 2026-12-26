using System.Numerics;
using NaughtyAttributes;
using Unity.Cinemachine;

public class SetCameraDistanceAction : StoryActionBase
{        
    public CinemachineFollow cam;
    public float height;
    public float distance = 25;
    public override void Execute(StoryStepContext context)
    {
        cam.FollowOffset = new UnityEngine.Vector3(0f,height,distance * -1);
    }
}
