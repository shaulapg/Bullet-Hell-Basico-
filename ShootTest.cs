using System.Collections;
using UnityEngine;

public class ShootTest : MonoBehaviour
{
    [SerializeField] private float _shootCooldown;
    [SerializeField] private RadialShotSettings _shotSettings;
    [SerializeField] private float _shootingDuration = 10f;
    [SerializeField] private float _initialDelay = 10f;

    private void Start()
    {
        StartCoroutine(ShootRoutine());
    }

    private IEnumerator ShootRoutine()
    {
        yield return new WaitForSeconds(_initialDelay);
        float endTime = Time.time + 10f;
        while (Time.time < endTime)
        {
            ShotAttack.RadialShot(transform.position, transform.up, _shotSettings);
            yield return new WaitForSeconds(_shootCooldown);
        }
    }
}