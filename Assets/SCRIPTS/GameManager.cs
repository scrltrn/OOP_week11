using UnityEngine;
using UnityEngine.SceneManagement;
public class GameManager : MonoBehaviour
{
    [SerializeField] private CharController player;
    [SerializeField] private GameObject gameOverScreen;
    [SerializeField] private KeyCode restartKey = KeyCode.R;

    private Health _playerHealth;

    public bool IsGameOver
    {
        get { return _playerHealth != null && !_playerHealth.IsAlive; }
    }

    private void Awake()
    {
        Time.timeScale = 1f;   // a restarted scene must not stay frozen
        gameOverScreen.SetActive(false);

        _playerHealth = player.GetComponent<Health>();
        _playerHealth.OnDeath += GameOver;
    }

    private void OnDestroy()
    {
        if (_playerHealth != null) _playerHealth.OnDeath -= GameOver;
    }

    private void Update()
    {
        if (IsGameOver && Input.GetKeyDown(restartKey))
        {
            Restart();
        }
    }

    private void GameOver()
    {
        player.enabled = false;  
        Time.timeScale = 0f;    
        gameOverScreen.SetActive(true);
        Debug.Log("Game over");
    }

    public void Restart()  
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
