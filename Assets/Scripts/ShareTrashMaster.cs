using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using Facebook.Unity;

public class ShareTrashMaster : MonoBehaviour
{
    public void StartShare()
    {
        if (!FB.IsInitialized)
        {
            FB.Init(ShareInitComplete);
        }
        else
        {
            ShareInitComplete();
        }
    }

    void ShareInitComplete()
    {
        if (FB.IsInitialized)
        {
            //FB.ActivateApp ();
            Share();
        }
        else
        {
            StartShare();
        }
    }

    private void Share()
    {
        FB.ShareLink(
            contentURL: new System.Uri("https://play.google.com/store/apps/details?id=com.lvinagre.trashmaster"),
            callback: ShareCallback
        );
    }

    private void ShareCallback(IShareResult result)
    {
        if (result.Cancelled || result.Error != null)
        {
            // Close but keep enabled
        }
        else
        {
            GetComponent<Button>().interactable = false;
            Color tempColor = transform.Find("Text").GetComponent<Text>().color;
            tempColor.a = 0.5f;
            transform.Find("Text").GetComponent<Text>().color = tempColor;
        }
    }
}
