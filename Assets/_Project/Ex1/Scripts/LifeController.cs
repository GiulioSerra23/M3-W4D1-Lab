using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LifeController : MonoBehaviour
{
    [SerializeField] private ON_DEFEAT_BEHAVIOR _deathBehavior;
    [SerializeField] private int _maxHp;
    [SerializeField] private int _currentHp;
    [SerializeField] private float _lifeSpan;

    private enum ON_DEFEAT_BEHAVIOR
    {
        NONE = 0,
        DISABLE = 1,
        DESTROY = 2
    }

    public float LifeSpan { get => _lifeSpan; set => _lifeSpan = value; } 

    public int MaxHp { get => _maxHp; set => SetMaxHp(value); }

    public int Hp { get => _currentHp; set => SetHp(value); }  

    public void SetMaxHp(int maxHp) => _maxHp = maxHp;

    private void SetHp(int hp)
    {
        hp = Mathf.Clamp(hp, 0, _maxHp);

        if (hp != _currentHp)
        {
            _currentHp = hp;
        }

        if (_currentHp <= 0)
        {
            OnDefeatBehavior();
        }
    }

    private void OnDefeatBehavior()
    {
        switch (_deathBehavior)
        {
            case ON_DEFEAT_BEHAVIOR.NONE:
                break;

            case ON_DEFEAT_BEHAVIOR.DISABLE:
                gameObject.SetActive(false);
                break;

            case ON_DEFEAT_BEHAVIOR.DESTROY:
                Destroy(gameObject, _lifeSpan);
                break;
        }
    }

    public void AddHp(int amount) => SetHp(_currentHp + amount);

    public void TakeDamage(int amount) => SetHp(_currentHp - amount);  
}
