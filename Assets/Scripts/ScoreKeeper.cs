using UnityEngine;
using UnityEngine.SocialPlatforms.Impl;

public class ScoreKeeper : MonoBehaviour
{
    int currentScore = 0;
    static ScoreKeeper scoreKeeper;

    void Awake()
    {
        ManageSingleton();
    }

    void ManageSingleton()
    {
        if(scoreKeeper != null)
        {
            gameObject.SetActive(false);
            Destroy(gameObject);
        } else
        {
            scoreKeeper = this;
            DontDestroyOnLoad(gameObject);
        }
    }
    
    public int GetScore()
    {
        return currentScore;
    }

    public void ModifeScore(int scoreToAdd)
    {
        currentScore += scoreToAdd;
        currentScore = Mathf.Clamp(currentScore, 0, int.MaxValue);
    }

    public void ResetScore()
    {
        currentScore = 0;
    }
}
