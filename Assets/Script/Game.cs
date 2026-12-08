using UnityEngine;
using System.Collections.Generic;

public class Game : MonoBehaviour
{
    [SerializeField] private float speed = 5f;
    [SerializeField] private float range = 3f;
    [SerializeField] private float pullSpeed = 8f;
    private List<GameObject> coins = new List<GameObject>();
    private int count;

    void Start()
    {
        foreach (GameObject coin in GameObject.FindGameObjectsWithTag("coin"))
        {
            coins.Add(coin);
        }
    }


    void Update()
    {
        float horizontal = Input.GetAxisRaw("Horizontal");
        float vertical = Input.GetAxisRaw("Vertical");
        Vector3 direction = new Vector3(horizontal, 0f, vertical);
        transform.Translate(direction * speed * Time.deltaTime);

        for (int i = coins.Count - 1; i >= 0; i--)
        {
            GameObject coin = coins[i];
            if (Vector3.Distance(coin.transform.position, transform.position) < range)
            {
                coin.transform.position = Vector3.MoveTowards(coin.transform.position, transform.position, pullSpeed * Time.deltaTime);
                if (Vector3.Distance(coin.transform.position, transform.position) <= 0.5f)
                {
                    count++;
                    Debug.Log("Coins : " + count);
                    Destroy(coin);
                    coins.RemoveAt(i);
                }
            }
        }
    }
}