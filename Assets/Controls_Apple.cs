using UnityEngine;

public class Controls_Apple : MonoBehaviour
{
    Animator Apple_Control;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Apple_Control= GetComponent<Animator>();
    }

    // Update is called once per frame
    void Update()
    {
        float vertical;
        float horizontal;
      


        vertical = Input.GetAxis("Vertical");
        horizontal = Input.GetAxis("Horizontal");
    
        
        if (vertical > 0) //player pressed up 
        { Apple_Control.SetInteger("Direction", 0);
            Apple_Direction.lastdirection = 0;
         }
        if (vertical < 0) //player pressed down or no vertical input
        { Apple_Control.SetInteger("Direction", 1);
            Apple_Direction.lastdirection = 1;
        }

        if (horizontal > 0)
        { Apple_Control.SetInteger("Direction", 3);
            Apple_Direction.lastdirection = 3;
        }
        if (horizontal < 0)
        { Apple_Control.SetInteger("Direction", 2);
            Apple_Direction.lastdirection = 2;
        }

        if ((horizontal == 0)&& (vertical == 0)) { Apple_Control.SetInteger("Direction", Apple_Direction.lastdirection + 10); }
        
 
    }
}
