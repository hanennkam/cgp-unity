using UnityEngine;

public class IdleState : MovementBaseState
{
    public override void EnterState(MovementStateManager movement)
    {
        if (movement.animator != null)
        {
            movement.animator.SetBool("isWalking", false);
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

        if (movement.verticalInput != 0 || movement.horizontalInput != 0)
        {
            if (movement.isRunning && movement.verticalInput > 0)
            {
                movement.SwitchState(movement.runState);
            }
            else
            {
                movement.SwitchState(movement.walkState);
            }
            return;
        }

        movement.currentSpeed = 0f;
    }

    public override void ExitState(MovementStateManager movement)
    {
    }
}