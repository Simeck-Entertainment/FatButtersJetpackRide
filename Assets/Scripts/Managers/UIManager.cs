using System.Collections;
using UnityEngine;

public class UIManager : MonoBehaviour
{
    [SerializeField] private GameplayUIModel gameplayUI;
    [SerializeField] private FailMenuModel failMenu;
    [SerializeField] private SuccessMenuModel successMenu;
    [SerializeField] private InfoModel infoMenu;
    [SerializeField] private DialogModel dialogMenu;
    [SerializeField] private TooltipModel tooltipMenu;

    public FailReason FailReason { get; set; }

    private GameplayUIState CurrentState
    {
        get
        {
            return gameplayUI.UIState;
        }
        set
        {
            gameplayUI.UIState = value;
        }
    }

    public void ActivateHurt()
    {
        gameplayUI.IsRunningHurt = true;
    }

    public void SetBallGlowActive(bool active)
    {
        gameplayUI.BallActive = active;
    }

    public void SetBallGlowColor(Color color)
    {
        gameplayUI.GlowColor = color;
    }

    public void SetEndLevelStats(int newbones)
    {
        successMenu.NewBones = newbones;
    }

    public void ActivateWinMenu()
    {
        CurrentState = GameplayUIState.Success;
    }

    public void ActivateFailMenu()
    {
        failMenu.FailReason = FailReason;
        CurrentState = GameplayUIState.Fail;
    }

    public void ShowInfoText(string text, EditorLocalTransform arrowTransform = default, bool showArrow = false)
    {
        infoMenu.ShowMessage(text, arrowTransform, showArrow);
    }

    /// Shows a modal dialog box with the given content.
    public void ShowDialog(string title, string speaker, string dialogText)
    {
        if (dialogMenu == null)
        {
            Debug.LogWarning("UIManager: DialogMenu is not assigned.");
            return;
        }
        dialogMenu.ShowDialog(title, speaker, dialogText);
    }


    /// Hides the currently showing dialog, if any.
    public void HideDialog()
    {
        if (dialogMenu == null) return;
        dialogMenu.HideDialog();
    }

    /// True while a dialog is currently being displayed.
    public bool IsDialogShowing => dialogMenu != null && dialogMenu.ShowingDialog;

        /// Shows a modal dialog box with the given content.
    public void ShowTooltip(string title, string tooltipText)
    {
        if (tooltipMenu == null)
        {
            Debug.LogWarning("UIManager: DialogMenu is not assigned.");
            return;
        }
        tooltipMenu.ShowTooltip(title, tooltipText);
    }


    /// Hides the currently showing dialog, if any.
    public void HideTooltip()
    {
        if (tooltipMenu == null) return;
        tooltipMenu.HideTooltip();
    }

    /// True while a dialog is currently being displayed.
    public bool IsTooltipShowing => tooltipMenu != null && tooltipMenu.ShowingTooltip;
}
