using System.Collections;
using UnityEngine;
using UnityEngine.Rendering.Universal;


public class FlickeringLight : MonoBehaviour
{
    private Light2D lightComponent;
    public float flickerSpeed;
    public float min;
    public float max;

    private void Start()
    {
        lightComponent = GetComponent<Light2D>();
        StartCoroutine(Flicker());
    }

    private IEnumerator Flicker()
    {
        lightComponent.intensity = Random.Range(min, max);
        yield return new WaitForSeconds(flickerSpeed + Random.Range(-0.1f, 0.1f));
        StartCoroutine(Flicker());
    }
}
