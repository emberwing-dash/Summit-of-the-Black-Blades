using UnityEngine;

public class FloatUpDown : MonoBehaviour
{
    public float amplitude = 1f;
    public float frequency = 1f;

    private Vector3 startPos;
    private Vector3 previousPos;

    private CharacterController ridingPlayer;

    void Start()
    {
        startPos = transform.position;
        previousPos = startPos;
    }

    void Update()
    {
        float yOffset = Mathf.Sin(Time.time * frequency) * amplitude;
        Vector3 newPos = startPos + new Vector3(0f, yOffset, 0f);

        Vector3 delta = newPos - previousPos;

        // ✅ Only apply vertical movement, no horizontal interference
        if (ridingPlayer != null && ridingPlayer.isGrounded)
        {
            Vector3 playerPos = ridingPlayer.transform.position;
            playerPos.y += delta.y;
            ridingPlayer.transform.position = playerPos;
        }

        transform.position = newPos;
        previousPos = newPos;
    }

    void OnTriggerStay(Collider other)
    {
        if (ridingPlayer == null)
        {
            CharacterController cc = other.GetComponent<CharacterController>();
            if (cc != null)
                ridingPlayer = cc;
        }
    }

    void OnTriggerExit(Collider other)
    {
        CharacterController cc = other.GetComponent<CharacterController>();
        if (cc != null && cc == ridingPlayer)
            ridingPlayer = null;
    }
}