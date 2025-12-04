

using UnityEngine;

public class PlayerController : MonoBehaviour
{    
    private TopDownMover2D _mover;
    private PlayerShooterController _shooter;
    private AnimationParamHandler _animHandler;
    private LifeController _lifeController;
    private bool _isAlive = true;
    
    public bool IsAlive { get => _isAlive; set => _isAlive = value; }

    private void Awake()
    {
        _lifeController = GetComponent<LifeController>();
        _mover = GetComponent<TopDownMover2D>();
        _shooter = GetComponent<PlayerShooterController>();
        _animHandler = GetComponent<AnimationParamHandler>();
    }

    public void Die()
    {
        if (_lifeController.Hp <=  0)
        {
            _isAlive = false;
            _animHandler.SetIsDead(true);
        }
    }

    private void Update()
    {
        if (!_isAlive)
        {
            _mover.SetAndNormalizeInput(Vector2.zero);
            return;
        }

        float h = Input.GetAxisRaw("Horizontal");
        float v = Input.GetAxisRaw("Vertical");

        Vector2 input = new Vector2(h, v);

        if (h != 0 || v != 0)
        {
            _animHandler.SetDirectionalSpeed(input);
        }

        _animHandler.SetAbsoluteSpeed(input);

        _mover.SetAndNormalizeInput(input);
    }
}
