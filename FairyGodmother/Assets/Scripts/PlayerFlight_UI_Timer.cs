using System.Collections.Generic;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class PlayerFlight_UI_Timer : MonoBehaviour {
	public float energyMax =3f;       //set the number of seconds here (both floats can be static)
	private float energyTimer = 0f;
	//public bool flying = false;
	public bool grounded = true;

	public GameObject display;
	private Image displayImage;

	private float flapAmount;
	public int maxFlaps = 5;

	void Start(){
		energyTimer = energyMax;
		displayImage = display.GetComponent<Image>();
		flapAmount = energyMax/maxFlaps;
	}

/*
	void Update(){
		//reverse the bool, so keypress is a toggle
		if (Input.GetKeyDown("8")){
			flying = !flying;
		}
	}
	*/

	void FixedUpdate(){
		//every time we hit the fly button, as logn as we have enough energy for a flap, reduce energy by one flap
		if ((Input.GetButtonDown("Jump"))&& (energyTimer >= flapAmount)){
			energyTimer -= flapAmount; 
		}
		
		//as long as we are on the ground (need to implement) we gain energy 
		if (grounded == true){
			if (energyTimer < energyMax) {
				energyTimer += 0.001f;
				Debug.Log("energy up: " + energyTimer);  
				//replace with the desired ability display?
			}
		}

		//set pie slice:
		displayImage.fillAmount = energyTimer / energyMax; 

		//set color:
		if (energyTimer < flapAmount){
			//red, if too low to flap
			float r = 2.5f;
			float g = 2.0f;
			float b = 2.0f;
			float a = 0.5f;
			displayImage.color = new Color(r,g,b,a);
		}
		else {
			//green if can flap
			float r = 2.0f;
			float g = 2.5f;
			float b = 2.0f;
			float a = 1.0f;
			displayImage.color = new Color(r,g,b,a);
		}
	}

} 