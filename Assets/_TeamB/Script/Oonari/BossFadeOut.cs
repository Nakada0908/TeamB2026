using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using System.Collections;

public class BossFadeOut : MonoBehaviour
{
    public Image fadeImage; //”’‰æ‘œ

    public float fadeSpeed = 1.0f; //‘¬‚³’²ß
    private bool isFadeOut = false;
    private bool check = false;
    public BossLapCount bosslapcount;


    private void Start()
    {
        Color fadeColor = fadeImage.color;
        fadeColor.a = 0;
        fadeImage.color = fadeColor;
      
    }
    private void Update()
    {
        if (check == true)
        {
            return;
        }
        if (bosslapcount.lapCount > 1)
        {
            check = true;
            Debug.Log("hule-doaut");
            FadeOut();
        }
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
