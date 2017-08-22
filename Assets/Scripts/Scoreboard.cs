using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Scoreboard : MonoBehaviour
{

	private Text score;

	void Start ()
	{
		score = GetComponent<Text> ();
	}

	void Update ()
	{
		score.text = "Score: " + Game.score;
	}
}
