using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Serialization;

public class GameManager : MonoBehaviour
{

    public static GameManager Instance{get; private set;}
    
    [FormerlySerializedAs("prefabs")]
    public List<GameObject> obstaclePrefabs;
    public float obstacleIntertval = 1;
    public float obstacleSpeed = 10;
    public float obstacleOffsetX = 0;
    public Vector2 obstacleOffsetY = new Vector2(0, 0);

    [HideInInspector]
    public int score;
    private bool isGameOver = false;

    void Awake()
    {
        if(Instance != null && Instance != this)
        {
            Destroy(this);
        } else
        {
            Instance = this;
        }
    }

    public bool IsGameActive()
    {
        return !isGameOver;
    }
    public bool IsGameOver()
    {
        return isGameOver;
    }

    public void EndGame()
    {
        isGameOver = true;
        //set flag
        Debug.Log("Game Over... Your Score Was:" + score);

        StartCoroutine(ReloadScene(2));
    }
    
    private IEnumerator ReloadScene(float delay)
    {
        // Esperar o delay para recarregar a cena
        yield return new WaitForSeconds(delay);
        string sceneName = SceneManager.GetActiveScene().name;
        SceneManager.LoadScene(sceneName);
    }

    public static implicit operator GameManager(GameObject v)
    {
        throw new NotImplementedException();
    }
}
