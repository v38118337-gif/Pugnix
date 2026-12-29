using System;
using System.Collections;
using UnityEngine;

namespace STRIKON
{
    public sealed class TrainingSessionController : MonoBehaviour
    {
        private CameraPreviewController cameraController;
        private IPoseSource poseSource;
        private JabDetector jabDetector;
        private Coroutine startupRoutine;
        private float elapsedSeconds;
        private int jabCandidates;
        private bool active;

        public bool IsActive => active;
        public bool IsStarting => startupRoutine != null;
        public float ElapsedSeconds => elapsedSeconds;
        public int JabCandidates => jabCandidates;

        public event Action SessionChanged;
        public event Action<string> StatusChanged;

        public void Initialize(CameraPreviewController camera, IPoseSource source = null)
        {
            if (camera == null)
                throw new ArgumentNullException(nameof(camera));

            if (poseSource != null)
                poseSource.PoseReceived -= SubmitPoseFrame;

            if (jabDetector != null)
                jabDetector.JabCandidateDetected -= OnJabCandidate;

            cameraController = camera;
            jabDetector = new JabDetector();
            jabDetector.JabCandidateDetected += OnJabCandidate;
            SetPoseSource(source);

            StatusChanged?.Invoke("Pronto. Inicie uma sessão para solicitar acesso à câmera.");
        }

        public void SetPoseSource(IPoseSource source)
        {
            if (poseSource != null)
                poseSource.PoseReceived -= SubmitPoseFrame;

            poseSource = source;

            if (poseSource != null)
                poseSource.PoseReceived += SubmitPoseFrame;

            if (!active)
            {
                string state = poseSource == null
                    ? "Nenhum provedor de pose conectado."
                    : poseSource.IsReady
                        ? "Provedor de pose conectado."
                        : "Provedor de pose conectado; aguardando inicialização.";
                StatusChanged?.Invoke(state);
            }
        }

        private void Update()
        {
            if (!active) return;
            elapsedSeconds += Time.deltaTime;
            SessionChanged?.Invoke();
        }

        public void StartSession()
        {
            if (active || startupRoutine != null || cameraController == null)
                return;

            startupRoutine = StartCoroutine(StartCameraAndSession());
        }

        private IEnumerator StartCameraAndSession()
        {
            // Ensure StartCoroutine assigns startupRoutine before this routine can finish.
            yield return null;
            StatusChanged?.Invoke("Solicitando permissão da câmera...");
            yield return cameraController.StartCamera();

            if (this == null)
                yield break;

            if (!cameraController.IsRunning)
            {
                StatusChanged?.Invoke("Câmera indisponível. Verifique a permissão e tente novamente.");
                startupRoutine = null;
                yield break;
            }

            elapsedSeconds = 0f;
            jabCandidates = 0;
            jabDetector.Reset();
            active = true;
            startupRoutine = null;

            if (poseSource == null)
                StatusChanged?.Invoke("Câmera ativa. Conecte um provedor de pose para analisar golpes.");
            else if (!poseSource.IsReady)
                StatusChanged?.Invoke("Câmera ativa. Aguardando o provedor de pose.");
            else
                StatusChanged?.Invoke("Câmera e provedor de pose ativos.");

            SessionChanged?.Invoke();
        }

        public void StopSession()
        {
            if (startupRoutine != null)
            {
                StopCoroutine(startupRoutine);
                startupRoutine = null;
            }

            active = false;
            if (cameraController != null)
                cameraController.StopCamera();

            StatusChanged?.Invoke("Sessão encerrada.");
            SessionChanged?.Invoke();
        }

        public void SubmitPoseFrame(PoseFrame frame)
        {
            if (active && frame != null && jabDetector != null)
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
            if (poseSource != null)
                poseSource.PoseReceived -= SubmitPoseFrame;

            if (jabDetector != null)
                jabDetector.JabCandidateDetected -= OnJabCandidate;

            StopSession();
        }
    }
}
