using UnityEngine;

public class HeartCollect : MonoBehaviour
{
    [Header("Coin Settings")]
    [SerializeField] private float health = 1;
    [SerializeField] private GameObject collectEffectPrefab;
    [SerializeField] private AudioClip collectSound;
    [SerializeField] private float destroyDelay = 0.05f;

    private AudioSource audioSource;

    private void Awake()
    {
        //audioSource = FindObjectOfType<AudioSource>();

    }

    private void Start()
    {

    }

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;

        PlayerStats.Instance.Heal(health);

        // Spawn effect
        if (collectEffectPrefab)
        {
            GameObject fx = Instantiate(collectEffectPrefab, transform.position, Quaternion.identity);
            Destroy(fx, 2f);
        }

        // Play sound
        if (collectSound && audioSource)
            audioSource.PlayOneShot(collectSound);

        // Hide coin and destroy
        GetComponent<Collider>().enabled = false;
        GetComponentInChildren<MeshRenderer>().enabled = false;
        Destroy(gameObject, destroyDelay);
    }

}