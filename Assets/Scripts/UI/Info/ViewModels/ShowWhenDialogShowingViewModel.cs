public class ShowWhenDialogMessageShowingViewModel : HideableViewModel<DialogModel>
{
    protected override bool IsVisible()
    {
        return Model.ShowingDialog;
    }
}
