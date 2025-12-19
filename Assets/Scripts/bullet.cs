using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

public class bullet : MonoBehaviour
{
    private float timeElapsed = 0;
    private float lifeSpan = 4f;

    // Start is called before the first frame update
    void Start()
    {
        timeElapsed = 0;
    }

    private void OnCollisionEnter(Collision collision)
    {
        timeElapsed += Time.deltaTime;

        if (collision.collider.gameObject.transform.parent == null)
        {
            if (timeElapsed > lifeSpan)
            {
                Destroy(gameObject.transform.parent.gameObject);
            }
            return;
        }

        GameObject player = collision.collider.gameObject.transform.parent.gameObject;

        if (player.tag == "Player")
        {
            PlayerManager playerManager = player.GetComponent<PlayerManager>();
            playerManager.dead = true;
            playerManager.StartCoroutine(playerManager.RestartLevel(2f));
        }

        Destroy(gameObject.transform.parent.gameObject);
    }
}
