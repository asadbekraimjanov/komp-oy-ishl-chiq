using UnityEngine;

public class RescuePerson : MonoBehaviour
{
    public bool isFollowing = false;
    public Transform player;
    public float followSpeed = 3f;
    public float followDistance = 1.5f;

    void Update()
    {
        if (isFollowing && player != null)
        {
            float dist = Vector2.Distance(transform.position, player.position);

            if (dist > followDistance)
            {
                transform.position = Vector2.MoveTowards(
                    transform.position,
                    player.position,
                    followSpeed * Time.deltaTime
                );
            }
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            isFollowing = true;
            player = other.transform;
            Debug.Log("Odam qutqarildi! Endi o‘yinchi ortidan ergashadi.");
        }
    }
}
