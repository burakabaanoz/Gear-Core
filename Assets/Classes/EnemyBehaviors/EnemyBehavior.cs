
using UnityEngine;
using DG.Tweening;
public class EnemyBehavior : MonoBehaviour
{
    private Color burnColor = Color.red;
    public EnemyData data;
    private Transform currentTarget;
    public int diamondReward = 1;
    [SerializeField] public HealthBar healthBar;
    private float lastAttackTime= Mathf.NegativeInfinity;
    private SpriteRenderer spriteRenderer;
    private Animator animator;
    private AudioSource audioSource;
    private bool isDead = false;
    private Color currentStunColor = Color.blue;

    private float burnRemainingTime = 0f;
    private float burnDamagePerSecond = 0f;
    private float burnTickTimer = 0f;
    private bool burnRewardsPlayer = true;
    private float stunRemainingTime = 0f;
    private Color originalColor = Color.white;
    private bool colorInitialized = false;

    private Tween hitScaleTween;
    private Tween hitColorTween;
    private Tween deathMoveTween;
    private Tween deathScaleTween;
    private Tween deathColorTween;
    [SerializeField] private GameObject goldPopupPrefab;
    private Transform uiCanvas;

    [SerializeField] private float deathAnimDuration = 0.2f;
    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        animator = GetComponent<Animator>();
        audioSource = GetComponent<AudioSource>();
        uiCanvas = GameObject.FindWithTag("MainCanvas").transform;
        if (data.sprite)
            spriteRenderer.sprite = data.sprite;

