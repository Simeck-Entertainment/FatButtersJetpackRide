public class ShowIfCorgiSenseEnabled : HideableViewModel<GameplayUIModel>
{
    protected override bool IsVisible()
    {
        if(Model.demoMode)
        {
            return Model.demoModeBeaten;
        }
        return Model.CorgiSenseEnabled;
    }
}
