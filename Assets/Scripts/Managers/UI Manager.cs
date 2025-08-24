using System;
using Microsoft.Unity.VisualStudio.Editor;
using TMPro;
using UnityEngine;
using Image = UnityEngine.UI.Image;

public class UIManager : MonoBehaviour
{
    public static UIManager instance;

    [SerializeField] GameObject waveNum;
    private TMP_Text tWaveNum;
    [SerializeField] GameObject scoreNum;
    private TMP_Text tScoreNum;
    [SerializeField] private GameObject fadeOutPanel;
    private Image fadeOutImage; 


    private void Awake()
    {
        // if the current instance hasn't been assigned, that means this object is the first instance of this class.
        if (instance == null)
        {
            // Set the instance to this object.
            instance = this;
        }
        else
        {
            // if the instance already exist and it's not this object
            if (instance != this)
            {
                // destroy this one
                Destroy(gameObject);
            }
        }
    }

    void Start()
    {
        fadeOutImage = fadeOutPanel.GetComponent<Image>();
        if (waveNum != null)
        {
            tWaveNum = waveNum.GetComponent<TMP_Text>();
            tScoreNum = scoreNum.GetComponent<TMP_Text>();            
        }
    }

    public void changeUI()
    {
        UpdateWave();
        UpdateScore();
    }
    void UpdateScore()
    {
        tScoreNum.text = GameManager.instance.GetScore().ToString();
    }

    void UpdateWave()
    {
        tWaveNum.text = WaveManager.Instance.DisplayWave.ToString();
    }

    // these two functions will be called repeatedly
    // and only return true once they're done changing the panel
    /// <summary>
    /// Fades the screen to black.
    /// </summary>
    /// <param name="percentChange">How far does it go to this goal.</param>
    /// <returns></returns>
    public bool FadeOut(float percentChange)
    {
        fadeOutPanel.SetActive(true);

        // increase the opacity
        Color color = fadeOutImage.color;
        color.a = Math.Clamp(color.a + percentChange, 0f, 1f);
        fadeOutImage.color = color;

        return color.a == 1f;
    }

    public bool FadeIn(float percentChange)
    {
        // decrease the opacity
        Color color = fadeOutImage.color;
        color.a = Math.Clamp(color.a - percentChange, 0f, 1f);
        fadeOutImage.color = color;

        return color.a == 0f;
    }
}
