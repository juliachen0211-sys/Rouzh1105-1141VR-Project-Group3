using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;


public class LevelObject : MonoBehaviour
{
     public Text LevelText;
     public Button LevelButton;
     public GameObject LockedImg;
     public GameObject BgImg;
     public GameObject UnlockedImg;
     public Image[] Star_Icons = new Image[3];
     public Sprite Star_NoFill;
     public Sprite Star_Fill;

    public int LevelID;
    public void SetupLevelObject(int level, int rating, bool isLocked)
    {
        LevelText.text = string.Format("關卡 Lv{0}",level.ToString());
        LevelID = level;
        SetupStart(rating, isLocked);

        LevelButton.interactable = !isLocked;

        LevelButton.onClick.RemoveAllListeners();
        LevelButton.onClick.AddListener(() =>
        {
            OnClick_LoadLevel();
        });
    }

    public void OnClick_LoadLevel()
    {
        if (LevelSystemManager.Instance.LevelSystenData[LevelID - 1].LevelScene != null)
        {
            string scene = LevelSystemManager.Instance.LevelSystenData[(LevelID - 1)].LevelScene;

            LevelSystemManager.Instance.CurrentLevel = (LevelID - 1);

            if (SceneUtility.GetBuildIndexByScenePath(scene) == 0)
            {
                Debug.LogError("Could not find scene name '" + scene + "'");
            }
            else
            {
                SceneLoadManager.Instance.LoadScene(scene);
            }
        }
        else
        {
            Debug.LogError("Scene is not assigned to the Level");
   
        }
    }

    private void SetupStart(int rating, bool islocked)
    {
        if (!islocked)
        {
            LockedImg.SetActive(false);
            UnlockedImg.SetActive(false);
            BgImg.SetActive(true);
            LevelText.gameObject.SetActive(true);
            if (rating == 0)
            {
                for (int i = 0; i < Star_Icons.Length; i++)
                {
                    Star_Icons[i].gameObject.SetActive(true);
                    Star_Icons[i].sprite = Star_NoFill;
                }
            }
            else
            {
                for (int i = 0; i < Star_Icons.Length; i++)
                {
                    Star_Icons[i].gameObject.SetActive(true);

                    if (i < rating)
                    {
                        Star_Icons[i].sprite = Star_Fill;
                    }
                    else
                    {
                        Star_Icons[i].sprite = Star_NoFill;
                    }
                }
            }

        }
        else {
            LockedImg.SetActive(true);
            UnlockedImg.SetActive(true);
            BgImg.SetActive(false);
            LevelText.gameObject.SetActive(false);
            for (int i = 0; i < Star_Icons.Length; i++)
            {
                Star_Icons[i].gameObject.SetActive(false);
                Star_Icons[i].sprite = Star_NoFill;
            }
        }
        
    }
}
