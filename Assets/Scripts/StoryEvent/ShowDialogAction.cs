using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Story action that displays a dialog box when the step is entered.
/// Pair with <see cref="CompletionType.AfterDialogDismissal"/> on the same step
/// so the story pauses until the player dismisses the dialog.
/// </summary>
public class ShowDialogAction : StoryActionBase
{
    [Tooltip("Title shown at the top of the dialog (optional).")]
    [SerializeField] private string title;

    [Tooltip("Speaker name shown above the dialog text.")]
    private string speaker => GibberishDialogLib.CharacterName;

    [Tooltip("The body text displayed in the dialog.")]
    [SerializeField, TextArea(3, 10)] private string dialogText = "...";

    [Header("Dialog voice settings")]
    [Tooltip("Library used to convert dialog text into per-character audio clips.")]
    [SerializeField] private CharacterDialogLibrary GibberishDialogLib;

    [Tooltip("Single clip override. Plays once if useGibberishClips is false.")]
    [SerializeField] private AudioClip voiceClip;

    [Tooltip("If true, uses GibberishDialogLib to convert text to per-character clips. If false, plays voiceClip once.")]
    [SerializeField] private bool useGibberishClips = true;

    [Header("Audio spacing")]
    [Tooltip("Time in seconds between each audio clip spawning and playing.")]
    [SerializeField] private float clipSpacing = 0.1f;

    private Transform playerTransform;
    private AudioClip[] ClipArray;

    public override void Execute(StoryStepContext context)
    {
        if (context?.UIManager == null) return;

        // Show the dialog box
        context.UIManager.ShowDialog(title, speaker, dialogText);

        // Get player transform for audio spawn position
        var player = FindFirstObjectByType<Player>();
        if (player == null) return;
        playerTransform = player.transform;

        // Build clip array
        if (useGibberishClips && GibberishDialogLib != null)
        {
            ClipArray = ClippifyDialog(dialogText, GibberishDialogLib);
        }
        else if (voiceClip != null)
        {
            ClipArray = new AudioClip[] { voiceClip };
        }
        else
        {
            return; // nothing to play
        }

        // Start the main parallel worker that spawns all audio sub-workers
        ParallelWorker.StartParallelWorker(MainAudioWorkerRoutine());
    }

    /// <summary>
    /// Main worker: spawns one sub-worker per clip with spacing, then waits for all to finish.
    /// Self-destructs automatically via ParallelWorker when this coroutine completes.
    /// </summary>
    private IEnumerator MainAudioWorkerRoutine()
    {
        var workers = new List<ParallelWorker>();

        for (int i = 0; i < ClipArray.Length; i++)
        {
            var clip = ClipArray[i];
            if (clip == null) continue;

            float delay = i * clipSpacing;
            int clipIndex = i; // capture for closure

            var worker = ParallelWorker.StartParallelWorker(AudioClipWorkerRoutine(clip, delay));
            workers.Add(worker);
        }

        // Wait for all sub-workers to report done
        while (true)
        {
            bool allDone = true;
            foreach (var w in workers)
            {
                if (w != null && !w.done)
                {
                    allDone = false;
                    break;
                }
            }

            if (allDone) break;
            yield return null;
        }

        // Main worker is finished. ParallelWorker.Run() will trigger SelfDestruct.
    }

    /// <summary>
    /// Sub-worker: waits for its delay, spawns a GameObject at the player's location,
    /// plays the assigned audio clip, and cleans up when the clip finishes.
    /// </summary>
    private IEnumerator AudioClipWorkerRoutine(AudioClip clip, float delay)
    {
        yield return new WaitForSeconds(delay);

        if (clip == null || playerTransform == null) yield break;

        // Spawn a gameObject at the player's location
        var audioGO = new GameObject("[DialogAudioClip]");
        audioGO.transform.position = playerTransform.position;

        // Play the audio clip
        var source = audioGO.AddComponent<AudioSource>();
        source.clip = clip;
        source.Play();

        // Wait for the clip to finish, then die
        yield return new WaitForSeconds(clip.length);

        if (Application.isPlaying)
        {
            Destroy(audioGO);
        }
    }

    private AudioClip[] ClippifyDialog(string line, CharacterDialogLibrary voiceLib)
    {
        AudioClip[] clips = new AudioClip[line.Length];
        for (int i = 0; i < line.Length; i++)
        {
            clips[i] = voiceLib.GetClip(line[i]);
        }
        return clips;
    }
}
