using System.Net.Sockets;
using UnityEngine;

public class shoot : MonoBehaviour
{
    [SerializeField] private GameObject bulletPrefab;
    [SerializeField] private Transform muzzle;

    [SerializeField] private float bulletForce;
    [HideInInspector] public float shootKeyPressed;

    private bool hasShot;

    private void Update()
    {
        if(shootKeyPressed == 0f)
            hasShot = false;

        if (shootKeyPressed != 0f && !hasShot)
            Shoot();
    }

    private void Shoot()
    {
        GameObject bullet = Instantiate(bulletPrefab, muzzle.position, Quaternion.identity);
        bullet.GetComponent<Rigidbody>().AddForce(muzzle.forward * bulletForce);
        hasShot = true;
    }
}