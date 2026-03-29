using UnityEngine;

public class GoblinSplit : MonoBehaviour
{
    [Header("Parts (disabled initially)")]
    public GameObject[] parts;

    [Header("Force")]
    public float splitForce = 5f;

    [Header("Mesh Root")]
    public GameObject goblinMesh;

    private bool canSplit = false;
    public GameObject goblinRoot;

    void Update()
    {
        if (canSplit && Input.GetMouseButtonDown(0))
        {
            Debug.Log("CLICK SPLIT");
            Split();
        }
    }

    void OnTriggerEnter(Collider other)
    {
        Debug.Log("Trigger: " + other.name);

        if (other.CompareTag("Sword"))
        {
            Debug.Log("Sword detected");
            canSplit = true;
        }
    }

    // 🔥 MAIN SPLIT
    void Split()
    {
        canSplit = false;

        foreach (GameObject part in parts)
        {
            part.transform.SetParent(null); // keep parts alive
            part.SetActive(true);

            Rigidbody rb = part.GetComponent<Rigidbody>();
            if (rb == null)
                rb = part.AddComponent<Rigidbody>();

            Vector3 dir = Random.onUnitSphere;
            dir.y = Mathf.Abs(dir.y);

            rb.AddForce(dir * splitForce, ForceMode.Impulse);
        }

        // hide visuals
        foreach (var r in goblinMesh.GetComponentsInChildren<Renderer>())
            r.enabled = false;


        // destroy FULL goblin
        Destroy(goblinRoot, 0.5f);
    }
}