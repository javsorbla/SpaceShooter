using System;
using UnityEngine;

[Serializable]
public class EnemySpawnEntry
{
    [SerializeField] private GameObject prefab;
    [SerializeField, Min(0f)] private float weight = 1f;

    public GameObject Prefab => prefab;
    public float Weight => weight;
}