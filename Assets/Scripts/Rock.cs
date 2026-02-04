using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Rock : MonoBehaviour {
	[Tooltip("Velocidad de movimiento")]
	public float speed = 3f;

	[Tooltip("Duración")]
	public float duration = 3f;

	GameObject player;
	Rigidbody2D rgb2;
	Vector3 target, dir;

	// Use this for initialization
	void Start () {
		
		player = GameObject.FindGameObjectsWithTag ("Player")[0];
		rgb2 = GetComponent<Rigidbody2D> ();

		//Recuperar la posicion del jugador y la direccion normalizada
		if (player != null) {
			target = player.transform.position;
			dir = (target - transform.position).normalized;
			StartCoroutine (destroyProyectile());
		}
	}


	void FixedUpdate () {
		if (target != Vector3.zero) {
			rgb2.MovePosition (transform.position + (dir * speed) * Time.deltaTime);
		}
	}

	void OnTriggerEnter2D(Collider2D col){
		if (col.transform.tag == "Player" || col.transform.tag == "Attack") {
			Destroy (gameObject);
		}
	}

	void OnBecamInvisible(){
		Destroy (gameObject);
	}

	IEnumerator destroyProyectile(){
		yield return new WaitForSeconds (duration);
		Destroy (gameObject);
	}
}
