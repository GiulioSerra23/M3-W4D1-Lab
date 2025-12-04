

using System.Threading;
using UnityEngine;

public class EnemyController : MonoBehaviour
{
    [SerializeField] private float _speed = 3;
    [SerializeField] private int _damage = 30;
    [SerializeField] private AudioClip _deathClip1;
    [SerializeField] private AudioClip _deathClip2;

    private AudioSource _deathSource;

    private AnimationParamHandler _animHandler;
    private PlayerController _player;
    private LifeController _lifeController;
    private float _timer;
    private bool _isHit = false;
    private bool _isAlive = true;

    public bool IsAlive { get => _isAlive; set => _isAlive = value; }

    private void Awake()
    {
        _animHandler = GetComponent<AnimationParamHandler>();
        _lifeController = GetComponent<LifeController>();
        _player = FindObjectOfType<PlayerController>();
        _deathSource = GetComponentInChildren<AudioSource>();
    }
    
    private void DeathAudio()
    {
        if (_lifeController != null && _lifeController.Hp <= 0)
        {
            if (_deathSource != null)
            {
                _deathSource.transform.SetParent(null);

                AudioClip clipChosen = Random.value < 0.5f ? _deathClip1 : _deathClip2;

                _deathSource.clip = clipChosen;
                _deathSource.PlayDelayed(1.5f);

                Destroy(_deathSource.gameObject, _deathSource.clip.length + 1.5f);
            }
        }        
    }

    private void EnemyMovement()
    {
        if (_player != null)
        {

            Vector2 currentPos = transform.position;
            Vector2 targetPos = _player.transform.position;

            Vector2 direction = (targetPos - currentPos);

            if (!_player.IsAlive)
            {
                direction = Vector2.zero;
                _animHandler.SetAbsoluteSpeed(direction);

                return;
            }

            Vector2 NewPos = Vector2.MoveTowards(currentPos, targetPos, _speed * Time.deltaTime);

            transform.position = NewPos;

            if (direction.x  != 0 || direction.y != 0 )
            {
                _animHandler.SetDirectionalSpeed(direction);
            }           

            _animHandler.SetAbsoluteSpeed(direction);
        }       
    }

    public void Die()
    {
        if (_lifeController != null && _lifeController.Hp <= 0)
        {
            _isAlive = false;
            _animHandler.SetIsDead(true);

            DeathAudio();
        }
    }   

    public void Hit(int damage, float duration)
    {
        _isHit = true;
        _lifeController.TakeDamage(damage);
        _animHandler.SetIsHit(true);

        _timer = duration;
    }

    private void Update()
    {
        _timer -= Time.deltaTime;
        if (_timer < 0 )
        {
            _animHandler.SetIsHit(false);
            _isHit = false;
        }
    }

    private void FixedUpdate()
    {
        if (_isAlive && !_isHit)
        {
            EnemyMovement();
        }       
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        PlayerController player = collision.gameObject.GetComponent<PlayerController>();
        LifeController life = collision.collider.GetComponent<LifeController>();

        if (player != null)
        {
            life.TakeDamage(_damage);
            player.Die();
        }
    }
}
