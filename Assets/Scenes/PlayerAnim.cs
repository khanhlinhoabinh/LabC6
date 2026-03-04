using UnityEngine;

public class PlayerAnim : MonoBehaviour
{
    Animator anim;

    float speed;

    int speedHash;
    int attackHash;

    void Start()
    {
        anim = GetComponent<Animator>();

        // Tạo hash 1 lần duy nhất
        speedHash = Animator.StringToHash("Speed");
        attackHash = Animator.StringToHash("Attack");
    }

    void Update()
    {
        speed = Mathf.Abs(Input.GetAxis("Horizontal"));

        if (anim.GetFloat(speedHash) != speed)
        {
            anim.SetFloat(speedHash, speed);
        }

        if (Input.GetKeyDown(KeyCode.Space))
        {
            anim.SetTrigger(attackHash);
        }
    }
}