public class ShowDialogCharacterNameTextViewModel : TextViewModel<DialogModel>
{
    protected override string GetText()
    {
        return Model.Speaker;
    }
}
