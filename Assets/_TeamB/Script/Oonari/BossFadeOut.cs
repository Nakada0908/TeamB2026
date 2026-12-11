using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using System.Collections;

public class BossFadeOut : MonoBehaviour
{
    public Image fadeImage; //îíâÊëú

    public float fadeSpeed = -1.0f; //ë¨Ç≥í≤êﬂ

    private bool isFadeOut = false;

    public BossLapCount bosslapcount;



    private void Start()
    {
        Color fadeColor = fadeImage.color;
        fadeColor.a = 0;
        fadeImage.color = fadeColor;
        FadeOut();


    }
    private void FadeOut()
    {
        isFadeOut = true;
        if (isFadeOut)
        {
            StartCoroutine(SceneLoadout());
        }
    }
    IEnumerator SceneLoadout()
    {
        Color fadeColor = fadeImage.color;
        fadeColor.a = 0;
        fadeImage.color = fadeColor;
        while (fadeImage.color.a < 1)
        {
            fadeImage.color += new Color(0, 0, 0, fadeSpeed * Time.deltaTime);
            yield return null;
        }

    }
}
