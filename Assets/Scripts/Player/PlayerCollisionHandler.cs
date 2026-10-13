using UnityEngine;

public class PlayerCollisionHandler : MonoBehaviour
{
    [SerializeField] Animator animator;
    [SerializeField] float collisionCooldown = 1.0f;
    [SerializeField] float adjustChangesMoveSpeedAmount = -2.0f;
    const string hitString = "Hit";
    float coolDowntimer = 0.0f;

    LevelGenerator levelGenerator;

    void Start()
    {
        levelGenerator = FindFirstObjectByType<LevelGenerator>();   
    }

    void Update()
    {
        coolDowntimer += Time.deltaTime;
    }
    void OnCollisionEnter(Collision other)
    {
        if(coolDowntimer < collisionCooldown)
            return;

        levelGenerator.ChangeChunkMoveSpeed(adjustChangesMoveSpeedAmount);
        animator.SetTrigger(hitString);
        coolDowntimer = 0.0f;
    }
}
