public class UnPauseGameAction : StoryActionBase
{
    public override void Execute(StoryStepContext context)
    {
        if (context?.Player == null) return;
        PauseUtility.Resume();
    }
}
