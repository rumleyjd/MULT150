using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class lamp_animations : MonoBehaviour
{
    Animator anim;
    Animator anim_2;

    // Start is called before the first frame update
    void Start()
    {
        anim = GetComponent<Animator>();
        anim_2 = transform.Find("Base/Pole/Bottom/Light").GetComponent<Animator>();
    }

    // Update is called once per frame
    void Update()
    {
        if(Input.GetKey(KeyCode.W)) {
            anim.SetTrigger("Scale");
            anim_2.SetTrigger("StopColor");
        }
        if(Input.GetKey(KeyCode.A)) {
            anim.SetTrigger("Idle");
            anim_2.SetTrigger("Color");
        }
        if(Input.GetKey(KeyCode.S)) {
            anim.SetTrigger("Spin");
            anim_2.SetTrigger("StopColor");
        }
        if(Input.GetKey(KeyCode.D)) {
            anim.SetTrigger("Hover");
            anim_2.SetTrigger("StopColor");
        }
    }
}
