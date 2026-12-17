using System.Collections.Generic;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class PlayerFlight_UI_Timer : MonoBehaviour {
	public float energyMax = 3f;	
	//set the number of seconds here (both floats can be static)
	float energyTimer = 3f;
	public static bool grounded = true;

	public GameObject display;
	Image displayImage;

	float flapAmount;
	public int maxFlaps = 5;

	public Color redColor;
	public Color greenColor; 

	void Start(){
		energyTimer = energyMax;
		displayImage = display.GetComponent<Image>();
		flapAmount = energyMax/maxFlaps;
	}

	void Update(){
		//every time we hit the fly button, as long as we have enough energy for a flap, reduce energy by one flap
		if (energyTimer >= flapAmount){
			PlayerFly.flyEnergyEnough = true; //permit flying
			
			if (Input.GetButtonDown("Jump")){
				energyTimer -= flapAmount; 
				grounded = false;
			}
		}
		else {
			PlayerFly.flyEnergyEnough = false; //forbid flying
		}

		//set pie slice:
		displayImage.fillAmount = energyTimer / energyMax; 

		//set color:
		if (energyTimer >= flapAmount){
			//green, if can flap
			displayImage.color = greenColor;
		}
		else {
			//red if energy is too low to flap
			displayImage.color = redColor;
		}

	}

	void FixedUpdate(){
		//as long as we are on the ground we gain energy 
		//(grounded is updated by the PlayerFly.cs script)
		if (grounded == true){
			if (energyTimer < energyMax) {
				energyTimer += 0.005f;
				//Debug.Log("energy up: " + energyTimer);  
				//replace with the desired ability display?
			}
		}
	}


} 