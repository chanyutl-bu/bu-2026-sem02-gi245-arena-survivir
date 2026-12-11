using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    [SerializeField] private int maxHp = 100;

    [Header("Events")]
    [SerializeField] private IntEventChannelSO hpChangedChannel;
    [SerializeField] private VoidEventChannelSO playerDiedChannel;

    private IAudioService audioService = new NullAudioService();
    private int? currentHp;

    public int MaxHp => maxHp;
    public int CurrentHp => currentHp ?? maxHp;
    public bool IsDead { get; private set; }

    void Awake()
    {
        currentHp = maxHp;
        IsDead = false;
    }

    public void Initialize(IAudioService service)
    {
        audioService = service ?? new NullAudioService();
    }

    public void TakeDamage(int amount)
    {
        if (IsDead || amount <= 0) return;

        int nextHp = Mathf.Max(0, CurrentHp - amount);
        currentHp = nextHp;

        bool diedNow = nextHp <= 0;
        if (diedNow)
        {
            IsDead = true;
        }

        audioService.PlayHit();

        if (hpChangedChannel != null)
        {
            hpChangedChannel.Raise(CurrentHp);
        }

        if (diedNow && playerDiedChannel != null)
        {
            playerDiedChannel.Raise();
        }
    }
}
