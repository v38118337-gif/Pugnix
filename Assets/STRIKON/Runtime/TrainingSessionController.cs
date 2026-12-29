using System;
using UnityEngine;

namespace STRIKON
{
    public sealed class TrainingSessionController : MonoBehaviour
    {
        private CameraPreviewController cameraController;
        private JabDetector jabDetector;
        private float elapsedSeconds;
        private int jabCandidates;
        private bool active;

        public bool IsActive => active;
        public float ElapsedSeconds => elapsedSeconds;
        public int JabCandidates => jabCandidates;

        public event Action SessionChanged;
        public event Action<string> StatusChanged;

        public void Initialize(CameraPreviewController camera)
        {
            cameraController = camera ?? throw new ArgumentNullException(nameof(camera));
            jabDetector = new JabDetector();
            jabDetector.JabCandidateDetected += OnJabCandidate;
            StatusChanged?.Invoke("Pronto. Inicie uma sessão para solicitar acesso à câmera.");
        }

        private void Update()
        {
            if (!active) return;
            elapsedSeconds += Time.deltaTime;
            SessionChanged?.Invoke();
        }

        public void StartSession()
        {
            if (active || cameraController == null) return;
            StartCoroutine(StartCameraAndSession());
        }

        private System.Collections.IEnumerator StartCameraAndSession()
        {
            StatusChanged?.Invoke("Solicitando permissão da câmera...");
            yield return cameraController.StartCamera();

            if (!cameraController.IsRunning)
            {
                StatusChanged?.Invoke("Câmera indisponível. Verifique a permissão e tente novamente.");
                yield break;
            }

            elapsedSeconds = 0f;
            jabCandidates = 0;
            jabDetector.Reset();
            active = true;
            StatusChanged?.Invoke("Câmera ativa. Conecte um provedor de pose para analisar golpes.");
            SessionChanged?.Invoke();
        }

        public void StopSession()
        {
            active = false;
            if (cameraController != null) cameraController.StopCamera();
            StatusChanged?.Invoke("Sessão encerrada.");
            SessionChanged?.Invoke();
        }

        /// <summary>Called by a future IPoseSource adapter. No pose source is bundled yet.</summary>
        public void SubmitPoseFrame(PoseFrame frame)
        {
            if (active && frame != null)
                jabDetector.Process(frame);
        }

        private void OnJabCandidate()
        {
            if (!active) return;
            jabCandidates++;
            SessionChanged?.Invoke();
        }

        private void OnDestroy()
        {
            if (jabDetector != null)
                jabDetector.JabCandidateDetected -= OnJabCandidate;
            StopSession();
        }
    }
}
