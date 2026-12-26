using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Story action that displays a tooltip box when the step is entered.
/// Pair with <see cref="CompletionType.AfterTooltipDismissal"/> on the same step
/// so the story pauses until the player dismisses the tooltip.
/// </summary>
public class ShowTooltipAction : StoryActionBase
{
    [Tooltip("Title shown at the top of the tooltip (optional).")]
    [SerializeField] private string title;

    [Tooltip("The body text displayed in the tooltip.")]
    [SerializeField, TextArea(3, 10)] private string tooltipText = "...";

    private Transform playerTransform;


    public override void Execute(StoryStepContext context)
    {
        if (context?.UIManager == null) return;

        // Show the tooltip box
        context.UIManager.ShowTooltip(title, tooltipText);

    }
}
