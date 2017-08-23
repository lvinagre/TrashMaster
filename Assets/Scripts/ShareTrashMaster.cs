using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using Facebook.Unity;

public class ShareTrashMaster : MonoBehaviour
{
	public void StartShare ()
	{
		if (!FB.IsInitialized) {
			FB.Init (ShareInitComplete);
		} else {
			ShareInitComplete ();
		}
	}

	void ShareInitComplete ()
	{
		if (FB.IsInitialized) {
			FB.ActivateApp ();
			FB.LogInWithPublishPermissions (
				new List<string> (){ "publish_actions" },
				AuthCallback
			);
		} else {
			StartShare ();
		}
	}

	private void AuthCallback (ILoginResult result)
	{
		if (FB.IsLoggedIn) {
			FB.FeedShare (
				linkName: "Trash Master",
				linkDescription: "I've been learning about recycling with Trash Master and scored " + Game.score +
				" points. Why don't you test your knowledge too?",
				link: new System.Uri ("https://play.google.com/store/apps/details?id=com.lvinagre.trashmaster"),
				picture: new System.Uri ("https://lh3.googleusercontent.com/A89T66OmyAhw2HijJ8VdU17qQoaBXkxHgvp9wmyF7XlLKfWfaRGbS-DfoAjryvOkkfA=w300-rw"),
				callback: ShareCallback
			);
		}
	}

	private void ShareCallback (IShareResult result)
	{
		if (result.Cancelled || result.Error != null) {
			// Close but keep enabled
		} else {
			GetComponent<Button> ().interactable = false;
		}
	}
}
