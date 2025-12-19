using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class PlayerManager : MonoBehaviour
{
    public GameObject deathUI;
    public bool dead = false;
    public IEnumerator RestartLevel(float delay)
    {
        yield return new WaitForSeconds(delay * Time.timeScale);
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    void Update()
    {
        if (dead)
        {
            deathUI.SetActive(true);
            Color tempColor = deathUI.GetComponent<Image>().color;
            tempColor.a = Mathf.Lerp(tempColor.a, 0.7f, 2f * Time.deltaTime / Time.timeScale);
            deathUI.GetComponent<Image>().color = tempColor;
            GetComponent<PlayerMovementAdvanced>().enabled = false;
            GetComponentInChildren<weaponAnimator>().enabled = false;
            StartCoroutine(RestartLevel(2f));
        }
    }
}
