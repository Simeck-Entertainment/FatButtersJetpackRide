using System.Collections;
using UnityEngine;
using UnityEngine.Events;

/// <summary>
/// Model for a modal dialog box shown during story sequences.
/// Follows the same Model/ViewModel pattern as <see cref="InfoModel"/>.
/// </summary>
public class DialogModel : Model
{
    [Header("Default duration the dialog auto-dismisses after (0 = wait for user input).")]
    [SerializeField] private float autoDismissDuration = 0f;

    private string _title;
    public string Title
    {
        get => _title;
        set { _title = value; Refresh(); }
    }

    private string _speaker;
    public string Speaker
    {
        get => _speaker;
        set { _speaker = value; Refresh(); }
    }

    private string _dialogText;
    public string DialogText
    {
        get => _dialogText;
        set { _dialogText = value; Refresh(); }
    }

    private bool _showingDialog;
    public bool ShowingDialog
    {
        get => _showingDialog;
        set { _showingDialog = value; Refresh(); }
    }


    /// Invoked when the dialog is dismissed by the user (Continue button) or auto-dismiss timer.
    public UnityEvent OnDialogDismissed { get; } = new UnityEvent();


    /// Shows the dialog with the given content.
    public void ShowDialog(string title, string speaker, string dialogText)
    {
        _title = title;
        _speaker = speaker;
        _dialogText = dialogText;
        _showingDialog = true;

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

public void HideDialog()
{
    if (!_showingDialog) return;

    _showingDialog = false;
    Refresh();
    OnDialogDismissed?.Invoke();
    GameplaySignal.Raise(SignalId.DialogDismissed);
}


    private IEnumerator AutoDismissAfterDelay(float delay)
    {
        yield return new WaitForSeconds(delay);
        HideDialog();
    }
}
