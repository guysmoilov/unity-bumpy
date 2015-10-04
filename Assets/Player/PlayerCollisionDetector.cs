using UnityEngine;
using System.Collections.Generic;
using System;

public class PlayerCollisionDetector : MonoBehaviour {

	public SimplePlayer playerContainer;

	void OnTriggerEnter2D(Collider2D other) {
		Debug.Log("collision");
		playerContainer.OnHit(other);
	}
}
