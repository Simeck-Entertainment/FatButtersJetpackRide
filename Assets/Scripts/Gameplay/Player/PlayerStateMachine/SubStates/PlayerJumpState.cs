using UnityEngine;

public class PlayerJumpState : PlayerAliveState
{
    private int stateAge;
    private bool jumpForceApplied;

    public PlayerJumpState(Player player, PlayerStateMachine playerStateMachine) : base(player, playerStateMachine)
    {
    }

    public override void enter()
    {
        // Defensive: only grounded states enter JumpState
        if (!player.IsGrounded)
        {
            player.stateMachine.changeState(player.playerFallState);
            return;
        }

        // Must have thrust held and jetpack activation possible
        if (!player.input.GoThrust || !player.JetpackActivationPossible)
        {
            player.stateMachine.changeState(player.playerFallState);
            return;
        }

        StartJumpSequence(); // IsJumping = true
        player.input.DisableInput(); // Lock control during JumpPrep wind-up
        PlayAnim("JumpStart"); // Wind-up animation

        stateAge = 0;
        jumpForceApplied = false;
        thrusterVolumeCounter = 0f;
        StartNewGrr();
        ActivateGravyBoat(); // For the Thanksgiving skin
        base.enter();
    }

    public override void FixedUpdate()
    {
        // Always run base logic (collisions, hurt checks, jetpack status, etc.)
        base.FixedUpdate();

        stateAge++;

        // --- JumpStart: upward launch ---
        if (IsThisTheCurrentAnimName("JumpStart"))
        {
            // Apply jump force once during the launch window
            if (!jumpForceApplied && GetNormalizedTime() >= 0.265f)
            {
                RunJump();
                player.input.EnableInput();
                jumpForceApplied = true;
            }

            // Thrust continues: hand off to ThrustState (JumpStartToAirIdle -> AirIdle)
            if (ThrustDetected())
            {
                if (GetNormalizedTime() >= 0.5f)
                {
                    PlayAnim("jumpStartToAirIdle");
                    player.stateMachine.changeState(player.playerThrustState);
                }
                return;
            }

            // Thrust released: fall naturally (JumpAir)
            if (GetNormalizedTime() >= 0.9f)
            {
                PlayAnim("JumpAir");
            }
            return;
        }

        // --- JumpAir: falling after jump, no thrust ---
        if (IsThisTheCurrentAnimName("JumpAir"))
        {
            // Player re-engages thrust mid-air
            if (ThrustDetected())
            {
                PlayAnim("jumpEndToAirIdle");
                player.stateMachine.changeState(player.playerThrustState);
                return;
            }

            // JumpAir animation done -> land
            if (player.IsGrounded)
            {
                PlayAnim("JumpLand");
            }
            return;
        }

        // --- JumpLand: graceful landing ---
        if (IsThisTheCurrentAnimName("JumpLand"))
        {
            player.IsJumping = false;

        if (Mathf.Abs(player.input.aimAngle) >= player.MediumWalkMinAngle)
            {
                //It's ok to interrupt the animation if the player is trying to move quickly.
                player.stateMachine.changeState(player.playerWalkState);
            } else
            {
                player.input.DisableInput();
                if (IsCurrentLoopedAnimComplete())
                {
                    player.input.EnableInput();
                    player.stateMachine.changeState(player.playerIdleState); 
                }
            }
            return;
        }
        return;
    }

    public override void exit()
    {
        player.input.EnableInput(); // Safety net: ensure input is re-enabled
        thrusterVolumeCounter = Mathf.Clamp(stateAge, 0, 30);
        base.exit();
    }

    private void StartJumpSequence()
    {
        player.IsJumping = true;
    }

    private void RunJump()
    {
        player.rb.linearVelocity = new Vector3(
            player.rb.linearVelocity.x,
            player.GetJumpForce(),
            player.rb.linearVelocity.z
        );
    }

    bool ThrustDetected()
    {
        return player.input.GoThrust;
    }
}
