using System.Collections.Generic;
using UnityEngine;

public class Katamari : MonoBehaviour
{
    [SerializeField] private AudioSource _equipAudioSource;
    [SerializeField] private AudioSource _bonkAudioSource;
    [SerializeField] private AudioSource _unequipAudioSource;
    [SerializeField] private float _radiusGrowAmount = 1.0f;
    [SerializeField] private Collider _katamariCollider;
    [SerializeField] private Transform _sphereTransform;

   [SerializeField] private List<Collectable> _katamariCollection = new List<Collectable>();

    // ------------------------------------------------------------------------
    private void Start()
    {
        SetSpherePosition();
    }

    // ------------------------------------------------------------------------
    private void OnTriggerEnter(Collider otherCollider)
    {
        Collectable collectable = otherCollider.GetComponent<Collectable>();
        if (collectable != null &&
            otherCollider.bounds.extents.magnitude <= _katamariCollider.bounds.extents.magnitude)
        {
            _sphereTransform.localScale += Vector3.one * _radiusGrowAmount;
            SetSpherePosition();

            _katamariCollection.Add(collectable);
            collectable.Collect(_sphereTransform);

            NPC npc = otherCollider.GetComponent<NPC>();
            if (npc != null)
            {
                npc.PickUp();
            }

            _equipAudioSource.Play();
        }
    }

    // ------------------------------------------------------------------------
    private void OnCollisionEnter (Collision collision)
    {
        if (_katamariCollection.Count > 0 &&
            collision.gameObject.CompareTag("Obstacle"))
        {
            _sphereTransform.localScale -= Vector3.one * _radiusGrowAmount;
            SetSpherePosition();

            int randomIndex = Random.Range(0, _katamariCollection.Count);
            Collectable collectable = _katamariCollection[randomIndex];
            Vector3 dropPosition = _sphereTransform.position +
                transform.parent.up * (_sphereTransform.lossyScale.x + 1.0f);
            collectable.Drop(dropPosition);
            _katamariCollection.RemoveAt(randomIndex);

            _bonkAudioSource.Play();
            _unequipAudioSource.Play();
        }
    }

    // ------------------------------------------------------------------------
    // Uncomment this method by removing the /* and */ AFTER you've added the
    //      _katamariCollection member variable.
    // You don't need to code anything else in this method :)
    // This method sets up the sphere to be in the corret position in front
    //      of the player, and ensures all of the objects inside the katamari
    //      remain in its center.
    private void SetSpherePosition ()
    {
        // place the sphere in front of the player
        _sphereTransform.position = transform.parent.position +
                transform.parent.up * _sphereTransform.lossyScale.x/2.0f +
                transform.parent.forward * (_sphereTransform.lossyScale.x/2.0f + 1.0f);

        // move all of the katamari objects to the new katamari center
        foreach(Collectable collectable in _katamariCollection)
        {
            if(collectable != null)
            {
                collectable.transform.position = _sphereTransform.position;   
            }
            else
            {
                Debug.LogError("null item in katamari collectables list");
            }
        }
    }
}
