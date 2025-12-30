using System.Collections;
using TMPro;
using UnityEngine;

public class BestScorePanel : MonoBehaviour
{

    public TextMeshProUGUI TextCountBestScore;

    float BestScore;
    float ScoreToActivatePanel = 100;
    bool Enabled = true;
    bool Animation1 = false;
    bool Animation2 = false;

    void Start()
    {
        ScoreToActivatePanel = 100;
        Enabled = true;
        BestScore = GameData.LoadLevelBestDistance(LevelSystemManager.Instance.CurrentLevel);
        TextCountBestScore.text = BestScore.ToString();
        if (!Animation1)
        {
            // m_Animator.PlayInFixedTime("ExitPanelBestScore");
            Animation1 = true;
        }
        this.gameObject.SetActive(true);
        this.gameObject.transform.localPosition = new Vector3(174, -1032, 0);
    }

    public void ResetPanel()
    {
        Animation1 = false;
        Animation2 = false;
        Enabled = true;
        BestScore = GameData.LoadTotalBestScore();
        TextCountBestScore.text = BestScore.ToString();
        if (!Animation1)
        {
            // m_Animator.PlayInFixedTime("ExitPanelBestScore");
            Animation1 = true;
        }
         this.gameObject.transform.localPosition = new Vector3(174, -1032, 0);
    }
    void Update()
    {
        if (BestScore > 0 && Enabled && !PlayerGameAttribute.gameAttribute.pause)
        {
            BestScore -= PlayerGameAttribute.gameAttribute.speed * Time.deltaTime;
            if (BestScore <= ScoreToActivatePanel)
            {
                if (!Animation2)
                {
                    this.gameObject.transform.localPosition = new Vector3(174, 132, 0);
                    // m_Animator.PlayInFixedTime("PanelBestScore");
                    Animation2 = true;
                }
                TextCountBestScore.text = BestScore.ToString("0.");
            }
        }
        if (BestScore <= 0 && Enabled && !PlayerGameAttribute.gameAttribute.pause)
        {
            BestScore = 0;
            TextCountBestScore.text = BestScore.ToString();
            if (Animation1)
            {
                //  m_Animator.PlayInFixedTime("ExitPanelBestScore");
                Animation1 = false;
                this.gameObject.transform.localPosition = new Vector3(174, -1032, 0);
            }
            Enabled = false;
        }
    }

}
