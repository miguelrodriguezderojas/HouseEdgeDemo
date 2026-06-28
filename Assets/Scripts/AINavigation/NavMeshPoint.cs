using UnityEngine;
using UnityEngine.AI;

public class NavMeshPoint : MonoBehaviour
{
    [Header("Point Radius")]
    [SerializeField]
    [Min(0)]
    public float radius { get; private set; } = 5f;

    [Header("Point Weight")]
    [SerializeField]
    private int weight = 1;

    public int Weight => weight;

    public float GetRadius() {  return radius; }

    private void OnEnable()
    {
        NavigationManager.Instance.Register(this);
    }

    private void OnDisable()
    {
        NavigationManager.Instance.Unregister(this);
    }

#if UNITY_EDITOR
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(transform.position, radius);
    }
#endif
}