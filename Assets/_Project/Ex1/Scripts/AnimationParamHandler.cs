using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AnimationParamHandler : MonoBehaviour
{
    [SerializeField] private string _vSpeedName = "vSpeed";
    [SerializeField] private string _hSpeedName = "hSpeed";
    [SerializeField] private string _absSpeedName = "absSpeed";
    [SerializeField] private string _isDeadName = "isDead";
    [SerializeField] private string _isHitName = "isHit";

    private Animator _anim;

    private void Awake()
    {
        _anim = GetComponentInChildren<Animator>();
    }

    public void SetDirectionalSpeed(Vector2 speed)
    {
        SetHorizontalSpeed(speed.x);
        SetVerticalSpeed(speed.y);
    }
       
    public void SetHorizontalSpeed(float speed)
    {
        _anim.SetFloat(_hSpeedName, speed);
    }

    public void SetVerticalSpeed(float speed)
    {
        _anim.SetFloat(_vSpeedName, speed);
    }

    public void SetAbsoluteSpeed(Vector2 input)
    {
        _anim.SetFloat(_absSpeedName, input.sqrMagnitude > 0.1 ? 1f : 0f);
    }

    public void SetIsDead(bool isDead)
    {
        _anim.SetBool(_isDeadName, isDead);
    }

    public void SetIsHit(bool isHit)
    {
        _anim.SetBool(_isHitName, isHit);
    }
}
