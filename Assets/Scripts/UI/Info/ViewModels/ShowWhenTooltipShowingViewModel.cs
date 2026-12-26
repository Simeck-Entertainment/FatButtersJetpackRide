public class ShowWhenTooltipMessageShowingViewModel : HideableViewModel<TooltipModel>
{
    protected override bool IsVisible()
    {
        return Model.ShowingTooltip;
    }
}
