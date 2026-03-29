using UnityEngine;

namespace BenchWarmerGame.Opening
{
    public static class OpeningBootstrap
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void CreateOpeningSequence()
        {
            if (Object.FindFirstObjectByType<OpeningSequenceController>() != null)
            {
                return;
            }

            GameObject controllerObject = new("OpeningSequence");
            Object.DontDestroyOnLoad(controllerObject);
            controllerObject.AddComponent<OpeningSequenceController>();
        }
    }
}
