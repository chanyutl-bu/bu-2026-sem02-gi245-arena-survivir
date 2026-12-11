using UnityEngine;

public class UnityAudioService : IAudioService
{
    private readonly AudioSource source;
    private readonly AudioClip scoreClip;
    private readonly AudioClip hitClip;

    public UnityAudioService(AudioSource source, AudioClip scoreClip, AudioClip hitClip)
    {
        this.source = source;
        this.scoreClip = scoreClip;
        this.hitClip = hitClip;
    }

    public void PlayScore()
    {
        if (source != null && scoreClip != null)
        {
            source.PlayOneShot(scoreClip);
        }
    }

    public void PlayHit()
    {
        if (source != null && hitClip != null)
        {
            source.PlayOneShot(hitClip);
        }
    }
}
