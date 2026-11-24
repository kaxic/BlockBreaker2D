using UnityEngine;

[RequireComponent(typeof(BoxCollider2D))]
public class Brick : MonoBehaviour
{
    [Header("Brick Setting")]
    [SerializeField, Min(0)] private int scoreValue = 10;

    public int ScoreValue => scoreValue;

    private bool isBroken = false;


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


        isBroken = true;
        Debug.Log($"BRICK DESTROYED: {gameObject.name} (+{scoreValue})");


        if (GameManager.Instance != null)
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
