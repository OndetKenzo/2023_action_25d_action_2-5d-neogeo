using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SmoothCamera : MonoBehaviour
{
    public Player player;
    public string playerName;
    public Transform playerTransform;

    public Fish fish;
    public string fishName;
    public Transform fishTransform;
    Vector3 basePosition;

    private Vector3 velocity = Vector3.zero; // Pour SmoothDamp

    public float offset_z, offset_y;
    public float smoothTime = 0.3f; // Temps de transition de SmoothDamp

    private void Awake()
    {
        basePosition = transform.position;
    }

    void Start()
    {
        player = GameManager.Instance.player;
        fish = GameManager.Instance.fish;
        playerTransform = player.transform;
        fishTransform = fish.transform;
    }

    void Update()
    {
        if (player.playerStates.HasFlag(Player.States.Active))
        {
            offset_y = 1;
            Vector3 targetPosition = playerTransform.position + new Vector3(0f, offset_y, offset_z);
            Vector3 smoothedPosition = Vector3.SmoothDamp(transform.position, targetPosition, ref velocity, smoothTime);
            transform.position = smoothedPosition;
        }
        if (fish.fishStates.HasFlag(Fish.States.Active))
        {
            offset_y = 0;
            Vector3 targetPosition = fishTransform.position + new Vector3(0f, offset_y, offset_z / 1.5f);
            Vector3 smoothedPosition = Vector3.SmoothDamp(transform.position, targetPosition, ref velocity, smoothTime);
            transform.position = smoothedPosition;
        }
    }
}
