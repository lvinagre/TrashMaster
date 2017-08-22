using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MovementController : MonoBehaviour
{
	public float velocidade;

	// Update is called once per frame
	void Update ()
	{
		transform.Rotate (0.0f, 0.0f, Input.acceleration.x * -1 * velocidade * Time.deltaTime);
	}
}