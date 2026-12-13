using UnityEngine;

public class PlayerThrustState : PlayerAliveState
{
    protected override float TurnDelay => 0.5f;

    public PlayerThrustState(Player player, PlayerStateMachine playerStateMachine) : base(player, playerStateMachine)
    {
    }

    private int stateAge;

    public override void enter()
    {
        // If thrust input is released or jetpack can't be activated, fall immediately.
        if (!player.input.GoThrust || !player.JetpackActivationPossible)
        {
            player.stateMachine.changeState(player.playerFallState);
        }

        stateAge = 0;
        thrusterVolumeCounter = 0f;
        StartNewGrr();
        ActivateGravyBoat(); // For the Thanksgiving skin
        base.enter();
    }

    public override void Update()
    {
        base.Update();
    }

    public override void FixedUpdate()
    {
        stateAge++;

        // Reset fuel recharge counter during thrust.
        player.ResetRechargeCounter();

        // Handle boost logic within the state machine.
        bool isBoosting = player.input.GoBoost && player.Fuel > 0f;

        // Apply boost thrust modifier (preserves upgrades).
        if (isBoosting)
        {
            player.thrust = player.baseThrustWithUpgrades + 12.5f;
        }
        else
        {
            player.thrust = player.baseThrustWithUpgrades;
        }

        // Start thruster VFX once wind-up is complete (frame 3).
        if (stateAge == 3)
        {
            if (player.input.GoThrust)
            {
                player.vfx.StartPrimaryThrusters();
            }
        }

        // Apply jetpack thrust after frame 3.
        if (stateAge >= 3)
        {
            if (player.input.GoThrust)
            {
                player.Thrust();
                UseFuel(isBoosting);
                GameplaySignal.Raise(SignalId.ThrustUsed);
            }
        }

        UpdateTargetRotation(360);

        // If thrust input is released, jetpack can't activate, or fuel runs out — fall.
        if (!player.input.GoThrust || !player.JetpackActivationPossible || player.Fuel < 0.0f)
        {
            PlayAnim("fall");
            player.stateMachine.changeState(player.playerFallState);
        }

        // After a long hold in this state, switch to AirIdle animation.
        if (stateAge == 60)
        {
            PlayAnim("AirIdle");
        }

        if (GetGrrProgress() == 0.0f || GetGrrProgress() >= 1.0f)
        {
            StartNewGrr();
        }

        base.FixedUpdate();
    }

    public override void exit()
    {
        player.input.EnableInput();
        thrusterVolumeCounter = Mathf.Clamp(stateAge, 0, 30);
        player.vfx.StopPrimaryThrusters();
        player.IgnoreIdleAnimationReset = true;

        base.exit();
    }
}
