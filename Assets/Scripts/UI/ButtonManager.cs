using UnityEngine;

public class ButtonManager : MonoBehaviour
{
    public void EnterTitleScene()
    {
        SoundManager.Instance.playUIButton();
        GameManager.instance.EnterTitleScene();
    }
    // can't be bothered to change the name
    public void EnterGameScene()
    {
        SoundManager.Instance.playUIButton();
        GameManager.instance.EnterTutorial();
    }
    public void EnterWinScene()
    {
        SoundManager.Instance.playUIButton();
        GameManager.instance.EnterWinScene();
    }
    public void EnterLoseScene()
    {
        SoundManager.Instance.playUIButton();
        GameManager.instance.EnterLoseScene();
    }

    public void QuitGame()
    {
#if UNITY_STANDALONE
        Application.Quit();
#endif
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }
}
