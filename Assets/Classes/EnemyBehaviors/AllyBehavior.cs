using DG.Tweening;
using UnityEngine;
using UnityEngine.Audio;
using static UnityEngine.GraphicsBuffer;

public class AllyBehavior : MonoBehaviour
{
    public AllyData data; // Ally'ye ait ScriptableObject verisi
    private Transform currentTarget;
    public int diamondReward = 1;
    [SerializeField] public HealthBar healthBar;
    private float lastAttackTime = Mathf.NegativeInfinity;
    private SpriteRenderer spriteRenderer;
    private Animator animator;
    private Rigidbody2D rb;
    public bool isLanded;
    private bool fireInfused = false;
    private float fireBurnDuration = 0f;
    private float fireBurnDps = 0f;
    private bool stunInfused = false;
    private float stunDuration = 0f;
    private Color stunTintColor = Color.blue;
    private AudioSource audioSource;
    [Header("Spawn Ayarları")]
    public string landingTag = "LandingSurface"; // çarpacağı collider tag'i

    private Tween hitScaleTween;
    private Tween hitColorTween;


    public void SetFireInfusion(float duration, float dps)
    {
        fireInfused = true;
        fireBurnDuration = duration;
        fireBurnDps = dps;
    }

    public void SetStunInfusion(float duration, Color tintColor)
    {
        stunInfused = true;
        stunDuration = duration;
        stunTintColor = tintColor;
    }
    public void Initialize(AllyData allyData)
    {
        data = Instantiate(allyData); // Instantiate ile kopya alıyoruz
        data.allyHealth = data.allyMaxHealth;

        // Sprite güncelle
        if (spriteRenderer != null && data.sprite != null)
            spriteRenderer.sprite = data.sprite;

        // Rigidbody ayarları
        if (rb != null)
        {
            rb.bodyType = RigidbodyType2D.Dynamic;
            float randomX = Random.Range(-1.5f, 1.5f);
            rb.AddForce(new Vector2(randomX, 0f), ForceMode2D.Impulse);
        }

        isLanded = false;
    }
    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        animator = GetComponent<Animator>();
        rb = GetComponent<Rigidbody2D>();
    }
    void Start()
    {
        data.allyHealth = data.allyMaxHealth;
        isLanded = false;
        spriteRenderer = GetComponent<SpriteRenderer>();
        animator = GetComponent<Animator>();
        rb = GetComponent<Rigidbody2D>();
        audioSource = GetComponent<AudioSource>();

        if (data.sprite)
            spriteRenderer.sprite = data.sprite;

        // Başlangıçta fiziksel olarak sabit olsun
        if (rb != null)
            rb.bodyType = RigidbodyType2D.Dynamic;
        float randomX = Random.Range(-1.5f, 1.5f);
        rb.AddForce(new Vector2(randomX, 0f), ForceMode2D.Impulse);
    }

    void Update()
    {
        // Henüz collider'a girmediyse hiçbir şey yapma
        if (!hasTargetY && !isLanded)
            return;

        // Hedef Y seçildi ama henüz inmediyse
        if (hasTargetY && !isLanded)
        {
            if (transform.position.y <= targetY)
            {
                Land();
            }

            return; // Daha aktif değilken diğer logic çalışmasın
        } // yere inmeden hareket etme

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
                isAttack = true;
                isWalking = false;
            }
        }
        else
        {
            MoveTowards(new Vector2(7f, transform.position.y));
            isWalking = true;
            FindTarget();

            if (transform.position.x >= 7f)
            {
                GoldManager.Instance.AddGold(2);
                Destroy(gameObject);
                return;
            }
        }

        if (animator != null)
        {
            animator.SetBool("isWalking", isWalking);
            animator.SetBool("isAttack", isAttack);
        }
            
    }

    void Attack(Transform target)
    {
        
        if (target == null) return;

        if (Time.time < lastAttackTime + data.attackCooldown)
            return;

        lastAttackTime = Time.time;

        EnemyBehavior enemy = target.GetComponent<EnemyBehavior>();
        if (enemy != null)
        {
            enemy.TakeDamage(data.attackDamage, true);
            PlayAttackSound();

            if (fireInfused)
            {
                enemy.ApplyBurn(fireBurnDuration, fireBurnDps, true);
            }

            if (stunInfused)
            {
                enemy.ApplyStun(stunDuration, stunTintColor);
            }

            return;
        }
    }



    void FindTarget()
    {
        if (EnemyManager.Instance == null) return;

        float shortestDistance = Mathf.Infinity;
        EnemyBehavior nearest = null;

        foreach (var enemy in EnemyManager.Instance.GetAllEnemies())
        {
            if (enemy == null) continue;

            // Sadece ally'nin önündeki düşmanları al (x pozisyonu ally’den büyük)
            if (enemy.transform.position.x <= transform.position.x)
                continue;

            float distance = Vector2.Distance(transform.position, enemy.transform.position);
            if (distance < shortestDistance)
            {
                shortestDistance = distance;
                nearest = enemy;
            }
        }

        currentTarget = nearest != null ? nearest.transform : null;
    }



    void MoveTowards(Vector2 targetPos)
    {
        transform.position = Vector2.MoveTowards(transform.position, targetPos, data.moveSpeed * Time.deltaTime);
    }
    private void Land()
    {
        isLanded = true;
        hasTargetY = false;

        rb.linearVelocity = Vector2.zero;
        rb.angularVelocity = 0f;
        rb.bodyType = RigidbodyType2D.Static;

        Debug.Log($"{data.allyName} landed at random Y!");
    }

    private float targetY;
    private bool hasTargetY = false;
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!isLanded && other.CompareTag(landingTag))
        {
            Bounds bounds = other.bounds;

            // Collider içinden random Y seç
            targetY = Random.Range(bounds.min.y, bounds.max.y);
            hasTargetY = true;
        }

        if (isLanded && other.CompareTag("EnemyBase"))
        {
            Destroy(gameObject);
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
        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(transform.position, data != null ? data.attackRange : 1f);
    }

    void OnEnable()
    {
        if (AllyManager.Instance != null)
            AllyManager.Instance.RegisterAlly(this);
    }

    void OnDestroy()
    {
        hitScaleTween?.Kill();
        hitColorTween?.Kill();
        if (AllyManager.Instance != null)
            AllyManager.Instance.UnregisterAlly(this);
    }

    public void PlayHitFeedback()
    {
        if (spriteRenderer == null)
            return;

        // Önce eski tweenleri temizle (çok önemli)
        hitScaleTween?.Kill();
        hitColorTween?.Kill();

        // SCALE punch (küçül büyü)
        hitScaleTween = transform
            .DOScale(transform.localScale * 0.9f, 0.05f)
            .SetEase(Ease.OutQuad)
            .OnComplete(() =>
            {
                transform.DOScale(1f, 0.08f).SetEase(Ease.OutBack);
            });

        // COLOR flash
        hitColorTween = spriteRenderer
            .DOColor(new Color(0.91f, 1f, 0f), 0.05f)
            .SetEase(Ease.Linear)
            .OnComplete(() =>
            {
                spriteRenderer.DOColor(Color.white, 0.1f);
            });
    }

}
