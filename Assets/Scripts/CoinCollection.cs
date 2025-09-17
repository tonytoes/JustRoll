using TMPro;
using UnityEngine;

public class CoinCollection : MonoBehaviour
{
    private int Pickup = 0;
    public AudioClip coinSFX;   
    public float volume = 1f;   

    public TextMeshProUGUI coinText;

    private void Start()
    {
        coinText.text = Pickup.ToString("D4");
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("PickUp"))
        {
            Pickup++;
            coinText.text = Pickup.ToString("D4");
            Debug.Log(Pickup);
            AudioSource.PlayClipAtPoint(coinSFX, transform.position, volume);
            Destroy(other.gameObject);
        }
    }
}
