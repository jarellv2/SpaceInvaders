using UnityEngine;

public class Projectile : MonoBehaviour
{
    public float speed = 11f;
    private Vector3 _direction = Vector3.up;
    private bool _isPlayerBullet = true;
    private ProjectilePool _pool;
    private SpriteRenderer _sr;
    private bool _isReturned = false;

    private void Awake()
    {
        _sr = GetComponent<SpriteRenderer>();
    }

    public void Init(ProjectilePool pool, Vector3 startPos, Vector3 dir, bool fromPlayer, Color color, float customSpeed)
    {
        _pool = pool;
        transform.position = startPos;
        _direction = dir.normalized;
        _isPlayerBullet = fromPlayer;
        speed = customSpeed;
        _isReturned = false;

        if (_sr != null)
        {
            _sr.color = color;
        }
    }

    private void Update()
    {
        transform.Translate(_direction * speed * Time.deltaTime);

        if (transform.position.y > 6f || transform.position.y < -6f)
        {
            ReturnToPool();
        }
    }

    public void ReturnToPool()
    {
        if (_isReturned) return;
        _isReturned = true;

        if (_pool != null)
        {
            _pool.Release(this);
        }
        else
        {
            gameObject.SetActive(false);
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (_isReturned) return;

        Bunker bunker = other.GetComponent<Bunker>();
        if (bunker != null)
        {
            bunker.TakeHit();
            ReturnToPool();
            return;
        }

        if (_isPlayerBullet)
        {
            Alien alien = other.GetComponent<Alien>();
            if (alien != null && alien.IsAlive)
            {
                alien.OnDestroyed();
                ReturnToPool();
            }
        }
        else
        {
            PlayerController player = other.GetComponent<PlayerController>();
            if (player != null)
            {
                player.OnHitByEnemy();
                ReturnToPool();
            }
        }
    }
}