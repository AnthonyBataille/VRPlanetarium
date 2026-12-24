using System.Collections;
using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class AmbientMusic : MonoBehaviour
{
    private IEnumerator Start()
    {
        AudioSource source = GetComponent<AudioSource>();
        AudioClip clip = source.clip;
        if (clip == null)
        {
            Debug.LogError("AmbientMusic: no clip assigned.", this);
            yield break;
        }

        // Give Play On Awake a chance to start before retrying once.
        yield return null;
        if (!source.isPlaying && source.playOnAwake && source.isActiveAndEnabled)
        {
            Debug.LogWarning($"AmbientMusic: retrying playback, clip state {clip.loadState}.", this);
            source.Play();
        }

        yield return new WaitForSecondsRealtime(1f);
        string status = $"AmbientMusic: {clip.name}, state={clip.loadState}, " +
            $"playing={source.isPlaying}, samples={source.timeSamples}, " +
            $"listenerPaused={AudioListener.pause}, output={AudioSettings.outputSampleRate} Hz";
        if (!source.isPlaying || source.timeSamples == 0)
            Debug.LogWarning(status, this);
        else
            Debug.Log(status, this);
    }
}
