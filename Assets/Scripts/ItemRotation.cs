using UnityEngine;

public class ItemRotation : MonoBehaviour
{
    public int RotationSpeed = 100;
    private Transform _itemTransform;

    void Start()
    {
        _itemTransform = GetComponent<Transform>();
    }

    void Update()
    {
        _itemTransform.Rotate(RotationSpeed * Time.deltaTime, 0, 0);
    }
}
