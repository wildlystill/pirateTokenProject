using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using System;

public class GameScore : MonoBehaviour
{
//private int enemyCounter = 0;
    public TMP_Text timerText;
    //public TMP_Text scoreText;
   // public Sprite baseEnemy;
    public float timeLimit = 300f;
    private float timer;
    private bool gameOver;
   


//    private void OnTriggerEnter(Collider other)
 //   {

   //    if (other.CompareTag("Enemy"))
    //    {
      //      other.gameObject.SetActive(false);
        //    Debug.Log("Score: " + enemyCounter);
          //  enemyCounter += 1;
            //scoreText.text = "Score: " + enemyCounter;
           // this.gameObject.GetComponent<SpriteRenderer>().sprite = baseEnemy;
     //   }
    //}

   
void Start()
    {
        timer = timeLimit;
    }
    // Update is called once per frame
    void Update()
    {
        if (gameOver)
            return;
        if (timer > 0)
        {
            timer -= Time.deltaTime;
        }
        else
        {
            timer = 0;
            LoseGame();
        }

        TimeSpan time = TimeSpan.FromSeconds(timer);
        timerText.text = "Time: " + time.ToString(@"mm\:ss");
    }
    void LoseGame()
    {
        gameOver = true;
        Debug.Log("Time's up Game Over");
    }
}


    // Start is called once before the first execution of Update after the MonoBehaviour is created
  
