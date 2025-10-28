using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class CollectibleCoin : MonoBehaviour
{
    [Header("Coin Settings")]
    [SerializeField] private int coinValue = 1;
    [SerializeField] private GameObject collectEffectPrefab;
    [SerializeField] private AudioClip collectSound;
    [SerializeField] private float destroyDelay = 0.05f;

    [Header("UI Reference")]
    [Tooltip("Assign your coin counter Text (or TMP_Text) here")]
    [SerializeField] private TextMeshProUGUI coinUIText;

    private static int totalCoins = 0;
    private AudioSource audioSource;

    private void Awake()
    {
        //audioSource = FindObjectOfType<AudioSource>();
        
    }

    private void Start()
    {
        coinUIText = GameManager.Instance.mainUIScript.CoinsNumberText;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;

        // Add coins
        totalCoins += coinValue;
        UpdateUI();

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
        GetComponentInChildren<SpriteRenderer>().enabled = false;
        Destroy(gameObject, destroyDelay);
    }

    private void UpdateUI()
    {
        if (coinUIText)
            coinUIText.text = totalCoins.ToString();
    }

    public static void ResetCoins()
    {
        totalCoins = 0;
    }
}
