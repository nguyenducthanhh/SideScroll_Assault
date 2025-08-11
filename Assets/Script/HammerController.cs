using System.Collections;
using UnityEngine;

public class HammerController : MonoBehaviour
{
    [System.Serializable]
    public class Hammer
    {
        public Animator animator;
        public string animationName;
    }

    public Hammer[] hammers;
    private float delayBetweenHammers = 0.4f;
    private float additionalDelay = 0.6f;

    private float maxAnimLength = 0f;

    void Start()
    {
        foreach (var hammer in hammers)
        {
            foreach (var clip in hammer.animator.runtimeAnimatorController.animationClips)
            {
                if (clip.name == hammer.animationName && clip.length > maxAnimLength)
                {
                    maxAnimLength = clip.length;
                }
            }
        }

        StartCoroutine(PlayHammerSequenceLoop());
    }

    IEnumerator PlayHammerSequenceLoop()
    {
        while (true)
        {
            for (int i = 0; i < hammers.Length; i++)
            {
                yield return new WaitForSeconds(i == 0 ? 0f : delayBetweenHammers);
                hammers[i].animator.Play(hammers[i].animationName, 0, 0f);
            }

            // Đợi sau khi hammer cuối cùng kết thúc + thêm delay
            yield return new WaitForSeconds(maxAnimLength * additionalDelay);
        }
    }
}
