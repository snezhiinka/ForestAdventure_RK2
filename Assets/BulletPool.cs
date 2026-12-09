using UnityEngine;
using System.Collections.Generic;

public class BulletPool : MonoBehaviour
{
    private GameObject bulletPrefab;

    private Queue<GameObject> availableBullets =
        new Queue<GameObject>();

    public void Initialize(GameObject prefab, int count)
    {
        bulletPrefab = prefab;

        for (int i = 0; i < count; i++)
        {
            GameObject bullet = CreateBullet();
            availableBullets.Enqueue(bullet);
        }
    }

    GameObject CreateBullet()
    {
        GameObject bullet = Instantiate(bulletPrefab);

        bullet.SetActive(false);
        bullet.transform.SetParent(transform);

        EnemyBulletA10 projectile =
            bullet.GetComponent<EnemyBulletA10>();

        if (projectile != null)
            projectile.SetPool(this);

        return bullet;
    }

    public GameObject GetBullet(Vector3 position,
                                Quaternion rotation)
    {
        GameObject bullet = null;

        while (availableBullets.Count > 0 && bullet == null)
        {
            bullet = availableBullets.Dequeue();
        }

        if (bullet == null)
            bullet = CreateBullet();

        bullet.transform.SetPositionAndRotation(
            position, rotation);

        bullet.SetActive(true);

        return bullet;
    }

    public void ReturnBullet(GameObject bullet)
    {
        if (bullet == null || !bullet.activeSelf)
            return;

        bullet.SetActive(false);

        availableBullets.Enqueue(bullet);
    }
}