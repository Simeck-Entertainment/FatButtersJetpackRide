public class FailMenuModel : EndLevelMenuModel
{
    private FailReason _failReason;
    public FailReason FailReason
    {
        get
        {
            return _failReason;
        }
        set
        {
            _failReason = value;
            Refresh();
        }
    }

    public override void ToLevelSelect()
    {
        collectibleData.BONES = collectibleData.BONES + NewBones;
        
        base.ToLevelSelect();
    }


    public override void ToDemoVideo()
    {
        collectibleData.BONES = collectibleData.BONES + NewBones;
        base.ToDemoVideo();
    }
}
public enum FailReason
{
    OneHitKill,
    NoHealth,
    NoFuel
}
