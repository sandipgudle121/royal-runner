using UnityEngine;

public class Apple : Pickup
{
    [SerializeField] float adjustChangesMoveSpeedAmount = 3.0f;
    LevelGenerator levelGenerator;

    public void Init(LevelGenerator levelGenerator)
    {
        this.levelGenerator = levelGenerator;
    }
    protected override void OnPickup()
    {
        levelGenerator.ChangeChunkMoveSpeed(adjustChangesMoveSpeedAmount);
    }
}
