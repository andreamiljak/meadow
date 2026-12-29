using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private float speed = 5f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
    
    }

    void Update()
    {
       Vector3 direction = Vector3.zero;                         

        if (Keyboard.current.wKey.isPressed == true)
        {
            direction.x += 1;                                     
        }
        if(Keyboard.current.aKey.isPressed == true)
        {
            direction.z += 1;
        }
        if(Keyboard.current.sKey.isPressed == true)
        {
            direction.x -= 1;
        }
        if(Keyboard.current.dKey.isPressed == true)
        {
            direction.z -= 1;
        }

        transform.position += direction.normalized * speed * Time.deltaTime;   
    }
}
