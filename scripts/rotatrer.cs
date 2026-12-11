using UnityEngine;

public class rotatrer : MonoBehaviour
{
   
    // Update is called once per frame
    void Update()
    {
       transform.Rotate(new Vector3(15, 30, 45)* Time.deltaTime);
        
    }
}
