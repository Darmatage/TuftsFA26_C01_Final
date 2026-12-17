using UnityEngine;

public class Pickup_Particles : MonoBehaviour{

	public GameObject particles;

    void Start()
    {
        
    }

    void OnTriggerEnter(Collider other)
    { 
		if (other.CompareTag("Player")){ 
        	Destroy(particles);
		}
    }
}
