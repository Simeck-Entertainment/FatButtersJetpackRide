public class SuccessToDemoVideoButtonViewModel : ButtonViewModel<SuccessMenuModel>
{
    protected override void OnClick()
    {
        Model.ToDemoVideo();
    }
}
