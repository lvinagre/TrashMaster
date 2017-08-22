using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Game : MonoBehaviour
{

	public static int score = 0;
	public static int lives = 3;
	public static int hardenLimit = 50;

	private bool ended = false;

	void Update ()
	{
		if (lives <= 0 && !ended) {
			EndGame ();
		}
	}

	void EndGame ()
	{
		ended = true;
		GameObject.Find ("endCanvas").GetComponent<Canvas> ().enabled = true;

		foreach (GameObject go in GameObject.FindGameObjectsWithTag("garbageCreator")) {
			GameObject.Destroy (go);
		}
		foreach (Garbage go in GameObject.FindObjectsOfType<Garbage>()) {
			GameObject.Destroy (go);
		}

		GameObject.Destroy (GameObject.FindObjectOfType<MovementController> ());
	}

	public void ResetGame ()
	{
		score = 0;
		lives = 3;
	}
}
