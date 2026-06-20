using UnityEngine;

public class CrouchState : MovementBaseState
{
    public override void EnterState(MovementStateManager movement)
    {
        movement.SetCrouchParameters(true);
        if (movement.animator != null)
        {
            movement.animator.SetBool("isWalking", false);
            movement.animator.SetBool("isRunning", false);
            movement.animator.SetBool("isCrouching", true);
        }
    }

    public override void UpdateState(MovementStateManager movement)
    {
        if (!movement.isCrouching)
        {
            movement.SetCrouchParameters(false);
            movement.SwitchState(movement.idleState);
            return;
        }

        movement.MovePlayer(movement.crouchSpeed, movement.crouchBackSpeed);
    }

    public override void ExitState(MovementStateManager movement)
    {
        movement.SetCrouchParameters(false);
        if (movement.animator != null)
        {
            movement.animator.SetBool("isCrouching", false);
        }
    }
}