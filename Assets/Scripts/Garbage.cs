using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Garbage : MonoBehaviour
{
	public float speed;

	public Sprite deactivateSprite;
	public AudioClip pointSound, errorSound;

	private Transform initParent;

	private float destroyTimer = 0.5f;

	void Start ()
	{
		initParent = transform.parent;
		transform.parent = null;
	}

	void Update ()
	{
		transform.position = Vector3.Lerp (transform.position, Vector3.zero, speed * Time.deltaTime);
		transform.Rotate (Vector3.forward);

		if (Input.GetButtonDown ("Fire1")) {
			Vector2 position = Input.mousePosition;
			RaycastHit2D hitInfo = Physics2D.Raycast (Camera.main.ScreenToWorldPoint (position), Vector2.zero);

			if (hitInfo) {
				GameObject go = hitInfo.collider.gameObject;

				if (go.layer == LayerMask.NameToLayer ("Garbage")) {
					if (go.tag == "trash") {
						GetComponent<AudioSource> ().PlayOneShot (pointSound);
						StartCoroutine (Deactivate ());
					} else {
						LosePoint ();
					}
				}
			}
		}
	}

	void OnTriggerEnter2D (Collider2D collider)
	{
		gameObject.transform.parent = collider.gameObject.transform;

		if (tag == collider.tag) {
			Point ();
		} else {
			Error ();
		}
		gameObject.transform.localPosition = new Vector3 (0.0f, 1.5f, 0.0f);
	}

	IEnumerator Deactivate ()
	{
		GetComponent<PolygonCollider2D> ().enabled = false;
		GetComponent<SpriteRenderer> ().sprite = deactivateSprite;
		yield return new WaitForSeconds (destroyTimer);
		gameObject.SetActive (false);
		transform.parent = initParent;
		transform.position = initParent.position;
	}

	void Point ()
	{
		Game.score++;
		GetComponent<AudioSource> ().PlayOneShot (pointSound);
		StartCoroutine (Deactivate ());
	}

	void LosePoint ()
	{
		Game.score--;
		GetComponent<AudioSource> ().PlayOneShot (errorSound);
		StartCoroutine (Deactivate ());
	}

	void Error ()
	{
		Game.lives--;
		GetComponent<AudioSource> ().PlayOneShot (errorSound);
		StartCoroutine (Deactivate ());
	}
}
