using System.Collections;
using UnityEngine;
using UnityEngine.Events;

/// <summary>
/// Model for a modal dialog box shown during story sequences.
/// Follows the same Model/ViewModel pattern as <see cref="InfoModel"/>.
/// </summary>
public class TooltipModel : Model
{
    [Header("Default duration the dialog auto-dismisses after (0 = wait for user input).")]
    [SerializeField] private float autoDismissDuration = 0f;

    private string _title;
    public string Title
    {
        get => _title;
        set { _title = value; Refresh(); }
    }

    private string _tooltipText;
    public string TooltipText
    {
        get => _tooltipText;
        set { _tooltipText = value; Refresh(); }
    }

    private bool _showingTooltip;
    public bool ShowingTooltip
    {
        get => _showingTooltip;
        set { _showingTooltip = value; Refresh(); }
    }


    /// Invoked when the dialog is dismissed by the user (Continue button) or auto-dismiss timer.
    public UnityEvent OnTooltipDismissed { get; } = new UnityEvent();


    /// Shows the dialog with the given content.
    public void ShowTooltip(string title, string dialogText)
    {
        _title = title;
        _tooltipText = dialogText;
        _showingTooltip = true;

        if (autoDismissDuration > 0f)
        {
            StartCoroutine(AutoDismissAfterDelay(autoDismissDuration));
        }
        else
        {
            Refresh();
        }
    }


    /// Hides the dialog and notifies listeners that it was dismissed.

public void HideTooltip()
{
    if (!_showingTooltip) return;

    _showingTooltip = false;
    Refresh();
    OnTooltipDismissed?.Invoke();
    GameplaySignal.Raise(SignalId.TooltipDismissed);
}


    private IEnumerator AutoDismissAfterDelay(float delay)
    {
        yield return new WaitForSeconds(delay);
        HideTooltip();
    }
}