        if (spriteRenderer != null)
        {
            originalColor = spriteRenderer.color;
            colorInitialized = true;
        }
    }

    public void ApplyStun(float duration, Color stunColor)
    {
        if (isDead) return;

        stunRemainingTime = Mathf.Max(stunRemainingTime, duration);
        currentStunColor = stunColor;

        if (spriteRenderer != null && burnRemainingTime <= 0f)
        {
            spriteRenderer.color = stunColor;
        }
    }

    void Update()
    {
        HandleBurn();

        HandleStun();

        if (stunRemainingTime > 0f)
        {
            if (animator != null)
            {
                animator.SetBool("isWalking", false);
                animator.SetBool("isAttack", false);
            }

            return;
        }
        bool isWalking = false;
        bool isAttack = false;

        if (currentTarget != null)
        {
            float distance = Vector2.Distance(transform.position, currentTarget.position);

            if (distance > data.attackRange)
            {
                MoveTowards(currentTarget.position);
                isWalking = true;
                isAttack = false;
            }
            else
            {
                Attack(currentTarget);
                isWalking = false;
                isAttack = true;
            }
        }
        else
        {
            MoveTowards(new Vector2(-7f, transform.position.y));
            isWalking = true;
            FindTarget();

            if (transform.position.x <= -7f)
            {
                Die(false);
                EnemySpawner.Instance.DamageBase(1);
                return;
            }
        }

        // Animator güncelle
        if (animator != null)
        {
            animator.SetBool("isWalking", isWalking);
            animator.SetBool("isAttack", isAttack);
        }
            
    }


    void FindTarget()
    {
        if (AllyManager.Instance == null) return;

        float shortestDistance = Mathf.Infinity;
        AllyBehavior nearest = null;

        foreach (var ally in AllyManager.Instance.GetAllies())
        {
            if (ally == null || ally.isLanded == false) continue;
            
            // Sadece düþmanýn önündeki allyleri al (x pozisyonu düþmandan küçük)
            if (ally.transform.position.x >= transform.position.x)
                continue;

            float distance = Vector2.Distance(transform.position, ally.transform.position);
            if (distance < shortestDistance)
            {
                shortestDistance = distance;
                nearest = ally;
            }
        }

        currentTarget = nearest != null ? nearest.transform : null;
    }

    void MoveTowards(Vector2 targetPos)
    {
        transform.position = Vector2.MoveTowards(transform.position, targetPos, data.moveSpeed * Time.deltaTime);
    }

    void Attack(Transform target)
    {
        if (target == null) return;

        // --- Cooldown kontrolü ---
        if (Time.time < lastAttackTime + data.attackCooldown)
            return;

        lastAttackTime = Time.time; // saldýrý zamanýný güncelle

        // --- Hedef adjust: Ally ise ---
        AllyBehavior ally = target.GetComponent<AllyBehavior>();
        if (ally != null)
        {
            PlayAttackSound();
            ally.data.allyHealth -= data.attackDamage;
            ally.healthBar.SetHealth(ally.data.allyHealth,ally.data.allyMaxHealth);
            ally.PlayHitFeedback();


            if (ally.data.allyHealth <= 0)
            {
                Debug.Log($"{data.enemyName} destroys {ally.data.allyName}!");

                AllyManager.Instance?.UnregisterAlly(ally);
                Destroy(ally.gameObject);
            }

            return;
        }
    }

    

    private void PlayAttackSound()
    {
        if (audioSource == null || data.attackSound == null) return;

        audioSource.pitch = Random.Range(0.95f, 1.05f);
        audioSource.PlayOneShot(data.attackSound, AudioManager.Instance.masterVolume);
    }



    void OnDrawGizmosSelected()
    {

        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, data != null ? data.attackRange : 1f);
    }

    void OnEnable()
    {
        if (EnemyManager.Instance != null)
            EnemyManager.Instance.RegisterEnemy(this);
    }

    void OnDestroy()
    {
        hitScaleTween?.Kill();
        hitColorTween?.Kill();
        deathMoveTween?.Kill();
        deathScaleTween?.Kill();
        deathColorTween?.Kill();
        if (EnemyManager.Instance != null)
            EnemyManager.Instance.UnregisterEnemy(this);
    }

    public void TakeDamage(float amount, bool rewardPlayer = true)
    {
        if (isDead) return;

        data.enemyHealth -= amount;
        PlayHitFeedback();
        if (healthBar != null)
            healthBar.SetHealth(data.enemyHealth, data.enemyMaxHealth);

        if (data.enemyHealth <= 0f)
        {
            Die(rewardPlayer);
        }
    }

    public void ApplyBurn(float duration, float damagePerSecond, bool rewardPlayer = true)
    {
        if (isDead) return;

        burnRemainingTime = Mathf.Max(burnRemainingTime, duration);
        burnDamagePerSecond = Mathf.Max(burnDamagePerSecond, damagePerSecond);
        burnRewardsPlayer = rewardPlayer;
    }

    private void HandleBurn()
    {
        if (isDead) return;

        if (burnRemainingTime > 0f)
        {
            burnRemainingTime -= Time.deltaTime;
            burnTickTimer += Time.deltaTime;

            // BURASI: kýrmýzý yap
            if (spriteRenderer != null)
            {
                spriteRenderer.color = burnColor;
            }

            if (burnTickTimer >= 1f)
            {
                burnTickTimer = 0f;
                TakeDamage(burnDamagePerSecond, burnRewardsPlayer);
            }

            //burn bittiyse rengi geri al
            if (burnRemainingTime <= 0f)
            {
                burnRemainingTime = 0f;

                if (spriteRenderer != null && colorInitialized)
                {
                    spriteRenderer.color = GetCurrentBaseColor();
                }
            }
        }
    }

    private void Die(bool rewardPlayer)
    {
        if (isDead) return;
        isDead = true;

        if (rewardPlayer)
        {
            if (Random.value <= 0.1f)
            {
                PlayerDataManager.Instance.AddDiamonds(diamondReward);
                Debug.Log($"{data.enemyName} öldü ve {diamondReward} elmas düþürdü!");
            }

            GoldManager.Instance.AddGold(2);
            SpawnGoldPopup(2);
            GemRunManager.Instance?.RegisterEnemyKilled();
        }

        EnemyManager.Instance?.UnregisterEnemy(this);

        if (spriteRenderer != null && colorInitialized)
        {
            spriteRenderer.color = originalColor;
        }
        PlayDeathFeedback();
    }
    private void HandleStun()
    {
        if (isDead) return;
        if (stunRemainingTime <= 0f) return;

        stunRemainingTime -= Time.deltaTime;

        if (stunRemainingTime <= 0f)
        {
            stunRemainingTime = 0f;

            if (spriteRenderer != null && colorInitialized)
            {
                spriteRenderer.color = GetCurrentBaseColor();
            }
        }
    }

    public void SetColor(Color color)
    {
        if (spriteRenderer != null)
            spriteRenderer.color = color;
    }

    public void ResetColor()
    {
        if (spriteRenderer != null && colorInitialized)
            spriteRenderer.color = originalColor;
    }

    private void PlayHitFeedback()
    {
        if (spriteRenderer == null)
            return;

        hitScaleTween?.Kill();
        hitColorTween?.Kill();

        Vector3 originalScale = Vector3.one;

        hitScaleTween = transform
            .DOScale(originalScale * 0.9f, 0.05f)
            .SetEase(Ease.OutQuad)
            .OnComplete(() =>
            {
                transform.DOScale(originalScale, 0.08f).SetEase(Ease.OutBack);
            });

        // Eðer burn veya stun aktifse hit effect renge dokunmasýn
        if (HasPriorityColorState())
            return;

        Color hitFlashColor = new Color(0.91f, 1f, 0f);

        hitColorTween = spriteRenderer
            .DOColor(hitFlashColor, 0.05f)
            .SetEase(Ease.Linear)
            .OnComplete(() =>
            {
                spriteRenderer.DOColor(GetCurrentBaseColor(), 0.1f);
            });
    }
    private void PlayDeathFeedback()
    {
        // Tween çakýþmalarýný temizle
        hitScaleTween?.Kill();
        hitColorTween?.Kill();
        deathMoveTween?.Kill();
        deathScaleTween?.Kill();
        deathColorTween?.Kill();

        // Hareket/çarpýþma kapansýn
        Collider2D col = GetComponent<Collider2D>();
        if (col != null)
            col.enabled = false;

        if (animator != null)
        {
            animator.SetBool("isWalking", false);
            animator.SetBool("isAttack", false);
            animator.enabled = false;
        }

        // Küçük particle/effect
        

        Vector3 originalScale = transform.localScale;
        Vector3 targetPos = transform.position + new Vector3(0.15f, 0.2f, 0f);

        // Hafif yukarý / yana savrulma
        deathMoveTween = transform.DOMove(targetPos, deathAnimDuration)
            .SetEase(Ease.OutQuad);

        // Küçülerek yok olma
        deathScaleTween = transform.DOScale(originalScale * 0.0f, deathAnimDuration)
            .SetEase(Ease.InBack);

        // Hafif fade benzeri renk solmasý
        if (spriteRenderer != null)
        {
            Color faded = spriteRenderer.color;
            faded.a = 0.2f;

            deathColorTween = spriteRenderer.DOColor(faded, deathAnimDuration)
                .SetEase(Ease.Linear);
        }

        // En sonda yok et
        DOVirtual.DelayedCall(deathAnimDuration, () =>
        {
            if (this != null && gameObject != null)
                Destroy(gameObject);
        });
    }
    private void SpawnGoldPopup(int amount)
    {
        if (goldPopupPrefab == null || uiCanvas == null)
            return;

        GameObject popup = Instantiate(goldPopupPrefab, uiCanvas);

        
        Vector2 screenPos = Camera.main.WorldToScreenPoint(transform.position);

        popup.transform.position = screenPos;

        GoldPopup gp = popup.GetComponent<GoldPopup>();
        if (gp != null)
            gp.Setup(amount);
    }
    private bool HasPriorityColorState()
    {
        return burnRemainingTime > 0f || stunRemainingTime > 0f;
    }

    private Color GetCurrentBaseColor()
    {
        if (burnRemainingTime > 0f)
            return burnColor;

        if (stunRemainingTime > 0f)
            return currentStunColor;

        return originalColor;
    }

}
