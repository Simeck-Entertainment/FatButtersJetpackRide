using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// ViewModel for the dialog box UI. Binds <see cref="DialogModel"/> state to the view
/// and wires the Continue button to dismiss the dialog.
/// </summary>
[RequireComponent(typeof(Button))]
public class DialogViewModel : ViewModel<DialogModel>
{
    [Header("Text")]
    [SerializeField] private TextMeshProUGUI titleText;
    [SerializeField] private TextMeshProUGUI speakerText;
    [SerializeField] private TextMeshProUGUI dialogText;

    [Header("Controls")]
    [SerializeField] private Button continueButton;

    [Header("Layout")]
    [SerializeField] private GameObject dialogPanel;

    [Header("Input")]
    [Tooltip("If true, pressing Thrust will dismiss the dialog.")]
    [SerializeField] private bool dismissOnThrust = true;

    protected override void Awake()
    {
        base.Awake();

        if (continueButton == null)
            continueButton = GetComponentInChildren<Button>(includeInactive: true);

        if (dialogPanel == null)
            dialogPanel = gameObject;
    }

    protected override void OnModelChanged()
    {
        if (Model == null) return;

        bool showing = Model.ShowingDialog;

        dialogPanel?.SetActive(showing);

        if (!showing) return;

        titleText.text = string.IsNullOrEmpty(Model.Title) ? "" : Model.Title;
        speakerText.text = string.IsNullOrEmpty(Model.Speaker) ? "" : Model.Speaker;
        dialogText.text = Model.DialogText;
    }

    private void OnEnable()
    {
        if (dismissOnThrust)
        {
            GameplaySignal.Subscribe(SignalId.ThrustUsed, OnThrustUsed);
        }
    }

    private void OnDisable()
    {
        if (dismissOnThrust)
        {
            GameplaySignal.Unsubscribe(SignalId.ThrustUsed, OnThrustUsed);
        }
    }

    private void Start()
    {
        if (continueButton != null)
        {
            continueButton.onClick.AddListener(OnContinueClicked);
        }
    }

    private void OnDestroy()
    {
        if (continueButton != null)
        {
            continueButton.onClick.RemoveListener(OnContinueClicked);
        }

        GameplaySignal.Unsubscribe(SignalId.ThrustUsed, OnThrustUsed);
    }

    private void OnThrustUsed()
    {
        if (Model != null && Model.ShowingDialog && dismissOnThrust)
        {
            Model.HideDialog();
        }
    }

    private void OnContinueClicked()
    {
        Model?.HideDialog();
    }
}
