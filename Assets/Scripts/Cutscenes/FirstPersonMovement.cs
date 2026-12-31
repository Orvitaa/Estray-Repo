using UnityEngine;
using System.Collections;

public class FirstPersonMovement : MonoBehaviour
{
    public Vector3 startPosition;
    public Vector3 endPosition;

    public Vector3 offset;

    public Sprite[] sprites;
    private SpriteRenderer sr;
    public float startScale;
    public float endScale;
    public float startDelay;
    private bool firstMovementDone = false;
    public float darkness = 0;

    public float duration = 5;
    public float respawnDelay = 2;
    public float acceleration = 2;

    private void Start()
    {
        sr = GetComponent<SpriteRenderer>();
        StartCoroutine(Movement());
    }

    private IEnumerator Movement()
    {
        if (!firstMovementDone)
        {
            yield return new WaitForSeconds(startDelay);
            firstMovementDone = true;
        }

        sr.sprite = sprites[Random.Range(0,sprites.Length-1)];
        float elapsed = 0f;

        while (elapsed < duration)
        {
            float t = elapsed / duration;
            float progress = Mathf.Pow(t, acceleration);

            float brightness = Mathf.Lerp(0f, 1f - darkness, t);

            transform.localPosition = Vector3.Lerp(startPosition, endPosition + offset, progress);
            transform.localScale = Vector3.Lerp(new Vector3(startScale, startScale, startScale), new Vector3(endScale, endScale, endScale), progress);
            sr.color = new Color(brightness, brightness, brightness, 1f);


            elapsed += Time.deltaTime;
            yield return null;
        }

        transform.localPosition = endPosition;
        transform.localScale = new Vector3(endScale, endScale, endScale);

        yield return new WaitForSeconds(respawnDelay);
        StartCoroutine(Movement());
    }
}