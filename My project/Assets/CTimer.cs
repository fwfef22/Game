using System.Collections;
using UnityEngine;
using TMPro;

public class CTimer : MonoBehaviour
{
    public float mTime;
    public TMP_Text mTimer;
    public TMP_Text mTankCounterText;
    public TMP_Text mGameOverText;

    public int totalTanks = 4;
    public int deliveredTanks = 0;
    public bool isGameOver;

    void Start()
    {
        mTime = 0;
        isGameOver = false;

        mTimer = GetComponent<TextMeshProUGUI>();
        mGameOverText.gameObject.SetActive(false);
        UpdateTankCounterUI();
    }

    void Update()
    {
        if (!isGameOver)
        {
            mTime += Time.deltaTime;
            float minutes = Mathf.FloorToInt(mTime / 60);
            float seconds = Mathf.FloorToInt(mTime % 60);
            mTimer.text = string.Format("{0:00}:{1:00}", minutes, seconds);
        }
    }

    public void AddDeliveredTank()
    {
        deliveredTanks++;
        UpdateTankCounterUI();

        if (deliveredTanks >= totalTanks)
        {
            GameOver();
        }
    }

    void UpdateTankCounterUI()
    {
        if (mTankCounterText != null)
        {
            mTankCounterText.text = $"Tanks: {deliveredTanks}/{totalTanks}";
        }       
    }

    void GameOver()
    {
        isGameOver = true;
        if (mGameOverText != null)
        {
            float minutes = Mathf.FloorToInt(mTime / 60);
            float seconds = Mathf.FloorToInt(mTime % 60);
            mGameOverText.text = $"Game Over\nTime: {minutes:00}:{seconds:00}";
            mGameOverText.gameObject.SetActive(true);
        }
    }
}
