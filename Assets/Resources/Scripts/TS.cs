using UnityEngine;
using UnityEngine.Networking;
using System.Collections;

public class TS : MonoBehaviour
{
    [SerializeField] private string url;

    private void Start()
    {
        //StartCoroutine(TestCall());
    }

    //private IEnumerator TestCall()
    //{
    //    using(UnityWebRequest req = UnityWebRequest.Get(url))
    //    {
    //        yield return req.SendWebRequest();

    //        Debug.Log($"[API TEST] URL: {req.url}");
    //        Debug.Log($"[API TEST] Response Code: {req.responseCode}");
    //        Debug.Log($"[API TEST] Error: {req.error}");
    //        Debug.Log($"[API TEST] Body: '{req.downloadHandler.text}'");
    //    }
    //}

    private void Update()
    {
        
    }

}
