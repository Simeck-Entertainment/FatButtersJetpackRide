public class PauseGameAction : StoryActionBase
{
    public override void Execute(StoryStepContext context)
    {
        if (context?.Player == null) return;
        PauseUtility.Pause();
    }
}
