using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Fruit : MonoBehaviour
{
    public GameObject whole;
    public GameObject sliced;

    private Rigidbody fruitRigibody;
    private Collider fruitCollider;
    private ParticleSystem juicePartileEffect;
    private bool isFirst;

    private void Awake()
    {
        fruitRigibody = GetComponent<Rigidbody>();
        fruitCollider = GetComponent<Collider>();
        juicePartileEffect = transform.GetChild(2).GetComponent<ParticleSystem>();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            Blade blade = other.GetComponent<Blade>();
            Slice(blade.direction, blade.transform.position, blade.sliceForce);
        }

        if (other.CompareTag("Finish") && whole.activeSelf)
        {
            if (!isFirst)
            {
                isFirst = true;
            }
            else
            {
                GameManager.Instance.Explode();
            }
        }
    }

    private void Slice(Vector3 direction, Vector3 position, float force)
    {
        GameManager.Instance.IncreaseScore();

        whole.SetActive(false);
        sliced.SetActive(true);

        fruitCollider.enabled = false;
        juicePartileEffect.Play();

        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        sliced.transform.rotation = Quaternion.Euler(0,0,angle);

        Rigidbody[] slices = transform.GetComponentsInChildren<Rigidbody>();

        foreach (Rigidbody slice in slices) 
        {
            slice.velocity = fruitRigibody.velocity;
            slice.AddForceAtPosition(direction * force, position, ForceMode.Impulse);
        }
    }
}
