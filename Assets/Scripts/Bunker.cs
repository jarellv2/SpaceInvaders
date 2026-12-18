using UnityEngine;

public class Bunker : MonoBehaviour
{
    public int health = 5;
    private int _maxHealth;
    private SpriteRenderer _sr;

    private void Awake()
    {
        _maxHealth = health;
        _sr = GetComponent<SpriteRenderer>();
    }

    public void TakeHit()
    {
        health--;
        if (health <= 0)
        {
            Destroy(gameObject);
            return;
        }

        float ratio = (float)health / _maxHealth;
        if (_sr != null)
        {
            _sr.color = new Color(0.1f, 0.3f + 0.7f * ratio, 0.1f, 1f);
        }
        transform.localScale = new Vector3(transform.localScale.x, 0.4f + 0.4f * ratio, 1f);
    }
}