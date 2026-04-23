using UnityEngine;
using System.Collections.Generic;

public class Base : MonoBehaviour, IDamageable
{
 public int health = 100;
 public string entityname;

    public static List<IDamageable> AllTargets = new List<IDamageable>();

    protected virtual void OnEnable() => AllTargets.Add(this);
    protected virtual void OnDisable() => AllTargets.Remove(this);

    public void TakeDamage(int damage)
    {
        health -= damage;
        Debug.Log(gameObject.name + " took " + damage );
        if(health <= 0) Die();

    }

    public virtual void Die()
    {
        Debug.Log(gameObject.name + " has died.");
        Destroy(gameObject);
    }

}
