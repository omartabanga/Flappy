using UnityEngine;

public class enemy : Base
{
    public override void Die()
    {
        Debug.Log("you killed him");
        Destroy(gameObject);
    }
}
