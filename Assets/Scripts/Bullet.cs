using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Bullet : MonoBehaviour
{
    // цель, за которой должна следовать пуля
    private Transform target;
    // скорость пули
    public float speed;

    public AudioClip hitSound;
    // метод для преследования цели
    public void Seek(Transform _target)
    {
        // получаем цель
        target = _target;
    }

    void Update()
    {
        // если у пули нет цели
        if (target == null)
        {
            // уничтожить её
            Destroy(gameObject);
            return;
        }

        // получаем направление
        Vector3 dir = target.position - transform.position;
        // высчитываем расстояние между пулей и целью
        float distance = Vector3.Distance(target.position, transform.position);

        // если расстояние между пулей и целью меньше 1
        if (distance <= 1f)
        {
            // попадание в цель
            HitTarget();
            return;
        }

        // пуля движется к цели с определённой скоростью, относительно мира
        transform.Translate(dir.normalized * speed * Time.deltaTime, Space.World);
    }

    void HitTarget()
    {
        AudioSource.PlayClipAtPoint(hitSound, transform.position, 10f);
        // уничтожить пулю
        Destroy(gameObject);
        // уничтожить противника
        Destroy(target.gameObject);
    }
}