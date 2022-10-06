using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Experimental.Rendering.Universal;


public class AI_Light : MonoBehaviour
{
    public Light2D lightSource;


    private void OnTriggerEnter2D(Collider2D collision)
    {
        lightSource.intensity = 0.8f;
    }
    private void OnTriggerExit2D(Collider2D collision)
    {
        lightSource.intensity = 0.4f;
    }
}
