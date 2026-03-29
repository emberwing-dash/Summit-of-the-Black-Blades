using UnityEngine;

public class GoblinVision : MonoBehaviour
{
    private GoblinAI ai;

    void Start()
    {
        ai = GetComponentInParent<GoblinAI>();
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            ai.SetChasing(true);
        }
    }
}