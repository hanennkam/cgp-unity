using UnityEngine;

public class RunState : MovementBaseState
{
    public override void EnterState(MovementStateManager movement)
    {
        if (movement.animator != null)
        {
            movement.animator.SetBool("isWalking", false);
            movement.animator.SetBool("isRunning", true);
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

        if (!movement.isRunning || movement.verticalInput <= 0)
        {
            movement.SwitchState(movement.walkState);
            return;
        }

        movement.MovePlayer(movement.runSpeed, movement.runBackSpeed);
    }

    public override void ExitState(MovementStateManager movement)
    {
    }
}