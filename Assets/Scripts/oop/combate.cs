using UnityEngine;

public class combate : MonoBehaviour
{
    void Update()
    {
        
        if (Input.GetKeyDown(KeyCode.Space))
        {

            for (int i = Base.AllTargets.Count - 1; i >= 0; i--)
            {
                Base.AllTargets[i].TakeDamage(10);  
            }

        }
    }
}
