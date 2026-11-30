using UnityEngine;

public enum ItemRarity
{
    Common,
    Uncommon,
    Rare
}

public class Collectable : MonoBehaviour
{
    [SerializeField] private ItemRarity _rarity;

    private Collider[] _colliders;
    private Rigidbody _rigidbody;
    private GameController _gameController;

    // ------------------------------------------------------------------------
    private void Awake()
    {
        _colliders = GetComponentsInChildren<Collider>();
        _rigidbody = GetComponent<Rigidbody>();
        _gameController = FindAnyObjectByType<GameController>();
    }

    // ------------------------------------------------------------------------
    public void Collect (Transform parent)
    {
        transform.SetParent(parent);
        transform.position = parent.position;

        foreach (Collider collider in _colliders)
        {
            collider.enabled = false;
        }

        _rigidbody.isKinematic = true;
        _gameController.CollectItem(_rarity);
    }

    // ------------------------------------------------------------------------
    public void Drop (Vector3 position)
    {
        transform.SetParent(null);
        transform.position = position;

        foreach (Collider collider in _colliders)
        {
            collider.enabled = true;
        }

        _rigidbody.isKinematic = false;
        _rigidbody.AddForce(Vector3.up * 5.0f, ForceMode.Impulse);
        _gameController.RemoveItem(_rarity);
    }
}