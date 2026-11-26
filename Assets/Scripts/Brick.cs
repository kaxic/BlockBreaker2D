using UnityEngine;

[RequireComponent(typeof(BoxCollider2D))]
[RequireComponent(typeof(SpriteRenderer))]
public class Brick : MonoBehaviour
{
    [Header("Brick Setting")]
    [SerializeField, Min(0)] private int scoreValue = 10;
    [SerializeField, Min(1)] private int maxHitPoints = 1;
    [SerializeField] private bool isUnbreakable = false;


    [Header("Damage Appearance")]
    [SerializeField] private Color damagedColor = new Color(1f, 0.47f, 0.47f, 1f);


    [Header("Runtime Debug")]
    [SerializeField] private int currentHitPoints;


    private bool isBroken = false;

    private SpriteRenderer spriteRenderer;

    public int ScoreValue => scoreValue;
    public int MaxHitPoints => maxHitPoints;
    public int CurrentHitPoints => currentHitPoints;
    public bool IsBreakable => !isUnbreakable;


    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();

        maxHitPoints = Mathf.Max(1, maxHitPoints);
        currentHitPoints = maxHitPoints;
        isBroken = false;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (isBroken)
        {
            return;
        }


        BallController ball = collision.gameObject.GetComponent<BallController>();

        if(ball == null)
        {
            return;
        }


        TakeDamage();
    }


    public void TakeDamage()
    {
        if (isBroken)
        {
            return;
        }
        if (isUnbreakable)
        {
            return;
        }

        currentHitPoints = Mathf.Max(0, currentHitPoints - 1);

        if (currentHitPoints > 0)
        {
            spriteRenderer.color = damagedColor;
            Debug.Log($"BRICK HIT: {gameObject.name} " + $"HP {currentHitPoints}/{maxHitPoints}");
            return;
        }


        isBroken = true;

        Debug.Log($"BRICK DESTROYED: {gameObject.name} " + $"(+{scoreValue})");


        if(GameManager.Instance != null)
        {
            GameManager.Instance.OnBrickDestroyed(scoreValue);
        }
        else
        {
            Debug.LogError("Brick: GameManagerが見つかりません。");
        }


        Destroy(gameObject);
    }
}
