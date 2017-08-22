using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class Utils : MonoBehaviour
{
	private GameObject loadingCanvas;

	void Awake ()
	{
		loadingCanvas = GameObject.Find ("loadingCanvas");
		Input.backButtonLeavesApp = true;
	}

	public void LoadLevel (string levelName)
	{
		loadingCanvas.GetComponent<Canvas> ().enabled = true;
		SceneManager.LoadScene (levelName);
	}
}
