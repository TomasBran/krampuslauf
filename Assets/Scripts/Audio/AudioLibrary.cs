using UnityEngine;

[RequireComponent(typeof(AudioManager))]
public class AudioLibrary : MonoBehaviour
{
    [Header("References")]
    [SerializeField]
    private AudioManager _audioManager;

    [Header("Audio Clips")]
    [SerializeField]
    private AudioClip _mouseClickSound;

    [SerializeField]
    private AudioClip _shootSound;

    [SerializeField]
    private AudioClip _music;

    [SerializeField]
    private AudioClip _crowdNoise;

    [SerializeField]
    private AudioClip _dashSound;

    [SerializeField]
    private AudioClip _hitSound;

    [SerializeField]
    private AudioClip _damageSound;

    [SerializeField]
    private AudioClip _damage2Sound;

    [SerializeField]
    private AudioClip _deathSound;

    public void PlayMouseClickSound()
    {
        if (!_mouseClickSound)
            return;
        _audioManager.PlaySfx(_mouseClickSound);
    }

    public void PlayShootSound()
    {
        if (!_shootSound)
            return;
        _audioManager.PlaySfx(_shootSound);
    }

    public void PlayMusic()
    {
        if (!_music)
            return;
        _audioManager.PlayMusic(_music);
    }

    public void PlayCrowdNoise()
    {
        if (!_crowdNoise)
            return;

        _audioManager.PlayAmbience(_crowdNoise);
    }

    public void StopCrowdNoise()
    {
        if (!_crowdNoise)
            return;

        _audioManager.StopAmbience();
    }

    public void PlayDashSound()
    {
        _audioManager.PlaySfx(_dashSound);
    }

    public void PlayHitSound()
    {
        _audioManager.PlaySfx(_hitSound, true);
    }

    public void PlayDamageSound()
    {
        _audioManager.PlaySfx(_damageSound, true);
        _audioManager.PlaySfx(_damage2Sound, true);
    }

    public void PlayDeathSound()
    {
        _audioManager.PlaySfx(_deathSound);
    }
}
