
public class ToDemoVideoButtonViewModel : ButtonViewModel<SettingsMenuModel>
{
    protected override void OnClick()
    {
        Model.ToDemoVideo();
    }
}
