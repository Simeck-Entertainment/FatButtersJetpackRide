public class FailureToDemoVideoButtonViewModel1 : ButtonViewModel<FailMenuModel>
{
    protected override void OnClick()
    {
        Model.ToDemoVideo();
    }
}
