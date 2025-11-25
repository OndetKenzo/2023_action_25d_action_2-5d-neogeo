using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class UpdateHUD : MonoBehaviour
{
	public TextMeshProUGUI textScore;

	void Awake()
	{
		if (textScore == null)
        {
			textScore = GetComponent<TextMeshProUGUI>();
        }
		if (textScore == null)
		{
			Debug.LogError("No Component TMP_Text found");
			this.enabled = false;
		}
	}
	void Start()
	{
		GameManager.Instance.OnScoreUpdate.AddListener(UpdateText);
		UpdateText(GameManager.Instance.Score);
		textScore.enabled = false;
	}

	public void OnDisable()
	{
		if (GameManager.Instance)
        {
			GameManager.Instance.OnScoreUpdate.RemoveListener(UpdateText);
        }
	}

	public void UpdateText(int value)
	{
		textScore.text = "Collectible en poche " + value + "/" + GameManager.Instance.maxCollectibles;
	}
}
