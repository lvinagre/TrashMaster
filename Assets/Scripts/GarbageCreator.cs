using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GarbageCreator : MonoBehaviour
{
	public GameObject garbagePrefab;
	public int garbageAmount;
	public float timerMin, timerMax, speed;
	private float timer;
	private GameObject[] garbagePool;
	public Sprite[] sprites_glass;
	public Sprite[] sprites_metal;
	public Sprite[] sprites_paper;
	public Sprite[] sprites_plastic;
	public Sprite[] sprites_trash;

	private enum garbageType
	{
		glass,
		metal,
		paper,
		plastic,
		trash}

	;

	// Use this for initialization
	void Start ()
	{
		timer = Random.Range (timerMin, timerMax);

		// Initiate garbage pool
		garbagePool = new GameObject[garbageAmount];

		for (int i = 0; i < garbageAmount; i++) {
			garbagePool [i] = GameObject.Instantiate (garbagePrefab);
			Randomize (garbagePool [i]);
			garbagePool [i].transform.parent = transform;
			garbagePool [i].transform.position = transform.position;
			garbagePool [i].SetActive (false);
		}

		// Start Garbage Creator Cycle (make it throw garbage)
		StartCoroutine (GarbageCycle ());
	}

	void Update ()
	{
		transform.RotateAround (GameObject.Find ("Player").transform.position, Vector3.forward, speed * Time.deltaTime);
		if (Game.hardenLimit <= Game.score) {
			timer = Random.Range (timerMin, timerMax) * (1 - (Game.score / 100));	
		} else {
			timer = Random.Range (timerMin, timerMax) * (1 - (Game.hardenLimit / 100));	
		}

	}

	// Garbage Creator Cycle
	// Get one from the pool
	// Randomize it
	// Activate it
	IEnumerator GarbageCycle ()
	{
		yield return new WaitForSeconds (timer);

		GameObject garbage = System.Array.Find<GameObject> (garbagePool, go => go.activeSelf == false);
		if (garbage != null) {
			Randomize (garbage);
			garbage.SetActive (true);
		}
		StartCoroutine (GarbageCycle ());
	}

	// Get a random tag for a garbage item from Enumerator
	private string GetRandomTag ()
	{
		return ((garbageType)Random.Range (0, 5)).ToString ();
	}

	// Get random sprite according to garbage tag
	private Sprite GetRandomSprite (string tag)
	{
		int sprite = Random.Range (0, 3);

		if (tag == "glass") {
			return sprites_glass [sprite];
		} else if (tag == "metal") {
			return sprites_metal [sprite];
		} else if (tag == "paper") {
			return sprites_paper [sprite];
		} else if (tag == "plastic") {
			return sprites_plastic [sprite];
		} else {
			return sprites_trash [sprite];
		}
	}

	// Randomize garbage item
	public void Randomize (GameObject garbage)
	{
		if (garbage.GetComponent<PolygonCollider2D> () != null) {
			GameObject.Destroy (garbage.GetComponent<PolygonCollider2D> ());
		}

		garbage.tag = GetRandomTag ();
		garbage.GetComponent<SpriteRenderer> ().sprite = GetRandomSprite (garbage.tag);
		garbage.AddComponent<PolygonCollider2D> ();
		garbage.GetComponent<PolygonCollider2D> ().isTrigger = true;
	}
}
