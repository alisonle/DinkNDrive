using UnityEngine;
using TMPro;
using System.Collections;

public class ScorePopup : MonoBehaviour
{
    public TextMeshProUGUI popupText;
    public float holdDuration = 1.2f;
   

    public void ShowPopup(string message)
    {
        Debug.Log("ShowPopup called with: " + message);
        gameObject.SetActive(true);
        StopAllCoroutines();
        StartCoroutine(AnimatePopup(message));
    }

    IEnumerator AnimatePopup(string message)
    {
        Debug.Log("AnimatePopup started");
        popupText.text = message;
        popupText.alignment = TextAlignmentOptions.Center;

        float elapsed = 0f;
        float bounceTime = 0.35f;

        transform.localScale = Vector3.zero;
        Debug.Log("Starting bounce in animation");

        while (elapsed < bounceTime)
        {
            elapsed += Time.unscaledDeltaTime;
            float t = elapsed / bounceTime;
            float scale = Mathf.Sin(t * Mathf.PI) * 0.3f + t;
            transform.localScale = Vector3.one * Mathf.Clamp(scale, 0f, 1.25f);
            yield return null;
        }

        Debug.Log("Bounce in done - scale is: " + transform.localScale);
        transform.localScale = Vector3.one;

        yield return new WaitForSecondsRealtime(holdDuration);
        Debug.Log("Hold done, starting fade out");

        float fadeTime = 0.4f;
        elapsed = 0f;
        Color startColor = popupText.color;
        Debug.Log("PopupText color alpha before fade: " + startColor.a);

        while (elapsed < fadeTime)
        {
            elapsed += Time.unscaledDeltaTime;
            float alpha = Mathf.Lerp(1f, 0f, elapsed / fadeTime);
            popupText.color = new Color(startColor.r, startColor.g, startColor.b, alpha);
            transform.localPosition += Vector3.up * 80f * Time.unscaledDeltaTime;
            yield return null;
        }

        Debug.Log("Fade done - hiding popup");
        popupText.color = new Color(startColor.r, startColor.g, startColor.b, 1f);
        transform.localPosition = Vector3.zero;
        gameObject.SetActive(false);
    }
}