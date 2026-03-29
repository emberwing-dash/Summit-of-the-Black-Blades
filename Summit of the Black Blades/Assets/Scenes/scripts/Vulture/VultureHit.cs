using UnityEngine;

public class VultureHit : MonoBehaviour
{
    public GameObject vultureParent;       // main vulture
    public GameObject[] splitParts;        // assign in inspector

    private bool isDead = false;

    private void OnTriggerEnter(Collider other)
    {
        if (isDead) return;

        if (other.CompareTag("Sword"))
        {
            isDead = true;

            // 🦅 Disable movement script
            VultureEnemy enemy = vultureParent.GetComponent<VultureEnemy>();
            if (enemy != null)
                enemy.enabled = false;

            // 💥 Split into parts
            foreach (GameObject part in splitParts)
            {
                part.transform.parent = null; // detach

                Rigidbody rb = part.GetComponent<Rigidbody>();
                if (rb == null)
                    rb = part.AddComponent<Rigidbody>();

                rb.useGravity = true;

                // small explosion force
                rb.AddExplosionForce(5f, transform.position, 3f);
            }

            // ❌ disable original mesh (optional)
            vultureParent.GetComponentInChildren<Renderer>().enabled = false;

            // ⏳ destroy parent after 3 sec
            Destroy(vultureParent, 3f);
        }
    }
}