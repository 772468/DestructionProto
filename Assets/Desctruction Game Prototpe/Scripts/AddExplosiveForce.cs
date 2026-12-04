using UnityEngine;

public class AddExplosiveForce : MonoBehaviour
{
    [SerializeField] float explosiveForce;
    [SerializeField] int timeToDestroy;

    
    private void OnEnable()
    {
        GetComponent<Rigidbody>().AddExplosionForce(explosiveForce, transform.position, 2f);
        Destroy(gameObject,timeToDestroy);
    }
}
