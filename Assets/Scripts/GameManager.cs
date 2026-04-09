using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;
    public TextMeshProUGUI scoreText;
    public Image fadeImage;
    public GameObject startPanel;
    private int score;
    private Blade blade;
    private Spawner spawner;
    private AudioSource source;
    [SerializeField] private AudioClip[] clips;
    

    private void Awake()
    {
        Instance = this;
        blade = FindAnyObjectByType<Blade>();
        spawner = FindAnyObjectByType<Spawner>();
        source = GetComponent<AudioSource>();
    }

    private void Start()
    {
        NewGame();
    }

    private void NewGame()
    {
        startPanel.SetActive(true);
        ClearScene();
    }

    public void StartGame()
    {
        score = 0;
        scoreText.text = score.ToString();

        startPanel.SetActive(false);
        Time.timeScale = 1f;

        blade.enabled = true;
        spawner.enabled = true;
    }

    private void ClearScene()
    {
        Fruit[] fruits = FindObjectsByType<Fruit>(FindObjectsSortMode.None);

        foreach (var fruit in fruits)
        {
            Destroy(fruit.gameObject);
        }

        Bomb[] bombs = FindObjectsByType<Bomb>(FindObjectsSortMode.None);

        foreach (var bomb in bombs)
        {
            Destroy(bomb.gameObject);
        }
    }

    public void IncreaseScore()
    {
        score++;
        scoreText.text = score.ToString();
    }

    public void Explode()
    {
        blade.enabled = false;
        spawner.enabled = false;

        StartCoroutine(ExplodeSequence());
    }

    private IEnumerator ExplodeSequence()
    {
        float elapsed = 0;
        float duration = 0.5f;

        while (elapsed < duration) 
        {
            float t = Mathf.Clamp01(elapsed / duration);
            fadeImage.color = Color.Lerp(Color.clear, Color.white, t);
            Time.timeScale = 1 - t;
            elapsed += Time.unscaledDeltaTime;

            yield return null;
        }

        yield return new WaitForSecondsRealtime(1);

        NewGame();

        elapsed = 0;

        while (elapsed < duration)
        {
            float t = Mathf.Clamp01(elapsed / duration);
            fadeImage.color = Color.Lerp(Color.white, Color.clear, t);
            elapsed += Time.unscaledDeltaTime;

            yield return null;
        }
    }

    public void PlayAudio(int index, float volume = 1f)
    {
        source.pitch = Random.Range(0.8f, 1.2f);
        source.PlayOneShot(clips[index], volume);
    }
}
