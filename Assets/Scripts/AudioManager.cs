using System.Collections;
using UnityEngine;
using UnityEngine.Audio;

public class AudioManager : MonoBehaviour
{
    [SerializeField]
    private AudioSource[] bgms;

    [SerializeField]
    private AudioSource[] sfxs;

    private Coroutine bgmRoutine; 
    private int currentBgmIndex = -1;

    private AudioSource curBgm;
    private AudioSource curSfx;

    public static AudioManager instance { get; private set; }

    private void Awake()
    {
        if (instance != null)
        {
            Destroy(gameObject);
            return;
        }

        instance = this;
        DontDestroyOnLoad(gameObject);
    }

    private void Start()
    {
        PlayBGM(2);
    }

    public void PlayBGM(int index)
    {
        if (index < 0 || index >= bgms.Length)
            return;

        StopBGM();

        currentBgmIndex = index;
        curBgm = bgms[index];

        curBgm.Stop();
        curBgm.Play();

        bgmRoutine = StartCoroutine(WaitForBGMEnd());
    }

    private IEnumerator WaitForBGMEnd()
    {
        while (curBgm != null && curBgm.isPlaying)
            yield return null;

        int nextIndex = (currentBgmIndex + 1) % bgms.Length;
        PlayBGM(nextIndex);
    }

    public void StopBGM()
    {
        if (bgmRoutine != null)
        {
            StopCoroutine(bgmRoutine);
            bgmRoutine = null;
        }

        if (curBgm != null)
        {
            curBgm.Stop();
            curBgm = null;
        }
    }

    public void PlaySFX(int i)
    {
        if (curSfx != null)
            curSfx.Stop();

        curSfx = sfxs[i];
        sfxs[i].Play();
    }
}