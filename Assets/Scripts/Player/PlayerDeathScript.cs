using System.Collections;
using UnityEngine;

public class PlayerDeathScript : MonoBehaviour
{
    [SerializeField] Vector3 respawnPos = Vector3.zero;
    public void OnDied()
    {
        PlayerController pC = GetComponent<PlayerController>(); //gets player controller script and sets health to max
        pC.Health = pC.maxHealth;

        // handle a mid-wave death and restart the wave
        WaveManager.Instance.ResetWave();
    }

    public void ResetPosition()
    {
        transform.position = respawnPos;
    }

    public void OnOutOfLives()
    {
        SoundManager.Instance.PauseBG();
        GameManager.instance.EnterLoseScene();
    }

    public void StartDeathAnim()
    {
        StartCoroutine(DeathAnim());
    }

    IEnumerator DeathAnim()
    {
        float time = 0.75f;
        SpriteRenderer rend = gameObject.GetComponent<SpriteRenderer>();
        Color col = rend.color;
        for (int i = 0; i < 25; i++)
        {
            yield return new WaitForSeconds(time / 25.0f);
            rend.color = new Color(col.r, col.g, col.b, col.a * (25 - 1 - i) / 25.0f);
        }
        rend.enabled = false;
        
    }

}
