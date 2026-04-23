using UnityEngine;

public class Gun : MonoBehaviour
{
    BulletPooling bulletPooler;
    private void Start()
    {
        bulletPooler = BulletPooling.instance;
    }

   

    void Update()
    {
        if(Input.GetKeyDown(KeyCode.Space))
        {
            shoot();
        }
    }

    void shoot()
    {
               bulletPooler.SpawnFromPool("Bullet", transform.position, transform.rotation);
    }
}
