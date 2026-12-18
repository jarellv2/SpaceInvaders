using UnityEngine;

public class SquidFactory : AlienFactory
{
    public GameObject squidPrefab;

    public override Alien CreateAlien(Vector3 position, Transform parent)
    {
        GameObject obj = Instantiate(squidPrefab, position, Quaternion.identity, parent);
        return obj.GetComponent<Alien>();
    }
}