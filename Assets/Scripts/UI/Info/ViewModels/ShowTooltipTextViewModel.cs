public class ShowTooltipTextViewModel : TextViewModel<TooltipModel>
{
    protected override string GetText()
    {
        return Model.TooltipText;
    }
}
