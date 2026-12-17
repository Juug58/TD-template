using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Turret : MonoBehaviour
{
    // цель турели
    [HideInInspector]
    public Transform target;
    // область действия турели
    public float range = 8f;
    // часть, которая должна вращаться
    public Transform partToRotate;
    // скорость поворота
    public float turnSpeed = 10;

    // объект пули
    public GameObject bulletPrefab;
    // точка, из которой вылетают снаряды
    public Transform firePoint;

    private AudioSource audioSource;
    // частота выстрелов
    public float fireRate = 1f; // 1 пуля каждую секунду
    private float fireCountdown = 0f;

    void Start()
    {
        audioSource = GetComponent<AudioSource>();
        // обновление цели каждые 0.3 секунды
        InvokeRepeating("UpdateTarget", 0f, 0.3f);
    }

    void Update()
    {
        // если цели нет, выходим из метода
        if (target == null)
            return;

        // вращение турели в сторону цели
        Rotate();

        // если таймер вышел
        if (fireCountdown <= 0f)
        {
            // стрельба
            Shoot();
            // обновляем таймер
            fireCountdown = 1f / fireRate;
        }
        // отнимаем таймер каждую секунду
        fireCountdown -= Time.deltaTime;
    }

    void UpdateTarget()
    {
        // получаем всех врагов, находящихся на карте
        GameObject[] enemies = GameObject.FindGameObjectsWithTag("Enemy");
        // создаём переменную для поиска наименьшей дистанции и даём ей максимальное значение
        float shortestDistance = Mathf.Infinity;
        // создаём переменную для объекта, который ближе всего к турели
        GameObject nearestEnemy = null;

        // проходим весь массив врагов
        foreach (GameObject enemy in enemies)
        {
            // замеряем дистанцию до каждого из них
            float distanceToEnemy = Vector3.Distance(transform.position, enemy.transform.position);
            // постоянно обновляем значение дистанции
            if (distanceToEnemy < shortestDistance)
            {
                shortestDistance = distanceToEnemy;
                nearestEnemy = enemy;
            }
        }

        // если удалось найти самого ближайшего противника и он в зоне поражения
        if (nearestEnemy != null && shortestDistance <= range)
        {
            // этот объект является целью турели
            target = nearestEnemy.transform;
        }
        else // иначе
        {
            // цель равна null, цели нет
            target = null;
        }
    }

    // вращение турели
    void Rotate()
    {
        // получаем направление
        Vector3 dir = target.position - transform.position;
        // преобразуем его в
        Quaternion lookRotation = Quaternion.LookRotation(dir);
        Vector3 rotation = Quaternion.Lerp(partToRotate.rotation, lookRotation, Time.deltaTime * turnSpeed).eulerAngles;

        partToRotate.rotation = Quaternion.Euler(0f, rotation.y, 0f);
    }

    void Shoot()
    {
        // создаём пулю
        GameObject bulletGO = (GameObject)Instantiate(bulletPrefab, firePoint.position, firePoint.rotation);
        audioSource.Play();
        // получаем у пули компонент Bullet и записываем его в переменную
        Bullet bullet = bulletGO.GetComponent<Bullet>();
        // если у пули есть этот компонент
        if (bullet != null)
        {
            // говорим пуле преследовать цель
            bullet.Seek(target);
        }
    }

    // рисуем сферу вокруг турели
    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, range);
    }
}