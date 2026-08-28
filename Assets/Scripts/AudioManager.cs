using UnityEngine;

public class AudioManager : MonoBehaviour
{
    [Header("Shooting SFX")]
    [SerializeField] AudioClip shootingClip;
    [SerializeField] [Range(0, 1)] float shootingVolume;

    [Header("TakeDamage SFX")]
    [SerializeField] AudioClip damageClip;
    [SerializeField] [Range(0, 1)] float damageVolume;

    static AudioManager instatce;


    private void Awake()
    {
        ManageSingleton();
    }
    
    void ManageSingleton()
    {
        // int instanceCount = FindObjectsByType<AudioManager>(FindObjectsSortMode.None).Length;
        if(instatce != null)
        {
            gameObject.SetActive(false);
            Destroy(gameObject);
        } else
        {
            instatce = this;
            DontDestroyOnLoad(gameObject);
        }
    }

    public void PlayShootingSFX()
    {
        PlayAudioclip(shootingClip, shootingVolume);
    }

    public void PlayDamageSFX()
    {
        PlayAudioclip(damageClip, damageVolume);
    }

    void PlayAudioclip(AudioClip clip, float volume)
    {
        if(clip != null)
        {
            AudioSource.PlayClipAtPoint(clip, Camera.main.transform.position, volume);
        }
    }
}
