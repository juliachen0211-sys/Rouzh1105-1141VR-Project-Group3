using System;
using System.Collections;
using UnityEngine;
using Random = UnityEngine.Random;

public class ItemCoinRotate : MonoBehaviour {
	private Animation anim;
	private void Start()
	{
		anim = GetComponent<Animation>();
		PlayCoin();
	}

	public void PlayCoin(){
		if (anim)
		{
			StartCoroutine(PlayCoinAni());
		}
		else {
			Debug.Log(gameObject.name + " Please add Animation RotateAnimation this gameobject, visit object example for more information");
		}
		
	}

	private IEnumerator PlayCoinAni()
	{
		float time = Random.Range(1f, 3f);
		yield return new WaitForSeconds(time);
		anim.playAutomatically=true;
		anim.Play();
	}

	public void Reset(){
		if (anim)
		{
			anim.Stop();
		}
	}
	
}
