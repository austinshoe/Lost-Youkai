using System;
using UnityEngine;
using UnityEngine.Audio;

public class SoundManager : MonoBehaviour
{
    public static SoundManager Instance;
    public AudioMixerGroup sfxMixerGroup;
    private AudioSource bgMusicSource;
    private AudioSource sFXPrioritySource;
    private AudioSource sFXMusicSource;
    public AudioClip titleTheme;
    public AudioClip[] bgTheme;
    public AudioClip bagOpen;
    public AudioClip dronePass;
    public AudioClip enemyFire;

    public AudioClip ghostAttack;
    public AudioClip ghostCollected;
    public AudioClip ghostDeath;
    public AudioClip hitEnemy;

    public AudioClip playerHit;
    public AudioClip richochet;
    public AudioClip stun;

    public AudioClip uiButton;
    public AudioClip warningBeep;
    public AudioClip usePowerUp;
    public AudioClip endTheme;

    //Check what type of music is being played at the moment
    public enum GameBG
    {
        None,
        TitleTheme,
        CherryBlossom,
        Seaside,
        Urban,
        water,
        graveyard,
        ScoreTheme
    }

    public GameBG CurrBG = GameBG.None;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }

    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        bgMusicSource = gameObject.AddComponent<AudioSource>();
        sFXMusicSource = gameObject.AddComponent<AudioSource>();
        sFXPrioritySource = gameObject.AddComponent<AudioSource>();
        bgMusicSource.loop = false;
        bgMusicSource.playOnAwake = false;
        sFXMusicSource.playOnAwake = false;
        sFXPrioritySource.playOnAwake = false;
        bgMusicSource.volume = 1f;
        bgMusicSource.priority = 0;
        sFXMusicSource.volume = 0.4f;
        sFXMusicSource.outputAudioMixerGroup = sfxMixerGroup;
        sFXPrioritySource.volume = 0.4f;
        sFXPrioritySource.priority = 1;
        sFXPrioritySource.outputAudioMixerGroup = sfxMixerGroup;
        PlayTitleTheme();

    }

    public void PlayTitleTheme()
    {
        bgMusicSource.Stop();
        bgMusicSource.clip = titleTheme;
        CurrBG = GameBG.TitleTheme;
        bgMusicSource.Play();
    }

    public void PlayScoreTheme()
    {
        bgMusicSource.Stop();
        bgMusicSource.clip = endTheme;
        CurrBG = GameBG.ScoreTheme;
        bgMusicSource.Play();
    }

    // stops the current track (if not already stopped) and starts playing the new one
    public void PlayBG(WaveSpawner.Environment environment)
    {
        float startIndex = 0.0f;
        switch (environment)
        {
            case WaveSpawner.Environment.CherryBlossom:
                if (CurrBG == GameBG.CherryBlossom || CurrBG == GameBG.Seaside || CurrBG == GameBG.Urban || CurrBG == GameBG.water  || CurrBG == GameBG.graveyard)
                {
                    startIndex = bgMusicSource.time;
                }
                bgMusicSource.Stop();
                bgMusicSource.clip = bgTheme[0];
                CurrBG = GameBG.CherryBlossom;
                bgMusicSource.Play();
                bgMusicSource.time = startIndex;
                break;
            case WaveSpawner.Environment.Seaside:
                if (CurrBG == GameBG.CherryBlossom || CurrBG == GameBG.Seaside || CurrBG == GameBG.Urban || CurrBG == GameBG.water  || CurrBG == GameBG.graveyard)
                {
                    startIndex = bgMusicSource.time;
                }
                bgMusicSource.Stop();
                bgMusicSource.clip = bgTheme[1];
                CurrBG = GameBG.Seaside;
                bgMusicSource.Play();
                bgMusicSource.time = startIndex;
                break;
            case WaveSpawner.Environment.Urban:
                if (CurrBG == GameBG.CherryBlossom || CurrBG == GameBG.Seaside || CurrBG == GameBG.Urban || CurrBG == GameBG.water  || CurrBG == GameBG.graveyard)
                {
                    startIndex = bgMusicSource.time;
                }
                bgMusicSource.Stop();
                bgMusicSource.clip = bgTheme[2];
                CurrBG = GameBG.Urban;
                bgMusicSource.Play();
                bgMusicSource.time = startIndex;
                break;
            case WaveSpawner.Environment.water:
                if (CurrBG == GameBG.CherryBlossom || CurrBG == GameBG.Seaside || CurrBG == GameBG.Urban || CurrBG == GameBG.water  || CurrBG == GameBG.graveyard)
                {
                    startIndex = bgMusicSource.time;
                }
                bgMusicSource.Stop();
                bgMusicSource.clip = bgTheme[3];
                CurrBG = GameBG.water;
                bgMusicSource.Play();
                bgMusicSource.time = startIndex;
                break;
            case WaveSpawner.Environment.graveyard:
                if (CurrBG == GameBG.CherryBlossom || CurrBG == GameBG.Seaside || CurrBG == GameBG.Urban || CurrBG == GameBG.water  || CurrBG == GameBG.graveyard)
                {
                    startIndex = bgMusicSource.time;
                }
                bgMusicSource.Stop();
                bgMusicSource.clip = bgTheme[4];
                CurrBG = GameBG.graveyard;
                bgMusicSource.Play();
                bgMusicSource.time = startIndex;
                break;
            default:
                bgMusicSource.Stop();
                break;
        }
    }

    // Pauses the currently playing BG
    public void PauseBG()
    {
        bgMusicSource.Pause();
    }

    // Stops playing the current BG
    public void StopBG()
    {
        bgMusicSource.Stop();
    }
    //dijfhbnksjdhfbndksjhbndfkjhb

    // Update is called once per frame
    void Update()
    {
        if (CurrBG == GameBG.TitleTheme)
        {
            //4, 116
            if (bgMusicSource.isPlaying && bgMusicSource.time >= 116f)
            {
                bgMusicSource.time = 4.0f; //loops from 4 seconds to 116 seconds
            }
        }
        else if (CurrBG == GameBG.CherryBlossom || CurrBG == GameBG.Seaside || CurrBG == GameBG.Urban || CurrBG == GameBG.water || CurrBG == GameBG.graveyard)
        {
            if (bgMusicSource.isPlaying && bgMusicSource.time >= 123.8f)
            {
                bgMusicSource.time = 26.8f; //loops from 4 seconds to 116 seconds
            }
        }
        else if (CurrBG == GameBG.ScoreTheme)
        {
            if (bgMusicSource.isPlaying && bgMusicSource.time >= 128f)
            {
                bgMusicSource.time = 0.0f; //loops from 0 seconds to 128 seconds
            }
        }
    }
    public void playBagOpen()
    {
        /*
        if (sFXMusicSource.isPlaying)
        {
            AudioSource tempSource = gameObject.AddComponent<AudioSource>();
            tempSource.outputAudioMixerGroup = sfxMixerGroup;
            tempSource.volume = 0.35f;
            tempSource.PlayOneShot(bagOpen);
            Destroy(tempSource, bagOpen.length + 0.3f);
        }
        else
        {
            sFXMusicSource.volume = 0.35f;
            sFXMusicSource.PlayOneShot(bagOpen);
        }*/
        sFXMusicSource.volume = 0.35f;
        sFXMusicSource.PlayOneShot(bagOpen);
    }
    public void playDronePass()
    {
        /*
        if (sFXMusicSource.isPlaying)
        {
            AudioSource tempSource = gameObject.AddComponent<AudioSource>();
            tempSource.outputAudioMixerGroup = sfxMixerGroup;
            tempSource.volume = 0.35f;
            tempSource.PlayOneShot(dronePass);
            Destroy(tempSource, dronePass.length + 0.3f);
        }
        else
        {
            sFXMusicSource.volume = 0.35f;
            sFXMusicSource.PlayOneShot(dronePass);
        }*/
        sFXMusicSource.volume = 0.35f;
        sFXMusicSource.PlayOneShot(dronePass);
    }

    public void playEnemyFire()
    {
        /*if (sFXMusicSource.isPlaying)
        {
            AudioSource tempSource = gameObject.AddComponent<AudioSource>();
            tempSource.outputAudioMixerGroup = sfxMixerGroup;
            tempSource.volume = 0.15f;
            tempSource.PlayOneShot(enemyFire);
            Destroy(tempSource, enemyFire.length + 0.3f);
        }
        else
        {
            sFXMusicSource.volume = 0.15f;
            sFXMusicSource.PlayOneShot(enemyFire);
        }*/
        sFXMusicSource.volume = 0.15f;
        sFXMusicSource.PlayOneShot(enemyFire);
    }

    public void playGhostAttack()
    {
        /*
        if (sFXMusicSource.isPlaying)
        {
            AudioSource tempSource = gameObject.AddComponent<AudioSource>();
            tempSource.outputAudioMixerGroup = sfxMixerGroup;
            tempSource.volume = 0.35f;
            tempSource.PlayOneShot(ghostAttack);
            Destroy(tempSource, ghostAttack.length + 0.3f);
        }
        else
        {
            sFXMusicSource.volume = 0.35f;
            sFXMusicSource.PlayOneShot(ghostAttack);
        }*/
        sFXMusicSource.volume = 0.35f;
        sFXMusicSource.PlayOneShot(ghostAttack);
    }

    public void playGhostCollected()
    {
        /*if (sFXMusicSource.isPlaying)
        {
            AudioSource tempSource = gameObject.AddComponent<AudioSource>();
            tempSource.outputAudioMixerGroup = sfxMixerGroup;
            tempSource.volume = 0.8f;
            tempSource.PlayOneShot(ghostCollected);
            Destroy(tempSource, ghostCollected.length + 0.3f);
        }
        else
        {
            sFXMusicSource.volume = 0.8f;
            sFXMusicSource.PlayOneShot(ghostCollected);
        }*/
        sFXPrioritySource.volume = 0.5f;
        sFXPrioritySource.PlayOneShot(ghostCollected);
    }

    public void playGhostDeath()
    {
        /*if (sFXMusicSource.isPlaying)
        {
            AudioSource tempSource = gameObject.AddComponent<AudioSource>();
            tempSource.outputAudioMixerGroup = sfxMixerGroup;
            tempSource.volume = 0.18f;
            tempSource.PlayOneShot(ghostDeath);
            Destroy(tempSource, ghostDeath.length + 0.3f);
        }
        else
        {
            sFXMusicSource.volume = 0.18f;
            sFXMusicSource.PlayOneShot(ghostDeath);
        }*/
        sFXPrioritySource.volume = 0.18f;
        sFXPrioritySource.PlayOneShot(ghostDeath);
    }

    public void playHitEnemy()
    {
        /*
        if (sFXMusicSource.isPlaying)
        {
            AudioSource tempSource = gameObject.AddComponent<AudioSource>();
            tempSource.outputAudioMixerGroup = sfxMixerGroup;
            tempSource.volume = 0.35f;
            tempSource.PlayOneShot(hitEnemy);
            Destroy(tempSource, hitEnemy.length + 0.3f);
        }
        else
        {
            sFXMusicSource.volume = 0.35f;
            sFXMusicSource.PlayOneShot(hitEnemy);
        }*/
        sFXMusicSource.volume = 0.35f;
        sFXMusicSource.PlayOneShot(hitEnemy);
    }

    public void playPlayerHit()
    {
        /*
        if (sFXMusicSource.isPlaying)
        {
            AudioSource tempSource = gameObject.AddComponent<AudioSource>();
            tempSource.outputAudioMixerGroup = sfxMixerGroup;
            tempSource.volume = 0.18f;
            tempSource.PlayOneShot(playerHit);
            Destroy(tempSource, playerHit.length + 0.3f);
        }
        else
        {
            sFXMusicSource.volume = 0.18f;
            sFXMusicSource.PlayOneShot(playerHit);
        }*/
        sFXPrioritySource.volume = 0.18f;
        sFXPrioritySource.PlayOneShot(playerHit);
    }

    public void playRichochet()
    {
        /*
        if (sFXMusicSource.isPlaying)
        {
            AudioSource tempSource = gameObject.AddComponent<AudioSource>();
            tempSource.outputAudioMixerGroup = sfxMixerGroup;
            tempSource.volume = 0.25f;
            tempSource.PlayOneShot(richochet);
            Destroy(tempSource, richochet.length + 0.3f);
        }
        else
        {
            sFXMusicSource.volume = 0.25f;
            sFXMusicSource.PlayOneShot(richochet);
        }*/
        sFXMusicSource.volume = 0.15f;
        sFXMusicSource.PlayOneShot(richochet);
    }

    public void playStun()
    {
        /*if (sFXMusicSource.isPlaying)
        {
            AudioSource tempSource = gameObject.AddComponent<AudioSource>();
            tempSource.outputAudioMixerGroup = sfxMixerGroup;
            tempSource.volume = 0.4f;
            tempSource.PlayOneShot(stun);
            Destroy(tempSource, stun.length + 0.3f);
        }
        else
        {
            sFXMusicSource.volume = 0.4f;
            sFXMusicSource.PlayOneShot(stun);
        }*/
        sFXPrioritySource.volume = 0.5f;
        sFXPrioritySource.PlayOneShot(stun);
    }

    public void playUIButton()
    {
        /*if (sFXMusicSource.isPlaying)
        {
            AudioSource tempSource = gameObject.AddComponent<AudioSource>();
            tempSource.outputAudioMixerGroup = sfxMixerGroup;
            tempSource.volume = 0.4f;
            tempSource.PlayOneShot(uiButton);
            Destroy(tempSource, uiButton.length + 0.3f);
        }
        else
        {
            sFXMusicSource.volume = 0.4f;
            sFXMusicSource.PlayOneShot(uiButton);
        }*/
        sFXPrioritySource.volume = 0.7f;
        sFXPrioritySource.PlayOneShot(uiButton);
    }

    public void playWarningBeep()
    {
        /*
        if (sFXMusicSource.isPlaying)
        {
            AudioSource tempSource = gameObject.AddComponent<AudioSource>();
            tempSource.outputAudioMixerGroup = sfxMixerGroup;
            tempSource.volume = 0.35f;
            tempSource.PlayOneShot(warningBeep);
            Destroy(tempSource, warningBeep.length + 0.3f);
        }
        else
        {
            sFXMusicSource.volume = 0.35f;
            sFXMusicSource.PlayOneShot(warningBeep);
        }*/
        sFXPrioritySource.volume = 0.35f;
        sFXPrioritySource.PlayOneShot(warningBeep);
    }

    public void playPowerUp()
    {
        sFXPrioritySource.volume = 0.5f;
        sFXPrioritySource.PlayOneShot(usePowerUp);
    }
}
