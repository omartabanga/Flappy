using UnityEngine;

public class myPlayer : Base
{
    public static myPlayer Instance;
    private void Awake()
    {
        if(Instance == null)
        {
            Instance = this;
        }
    }
    public override void Die()
    {
      
       Debug.Log("you died");

    }
}
