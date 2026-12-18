using System.Collections.Generic;
using UnityEngine;

public class FormationController : Observer
{
    [Header("Factories")]
    public AlienFactory squidFactory;
    public AlienFactory crabFactory;
    public AlienFactory octopusFactory;

    [Header("Object Pool")]
    public ProjectilePool projectilePool;

    [Header("Formation Layout")]
    public int columns = 8;
    public float spacingX = 1.25f;
    public float spacingY = 0.85f;
    public float dropDistance = 0.45f;
    public float screenEdgeX = 7.5f;

    private bool _boundsDirty = true;
    private float _cachedMinLocalX = 0f;
    private float _cachedMaxLocalX = 0f;
    private float _cachedMinLocalY = 0f;

    private int _totalAliens = 0;
    private int _aliveAliens = 0;
    private float _currentSpeed = 1.2f;
    private int _moveDirection = 1;
    private float _fireTimer = 0f;

    private void Start()
    {
        SpawnWave();
        if (GameManager.Instance != null)
        {
            GameManager.Instance.Attach(this);
        }
    }

    private void OnDisable()
    {
        if (GameManager.Instance != null)
        {
            GameManager.Instance.Detach(this);
        }
    }

    public override void Notify(Subject subject)
    {
        GameManager gm = subject.GetComponent<GameManager>();
        if (gm != null && gm.LastEvent == "AlienDestroyed")
        {
            _boundsDirty = true;
        }
    }

    public void SpawnWave()
    {
        for (int i = transform.childCount - 1; i >= 0; i--)
        {
            Transform child = transform.GetChild(i);
            child.gameObject.SetActive(false);
            Destroy(child.gameObject);
        }

        projectilePool?.ReturnAll();
        transform.position = new Vector3(0f, 3.6f, 0f);
        _moveDirection = 1;
        _fireTimer = 0f;

        float startX = -((columns - 1) * spacingX) / 2f;
        int rows = 4;
        _totalAliens = rows * columns;

        for (int row = 0; row < rows; row++)
        {
            AlienFactory factory = octopusFactory;
            if (row == 0) factory = squidFactory;
            else if (row == 1) factory = crabFactory;

            for (int col = 0; col < columns; col++)
            {
                Vector3 pos = transform.position + new Vector3(startX + col * spacingX, -row * spacingY, 0f);
                if (factory != null)
                {
                    factory.CreateAlien(pos, transform);
                }
            }
        }

        _boundsDirty = true;
        RecalculateBounds();
    }

    private void RecalculateBounds()
    {
        _aliveAliens = 0;
        _cachedMinLocalX = float.MaxValue;
        _cachedMaxLocalX = float.MinValue;
        _cachedMinLocalY = float.MaxValue;

        for (int i = 0; i < transform.childCount; i++)
        {
            Transform child = transform.GetChild(i);
            if (!child.gameObject.activeSelf) continue;

            _aliveAliens++;
            Vector3 localPos = child.localPosition;
            if (localPos.x < _cachedMinLocalX) _cachedMinLocalX = localPos.x;
            if (localPos.x > _cachedMaxLocalX) _cachedMaxLocalX = localPos.x;
            if (localPos.y < _cachedMinLocalY) _cachedMinLocalY = localPos.y;
        }

        _boundsDirty = false;

        if (_aliveAliens <= 0)
        {
            WaveManager.Instance.NextWave();
            GameManager.Instance?.OnWaveCleared();
            SpawnWave();
            return;
        }

        _currentSpeed = WaveManager.Instance.GetFormationSpeed(_aliveAliens, _totalAliens);
    }

    private void Update()
    {
        if (GameManager.Instance != null && GameManager.Instance.IsGameOver) return;

        if (_boundsDirty)
        {
            RecalculateBounds();
        }

        transform.Translate(Vector3.right * (_moveDirection * _currentSpeed * Time.deltaTime));

        float worldMinX = transform.position.x + _cachedMinLocalX;
        float worldMaxX = transform.position.x + _cachedMaxLocalX;

        if ((_moveDirection > 0 && worldMaxX >= screenEdgeX) || (_moveDirection < 0 && worldMinX <= -screenEdgeX))
        {
            _moveDirection *= -1;
            transform.position += Vector3.down * dropDistance;
        }

        if (transform.position.y + _cachedMinLocalY <= -3.3f)
        {
            GameManager.Instance?.TriggerGameOver();
            return;
        }

        _fireTimer += Time.deltaTime;
        if (_fireTimer >= WaveManager.Instance.GetEnemyFireInterval())
        {
            _fireTimer = 0f;
            FireRandomAlienShot();
        }
    }

    private void FireRandomAlienShot()
    {
        if (projectilePool == null) return;

        List<Transform> activeAliens = new List<Transform>();
        for (int i = 0; i < transform.childCount; i++)
        {
            Transform child = transform.GetChild(i);
            if (child.gameObject.activeSelf)
            {
                activeAliens.Add(child);
            }
        }

        if (activeAliens.Count == 0) return;

        Transform shooter = activeAliens[Random.Range(0, activeAliens.Count)];
        Projectile bullet = projectilePool.Get();
        bullet.Init(projectilePool, shooter.position + Vector3.down * 0.5f, Vector3.down, false, Color.red, 6.5f);
    }
}