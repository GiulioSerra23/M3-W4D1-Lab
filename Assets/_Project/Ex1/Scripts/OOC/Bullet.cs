

using Unity.Collections;
using UnityEngine;

public class Bullet : MonoBehaviour
{
    [SerializeField] private float _lifeSpan = 7f;
    [SerializeField] private float _speed = 2f;
    [SerializeField] private int _damage = 10;

    private Rigidbody2D _rb;
    private EnemyController _enemy;
    private AnimationParamHandler _animHandler;

    private void Awake()
    {
        Destroy(gameObject, _lifeSpan);
        _enemy = GetComponent<EnemyController>();
        _animHandler = GetComponent<AnimationParamHandler>();
    }

    public void SetUp(Vector2 direction)
    {
        if (_rb == null) _rb = GetComponent<Rigidbody2D>();
        
         _rb.velocity = direction * _speed;
    }

    private void HasHit()
    {
        _rb.velocity = Vector2.zero;
        _animHandler.SetIsHit(true);
        Destroy(gameObject, 1f);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        HasHit();

        EnemyController enemy = collision.gameObject.GetComponent<EnemyController>();

        if (enemy != null)
        {
            enemy.Hit(_damage, 1.5f);
            enemy.Die();
        }        
    }
}
