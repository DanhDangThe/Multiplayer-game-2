using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public enum AttackState { idle, windown, inpact, cooldown }

public class MeeleFight : MonoBehaviour
{
    [field: SerializeField] public float Health { get; private set; } = 100f;

    [Header("UI Health")]
    [SerializeField] public Slider healthSlider;
    [SerializeField] List<AttackData> attackDatas;
    [SerializeField] GameObject sword;

    BoxCollider swordcollider;
    SphereCollider leftHandCollider, rightHandCollider, leftFootCollider, rightFootCollider;

    [SerializeField] private GameObject starPrefab;

    Animator animator;
    public bool InAction { get; private set; } = false;

    private void Awake()
    {
        animator = GetComponent<Animator>();
    }

    private void Start()
    {
        if (sword != null)
        {
            swordcollider = sword.GetComponent<BoxCollider>();
            leftHandCollider = animator.GetBoneTransform(HumanBodyBones.LeftHand).GetComponent<SphereCollider>();
            rightHandCollider = animator.GetBoneTransform(HumanBodyBones.RightHand).GetComponent<SphereCollider>();
            leftFootCollider = animator.GetBoneTransform(HumanBodyBones.LeftFoot).GetComponent<SphereCollider>();
            rightFootCollider = animator.GetBoneTransform(HumanBodyBones.RightFoot).GetComponent<SphereCollider>();

            //DisableALlHitboxes();
        }
    }

    public AttackState attackState { get; private set; }
    public bool doCombo;
    int comboCount = 0;

    public void TryToAttack()
    {
        if (!InAction)
        {
            StartCoroutine(Attack());
        }
        else if (attackState == AttackState.inpact || attackState == AttackState.cooldown)
        {
            doCombo = true;
        }
    }

    IEnumerator Attack()
    {
        InAction = true;
        attackState = AttackState.windown;

        animator.CrossFade(attackDatas[comboCount].AniName, 0.2f);
        yield return null;

        var animstate = animator.GetNextAnimatorClipInfo(1);
        float timer = 0f;

        while (timer <= animstate.Length)
        {
            timer += Time.deltaTime;
            float normalizedtime = timer / animstate.Length;

            if (attackState == AttackState.windown)
            {
                if (normalizedtime >= attackDatas[comboCount].ImpactStartTime)
                {
                    attackState = AttackState.inpact;
                    EnableHitbox(attackDatas[comboCount]);
                }
            }
            else if (attackState == AttackState.inpact)
            {
                if (normalizedtime >= attackDatas[comboCount].ImpacEndTime)
                {
                    attackState = AttackState.cooldown;
                    DisableALlHitboxes();
                }
            }
            else if (attackState == AttackState.cooldown)
            {
                if (doCombo)
                {
                    doCombo = false;
                    comboCount = (comboCount + 1) % attackDatas.Count;
                    Debug.Log(comboCount);
                    StartCoroutine(Attack());
                    yield break;
                }
            }

            yield return null;
        }

        attackState = AttackState.idle;
        /*yield return new WaitForSeconds(animstate.Length);*/
        comboCount = 0;
        InAction = false;
    }

    void EnableHitbox(AttackData attackData)
    {
        switch (attackData.HitboxTouse)
        {
            case AttackHitbox.leftHand:
                leftHandCollider.enabled = true;
                break;
            case AttackHitbox.RightHand:
                rightHandCollider.enabled = true;
                break;
            case AttackHitbox.leftFoot:
                leftFootCollider.enabled = true;
                break;
            case AttackHitbox.rightFoot:
                rightFootCollider.enabled = true;
                break;
            case AttackHitbox.sward:
                swordcollider.enabled = true;
                break;
            default:
                break;
        }
    }

    public void OnTriggerEnter(Collider other)
    {
        if (other.tag == "Hitbox" && !InAction)
        {
            Debug.Log("Enemy hitbox" + Health);
            TakeDamege(5f);

            if (Health > 0)
                StartCoroutine(PlayHitReaction());
            else
                PlayDeatAnimation();
        }
    }

    IEnumerator PlayHitReaction()
    {
        Debug.Log("Enemy hitbox");
        InAction = true;
        animator.CrossFade("SwordImpact", 0.2f);
        yield return null;

        var animstate = animator.GetNextAnimatorClipInfo(1);
        yield return new WaitForSeconds(animstate.Length * 0.8f);

        InAction = false;
    }

    void PlayDeatAnimation()
    {
        animator.CrossFade("FallBackDearth", 0.2f);

        if (CompareTag("Player"))
        {
            
            StartCoroutine(PlayerDeathRoutine("FallBackDearth"));
        }
        else
        {
            
            StartCoroutine(HideAfterAnimation("FallBackDearth"));
        }
    }

    IEnumerator PlayerDeathRoutine(string animName)
    {
       
        float animLength = 0f;
        foreach (var clip in animator.runtimeAnimatorController.animationClips)
        {
            if (clip.name == animName)
            {
                animLength = clip.length;
                break;
            }
        }

        yield return new WaitForSeconds(animLength);

        GameOverManager.Instance.ShowGameOver();
    }

    IEnumerator HideAfterAnimation(string animName)
    {
        float animLength = 0f;
        foreach (var clip in animator.runtimeAnimatorController.animationClips)
        {
            if (clip.name == animName)
            {
                animLength = clip.length;
                break;
            }
        }

        yield return new WaitForSeconds(animLength);

        
        if (starPrefab != null)
            Instantiate(starPrefab, transform.position + Vector3.up * 1f, Quaternion.identity);

       
        var controller = GetComponent<EnemyController>();
        if (controller != null)
            EnemyManager.i.removeEnemyInRange(controller);

      
        gameObject.SetActive(false);
    }

    void DisableALlHitboxes()
    {
        if (swordcollider != null)
            swordcollider.enabled = false;
        if (leftFootCollider != null)
            leftFootCollider.enabled = false;
        if (rightFootCollider != null)
            rightFootCollider.enabled = false;
        if (leftHandCollider != null)
            leftHandCollider.enabled = false;
        if (rightHandCollider != null)
            rightHandCollider.enabled = false;
    }

    public void TakeDamege(float damege)
    {
        Health = Mathf.Clamp(Health - damege, 0, Health);
        if (healthSlider != null)
            healthSlider.value = Health;
    }
}
