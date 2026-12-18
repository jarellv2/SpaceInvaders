using UnityEngine;

public class CrabFactory : AlienFactory
{
    public GameObject crabPrefab;

    public override Alien CreateAlien(Vector3 position, Transform parent)
    {
        GameObject obj = Instantiate(crabPrefab, position, Quaternion.identity, parent);
        return obj.GetComponent<Alien>();
    }
}