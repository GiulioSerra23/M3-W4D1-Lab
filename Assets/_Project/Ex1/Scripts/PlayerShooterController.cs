

using UnityEngine;

public class PlayerShooterController : MonoBehaviour
{
    [SerializeField] private Bullet _bullet;
    [SerializeField] private float _fireRate = 0.5f;
    [SerializeField] private float _fireRange = 7f;
    [SerializeField] private AudioClip _shootClip;

    private AudioSource _shootSource;
    private float _lastShot;

    public GameObject FindNearestEnemy()
    {
        GameObject[] enemies = GameObject.FindGameObjectsWithTag(Tags.Enemy);

        GameObject nearestEnemy = null;

        float minDistance = _fireRange;

        foreach (GameObject enemy in enemies)
        {
            float distance = Vector2.Distance(transform.position, enemy.transform.position);

            if (distance <= minDistance)
            {
                minDistance = distance;
                nearestEnemy = enemy;
            }
        }

        return nearestEnemy;
    }

    private void AudioShoot()
    {
        if (_shootSource == null) _shootSource = GetComponentInChildren<AudioSource>();
        if (_shootSource != null)
        {
            _shootSource.clip = _shootClip;
            _shootSource.Play();
        }
    }

    private bool CanShotNow()
    {
        return Time.time - _lastShot > _fireRate;
    }

    private void Shoot()
    {
        GameObject nearestEnemy = FindNearestEnemy();
        if (nearestEnemy == null) return;

        Vector2 direction = (nearestEnemy.transform.position - transform.position).normalized;

        Bullet clonedBullet = Instantiate(_bullet);
        clonedBullet.transform.position = transform.position;
        clonedBullet.SetUp(direction);
        
        AudioShoot();
    }

    public void TryToShoot()
    {
        if (CanShotNow())
        {
            Shoot();
            _lastShot = Time.time;
        }
    }

    private void Update()
    {
        if (Input.GetButtonDown("Fire1"))
        {
            TryToShoot();
        }
    }
}
