using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Collectibles : MonoBehaviour
{
    public int Score;
	public Player player;
	public Fish fish;
	public GameObject particleObject;
	public void OnTriggerEnter(Collider other)
	{
		if (other.gameObject.tag == player.tag || other.gameObject.tag == fish.tag)
		{
			Instantiate(particleObject, transform.position, Quaternion.identity);
			GameManager.Instance.IncrScore(Score);
			Destroy(gameObject);
		}
	}
}
