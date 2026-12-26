using TMPro;
using UnityEngine;
using UnityEngine.UI;


/// ViewModel for the dialog box UI. Binds DialogModel state to the view
/// and wires the Continue button to dismiss the dialog.

[RequireComponent(typeof(Button))]
public class TooltipViewModel : ViewModel<TooltipModel>
{
    [Header("Text")]
    [SerializeField] private TextMeshProUGUI tooltipText;


    [Header("Controls")]
    [SerializeField] private Button continueButton;

    [Header("Layout")]

    [Header("Input")]
    [Tooltip("If true, pressing Thrust will dismiss the dialog.")]
    [SerializeField] private InputDriver input;
    [SerializeField] private bool dismissOnThrust = true;

    protected override void Awake()
    {
        base.Awake();

        if (continueButton == null)
            continueButton = GetComponentInChildren<Button>(includeInactive: true);
    }
private void Update()
{
    if (Model == null || !Model.ShowingTooltip) return;
    if (dismissOnThrust && input != null && input.TooltipSelectPressed) // one frame only
    {
        Model.HideTooltip();
    }
}
    protected override void OnModelChanged()
    {
        if (Model == null) return;

        bool showing = Model.ShowingTooltip;
        gameObject.SetActive(showing);

        if (!showing) return;

        tooltipText.text = Model.TooltipText;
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
        if (Model != null && Model.ShowingTooltip && dismissOnThrust)
        {
            Model.HideTooltip();
        }
    }

    private void OnContinueClicked()
    {
        Model?.HideTooltip();
    }
}
