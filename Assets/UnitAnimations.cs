using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UnitAnimations : MonoBehaviour
{
    private Animator animator;
    private bool inAnimation, inQueue = false;
    void Start()
    {
        StartCoroutine(GetAnimator());
    }
    private IEnumerator GetAnimator()
    {
        while (!animator)
        {
            animator = GetComponent<Animator>();
            yield return 0;
        }
    }
    public void StartAnimation(string animationName, float speed)
    {
        animator = GetComponent<Animator>();
        inAnimation = true;
        animator.Play(animationName);
        switch (animationName)
        {
            case "Idle":
                if (!inAnimation) //can be overridden by anything
                {
                    animator.speed = 1;
                }
                break;
            case "Run":
                if (!inAnimation) //can be overridden by anything
                {
                    animator.speed = 1;
                } else
                {
                    StartCoroutine(WaitToRun(speed));
                }
                break;
            case "Hand Cast":
                transform.eulerAngles += Vector3.up * 25;
                animator.speed = 52 / (60 * speed);
                break;
            case "2Hand Heal":
                transform.eulerAngles += Vector3.up * 25;
                animator.speed = 130 / (60 * speed);
                break;
            case "Block":
                animator.speed = 46 / (60 * speed);
                break;
            case "Left Hook":
                animator.speed = 66 / (60 * speed);
                break;
            case "Shoot":
                transform.eulerAngles += Vector3.up * 25;
                animator.speed = 52 / (60 * speed);
                break;
            case "Bash":
                animator.speed = 159 / (60 * speed);
                break;
            case "Jump Slam":
                print(Time.time);
                animator.speed = 228 / (60 * speed);
                StartCoroutine(JumpParabola(0.25f, speed*.4f, 2));
                break;
        }
        StartCoroutine(WaitFinishAnimation());
    }
    private IEnumerator JumpParabola(float delay, float duration, float height) //not actually parabola
    {
        Vector3 ogPos = transform.position;
        yield return new WaitForSeconds(delay);
        float curDuration = 0;
        while (curDuration < duration / 2)
        {
            curDuration += Time.deltaTime;
            transform.position += Vector3.up * height * Time.deltaTime / duration;
            yield return 0;
        }
        while (curDuration < duration)
        {
            curDuration += Time.deltaTime;
            transform.position -= Vector3.up * height * Time.deltaTime / duration;
            yield return 0;
        }
        transform.position = ogPos;
    }
    private IEnumerator WaitFinishAnimation()
    {
        if (!inQueue)
        {
            inQueue = true;
            yield return new WaitUntil(() => animator.GetCurrentAnimatorStateInfo(0).IsName("Idle"));
            inAnimation = false;
            animator.speed = 1;
            inQueue = false;
        }
    }
    private IEnumerator WaitToRun(float speed)
    {
        if (!inQueue)
        {
            inQueue = true;
            yield return new WaitUntil(() => animator.GetCurrentAnimatorStateInfo(0).IsName("Idle"));
            StartAnimation("Run", speed);
            inQueue = false;
        }
    }
}
