using UnityEngine;

public class FinishZone : MonoBehaviour
{
    public int needPeople = 2;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            if (SafeZone.savedPeople >= needPeople)
            {
                Debug.Log("Hammasi qutqarildi! Level tugadi!");
            }
            else
            {
                Debug.Log("Hali hamma odam qutqarilmadi!");
            }
        }
    }
}
