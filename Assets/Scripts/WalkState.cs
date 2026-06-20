using UnityEngine;

public class WalkState : MovementBaseState
{
    public override void EnterState(MovementStateManager movement)
    {
        if (movement.animator != null)
        {
            movement.animator.SetBool("isWalking", true);
            movement.animator.SetBool("isRunning", false);
            movement.animator.SetBool("isCrouching", false);
        }
    }

    public override void UpdateState(MovementStateManager movement)
    {
        if (movement.isCrouching)
        {
            movement.SwitchState(movement.crouchState);
            return;
        }

        if (movement.verticalInput == 0 && movement.horizontalInput == 0)
        {
            movement.SwitchState(movement.idleState);
            return;
        }

        if (movement.isRunning && movement.verticalInput > 0)
        {
            movement.SwitchState(movement.runState);
            return;
        }

        movement.MovePlayer(movement.walkSpeed, movement.walkBackSpeed);
    }

    public override void ExitState(MovementStateManager movement)
    {
    }
}