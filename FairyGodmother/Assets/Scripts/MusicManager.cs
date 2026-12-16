using UnityEngine;
using System.Collections.Generic;
using System.Collections;
using UnityEngine.Audio;

public class MusicManager : MonoBehaviour{

	public static float timeStamp = 0.0f;
	public AudioSource theMusic;

	void Start()
    {
		if (timeStamp > theMusic.clip.length){
			return;
		} else {
			theMusic.time = timeStamp;
			theMusic.Play();
		}
    }

	//update the music start time on scene change!
	public void UpdateMusicTime(){
		timeStamp = theMusic.time; 
		Debug.Log("Updated music timestamp: " + timeStamp );
	}
}
