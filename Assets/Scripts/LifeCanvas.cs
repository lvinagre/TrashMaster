using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class LifeCanvas : MonoBehaviour
{

	public Sprite life, damage;
	private Image curSprite;
	private int canvas;


	void Start ()
	{
		canvas = System.Int32.Parse (gameObject.name);
		curSprite = GetComponent<Image> ();
	}

	void Update ()
	{
		if (Game.lives < canvas) {
			curSprite.sprite = damage;
		} else {
			curSprite.sprite = life;
		}
	}
}
