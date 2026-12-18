using System.Collections.Generic;
using UnityEngine;

public class ProjectilePool : MonoBehaviour
{
    public Projectile projectilePrefab;
    public int initialPoolSize = 30;

    private readonly Queue<Projectile> _available = new Queue<Projectile>();
    private readonly List<Projectile> _allProjectiles = new List<Projectile>();

    private void Awake()
    {
        for (int i = 0; i < initialPoolSize; i++)
        {
            Projectile proj = CreateNewProjectile();
            proj.gameObject.SetActive(false);
            _available.Enqueue(proj);
        }
    }

    private Projectile CreateNewProjectile()
    {
        Projectile proj = Instantiate(projectilePrefab, transform);
        _allProjectiles.Add(proj);
        return proj;
    }

    public Projectile Get()
    {
        Projectile proj = _available.Count > 0 ? _available.Dequeue() : CreateNewProjectile();
        proj.gameObject.SetActive(true);
        return proj;
    }

    public void Release(Projectile proj)
    {
        if (proj == null) return;
        proj.gameObject.SetActive(false);
        if (!_available.Contains(proj))
        {
            _available.Enqueue(proj);
        }
    }

    public void ReturnAll()
    {
        for (int i = 0; i < _allProjectiles.Count; i++)
        {
            if (_allProjectiles[i] != null && _allProjectiles[i].gameObject.activeSelf)
            {
                _allProjectiles[i].ReturnToPool();
            }
        }
    }
}