using UnityEngine;
using System.Collection.Generic;



public class Game : MonoBehaviour
{
    [SerializeField] private float speed = 5f;
    [SerializeField] private float range = 3f;
    [SerializeField] private float pullSpeed = 8f;
    private List<GameObject> coins = new List<GameOject>();
    private int count;

    void Start()
    {
        foreach(GameObject coin in GameObject.FindGameObjectsWithTag("coin"))
        {
            coins.Add(coin);
        }
    }

}
