using UnityEngine;

public class Health : MonoBehaviour
{
    [SerializeField] int health = 50;
    [SerializeField] int scoreValue = 100;
    [SerializeField] ParticleSystem hitParticles;
    [SerializeField] ParticleSystem destroyParticles;
    [SerializeField] bool applyCameraShake;
    [SerializeField] bool isPlayer;

    CameraShake cameraShake;
    AudioManager audioManager;
    ScoreKeeper scoreKeeper;
    LevelManager levelManager;

    void Start()
    {
        cameraShake = Camera.main.GetComponent<CameraShake>();
        audioManager = FindFirstObjectByType<AudioManager>();
        scoreKeeper = FindFirstObjectByType<ScoreKeeper>();
        levelManager = FindFirstObjectByType<LevelManager>();
    }


    public int GetHealth()
    {
        return health;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        DamageDealer damageDealer = other.GetComponent<DamageDealer>();

        if(damageDealer != null)
        {
            TakeDamage(damageDealer.GetDamage());
            PlayParticles(hitParticles);
            audioManager.PlayDamageSFX();
            damageDealer.Hit();

            if(applyCameraShake)
            {
                cameraShake.Play();
            }
        }
    }

    void TakeDamage(int damage)
    {
        health -= damage;
        if(health <= 0)
        {
            Die();
        }
    }

    void Die()
    {
        Destroy(gameObject);
        PlayParticles(destroyParticles);
        if(isPlayer)
        {
            levelManager.LoadGameOver();
        }
        else
        {
            scoreKeeper.ModifeScore(scoreValue);
        }
    }

    void PlayParticles(ParticleSystem particle)
    {
        if(particle != null)
        {
            ParticleSystem newParticle = Instantiate(particle, transform.position, Quaternion.identity);
            Destroy(newParticle, newParticle.main.duration + newParticle.main.startLifetime.constantMax);
        }
    }
}
