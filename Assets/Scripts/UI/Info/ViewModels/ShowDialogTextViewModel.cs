public class ShowDialogTextViewModel : TextViewModel<DialogModel>
{
    protected override string GetText()
    {
        return Model.DialogText;
    }
}
