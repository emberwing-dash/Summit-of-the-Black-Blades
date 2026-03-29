using UnityEngine;

public class VultureDetection : MonoBehaviour
{
    public VultureEnemy vulture;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            vulture.TriggerAttack(other.transform);
        }
    }
}