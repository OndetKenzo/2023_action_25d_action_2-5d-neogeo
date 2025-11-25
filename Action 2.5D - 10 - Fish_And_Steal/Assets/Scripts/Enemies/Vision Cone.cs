using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class VisionCone : MonoBehaviour
{
    public Material VisionConeMaterial;
    public bool isAlerted;
    public bool isActive;
    public float VisionRange;
    public float VisionAngle;
    public LayerMask VisionObstructingLayer;
    public LayerMask player;
    public int VisionConeResolution = 120;
    public Mesh VisionConeMesh;
    MeshFilter MeshFilter_;

    void Start()
    {
        isActive = true;
        isAlerted = false;
        transform.gameObject.AddComponent<MeshRenderer>().material = VisionConeMaterial;
        MeshFilter_ = transform.gameObject.AddComponent<MeshFilter>();
        VisionConeMesh = new Mesh();
        VisionAngle *= Mathf.Deg2Rad;
    }


    void Update()
    {
        if(isActive)
        {
            DrawVisionCone();
        }
    }

    void DrawVisionCone()
    {
        isAlerted = false;
        RaycastHit hit;
        int[] triangles = new int[(VisionConeResolution - 1) * 3];
        Vector3[] Vertices = new Vector3[VisionConeResolution + 1];
        Vertices[0] = Vector3.zero;
        float Currentangle = -VisionAngle / 2;
        float angleIcrement = VisionAngle / (VisionConeResolution - 1);
        float Sine;
        float Cosine;

        for (int i = 0; i < VisionConeResolution; i++)
        {
            Sine = Mathf.Sin(Currentangle);
            Cosine = Mathf.Cos(Currentangle);
            Vector3 RaycastDirection = (transform.forward * Cosine) + (transform.up * Sine);
            Vector3 VertForward = (Vector3.forward * Cosine) + (Vector3.up * Sine);
            if (Physics.Raycast(transform.position, RaycastDirection, out hit, VisionRange, VisionObstructingLayer))
            {
                Vertices[i + 1] = VertForward * hit.distance;
            }
            else
            {
                Vertices[i + 1] = VertForward * VisionRange;
                if (Physics.Raycast(transform.position, RaycastDirection, VisionRange, player))
                {
                    isAlerted = true;
                }
            }
            Currentangle += angleIcrement;
        }
        for (int i = 0, j = 0; i < triangles.Length; i += 3, j++)
        {
            triangles[i] = 0;
            triangles[i + 1] = j + 1;
            triangles[i + 2] = j + 2;
        }
        VisionConeMesh.Clear();
        VisionConeMesh.vertices = Vertices;
        VisionConeMesh.triangles = triangles;
        MeshFilter_.mesh = VisionConeMesh;
    }
}