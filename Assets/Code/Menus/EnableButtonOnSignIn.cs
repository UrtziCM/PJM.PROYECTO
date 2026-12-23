using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class EnableButtonOnSignIn : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private IEnumerator Start()
    {
        yield return new WaitUntil(() => { return GoogleAuthManager.SignedIn; });
        GetComponent<Button>().interactable = true;
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
