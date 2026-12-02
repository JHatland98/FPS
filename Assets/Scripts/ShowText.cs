using UnityEngine;
using TMPro;
using System.Collections;

public class ShowText : MonoBehaviour
{
    public TextMeshProUGUI messageText;

    void Start()
    {
        StartCoroutine(ShowMessage());
    }

    IEnumerator ShowMessage()
    {
        messageText.gameObject.SetActive(true);

        yield return new WaitForSeconds(5f);

        messageText.gameObject.SetActive(false);
    }
}