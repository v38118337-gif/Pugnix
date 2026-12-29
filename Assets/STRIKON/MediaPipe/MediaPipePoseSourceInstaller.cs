#if STRIKON_MEDIAPIPE_PLUGIN
using System.Collections;
using UnityEngine;

namespace STRIKON.MediaPipe
{
    /// <summary>
    /// Scene bridge: assign the already-initialized session and MediaPipe runner.
    /// Installs the source one frame after Start so other scene Start methods can initialize.
    /// </summary>
    public sealed class MediaPipePoseSourceInstaller : MonoBehaviour
    {
        [SerializeField] private TrainingSessionController session;
        [SerializeField] private MediaPipePoseRunner runner;

        private MediaPipePoseSource source;

        private IEnumerator Start()
        {
            yield return null;

            if (session == null || runner == null)
            {
                Debug.LogError("STRIKON MediaPipe: atribua Session e Runner no Inspector.");
                yield break;
            }

            source = new MediaPipePoseSource(runner);
            session.SetPoseSource(source);
        }

        private void OnDestroy()
        {
            if (session != null)
                session.SetPoseSource(null);

            source?.Dispose();
            source = null;
        }
    }
}
#endif
