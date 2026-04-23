using UnityEngine;
using UnityEditor.UI;
using UnityEngine.UI;
using UnityEditor;
public class GameManager : MonoBehaviour
{
    public Player Frollo;
    public Text Score;
    public GameObject Button;
    public GameObject GO;
    public GameObject Eid;


    private int score;

    private void Awake()
    {
        Application.targetFrameRate = 60;

        Pause();
    }

    public void Play()
    {
       score = 0;
        Score.text = score.ToString();
       
        Button.SetActive(false);
        GO.SetActive(false);
        Eid.SetActive(false);

        Time.timeScale = 1f;
        Frollo.enabled = true;
        Pipes[] pipes = FindObjectsOfType<Pipes>();

        for(int i =0; i< pipes.Length; i++)
        {
            Destroy(pipes[i].gameObject);
        }
    }

    public void Pause()
    {
        Time.timeScale = 0f;
        Frollo.enabled = false;
    }
        
       

    public void GameOver()
    {
        GO.SetActive(true);
        Button.SetActive(true);
        Eid.SetActive(true);
        Pause();
    }

    public void IncreaseScore()
    {
        score++;
        Score.text = score.ToString();
    }
}
