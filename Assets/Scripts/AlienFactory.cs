using UnityEngine;

public abstract class AlienFactory : MonoBehaviour
{
    public abstract Alien CreateAlien(Vector3 position, Transform parent);
}