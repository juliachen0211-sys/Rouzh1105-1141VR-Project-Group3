using UnityEngine;
[System.Serializable]
public class SetFPS : MonoBehaviour {
	
	void Start () {
		Application.targetFrameRate = 60;
	}
}
