using UnityEngine;

public class OctopusFactory : AlienFactory
{
    public GameObject octopusPrefab;

    public override Alien CreateAlien(Vector3 position, Transform parent)
    {
        GameObject obj = Instantiate(octopusPrefab, position, Quaternion.identity, parent);
        return obj.GetComponent<Alien>();
    }
}