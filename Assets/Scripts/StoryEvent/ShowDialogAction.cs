using UnityEngine;

/// <summary>
/// Story action that displays a dialog box when the step is entered.
/// Pair with <see cref="CompletionType.AfterDialogDismissal"/> on the same step
/// so the story pauses until the player dismisses the dialog.
/// </summary>
public class ShowDialogAction : StoryActionBase
{
    [Tooltip("Title shown at the top of the dialog (optional).")]
    [SerializeField] private string title;

    [Tooltip("Speaker name shown above the dialog text.")]
    private string speaker => GibberishDialogLib.CharacterName;

    [Tooltip("The body text displayed in the dialog.")]
    [SerializeField, TextArea(3, 10)] private string dialogText = "...";
    [Header("Be sure to set the dialog details so that the voice engine knows which character and voice method to use.\nGibberishDialogLib is required while voiceClip overrides if available.")]
    [SerializeField] private CharacterDialogLibrary GibberishDialogLib;
    [SerializeField] private AudioClip voiceClip;

    public override void Execute(StoryStepContext context)
    {
        if (context?.UIManager == null) return;

        //turn into a rolling thing that shows each character in order later.
        context.UIManager.ShowDialog(title, speaker, dialogText);

        //execute the voice.

    }
}
