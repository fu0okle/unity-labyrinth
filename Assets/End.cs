using System.Collections;
using UnityEngine;

public class End : MonoBehaviour 
{
    public GameObject winPanel;
    public GameObject winEffect;
    public float effectTime = 10;

    void OnTriggerEnter(Collider other) 
    {
        Destroy(other.gameObject);
        StartCoroutine(Win());
    }

    IEnumerator Win()
    {
        if (gameObject.GetComponent<AudioSource>() != null)
        {
            gameObject.GetComponent<AudioSource>().Play();
        }

        if (winPanel != null) winPanel.SetActive(true);
        if (winEffect != null) winEffect.SetActive(true);

        yield return new WaitForSeconds(effectTime);

        if (gameObject.GetComponent<AudioSource>() != null)
        {
            gameObject.GetComponent<AudioSource>().Stop();
        }

        if (winPanel != null) winPanel.SetActive(false);
        if (winEffect != null) winEffect.SetActive(false);
    }
}