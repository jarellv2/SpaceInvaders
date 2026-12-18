using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public float moveSpeed = 7.5f;
    public float fireCooldown = 0.35f;
    public ProjectilePool projectilePool;

    public bool CanMove { get; set; } = true;
    public bool CanShoot { get; set; } = true;
    public bool IsInvulnerable { get; set; } = false;

    private float _fireTimer = 0f;
    private SpriteRenderer[] _renderers;

    private PlayerStateContext _stateContext;
    private IPlayerState _activeState;
    private IPlayerState _destroyedState;
    private IPlayerState _respawningState;

    private void Start()
    {
        _renderers = GetComponentsInChildren<SpriteRenderer>();

        _stateContext = new PlayerStateContext(this);
        _activeState = gameObject.AddComponent<PlayerActiveState>();
        _destroyedState = gameObject.AddComponent<PlayerDestroyedState>();
        _respawningState = gameObject.AddComponent<PlayerRespawningState>();

        EnterActiveState();
    }

    private void Update()
    {
        if (GameManager.Instance != null && GameManager.Instance.IsGameOver) return;

        _fireTimer -= Time.deltaTime;

        if (CanMove)
        {
            float x = Input.GetAxisRaw("Horizontal");
            transform.Translate(Vector3.right * (x * moveSpeed * Time.deltaTime));

            Vector3 pos = transform.position;
            pos.x = Mathf.Clamp(pos.x, -7.5f, 7.5f);
            transform.position = pos;
        }

        if (CanShoot && Input.GetKey(KeyCode.Space) && _fireTimer <= 0f)
        {
            _fireTimer = fireCooldown;
            if (projectilePool != null)
            {
                Projectile laser = projectilePool.Get();
                laser.Init(projectilePool, transform.position + Vector3.up * 0.6f, Vector3.up, true, Color.yellow, 12f);
            }
        }
    }

    public void OnHitByEnemy()
    {
        if (!IsInvulnerable)
        {
            EnterDestroyedState();
        }
    }

    public void EnterActiveState() => _stateContext.Transition(_activeState);
    public void EnterDestroyedState() => _stateContext.Transition(_destroyedState);
    public void EnterRespawningState() => _stateContext.Transition(_respawningState);

    public void SetColor(Color c)
    {
        if (_renderers == null) return;
        for (int i = 0; i < _renderers.Length; i++)
        {
            _renderers[i].color = c;
        }
    }
}