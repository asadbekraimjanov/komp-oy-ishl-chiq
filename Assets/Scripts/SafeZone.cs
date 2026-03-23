using UnityEngine;

public class SafeZone : MonoBehaviour
{
    public static int savedPeople = 0;

    void OnTriggerEnter2D(Collider2D other)
    {
        RescuePerson person = other.GetComponent<RescuePerson>();

        if (person != null && person.isFollowing)
        {
            savedPeople++;
            Debug.Log("Odam xavfsiz joyga yetdi! Jami: " + savedPeople);

            Destroy(other.gameObject); // odamni yo‘qolish
        }
    }
}
