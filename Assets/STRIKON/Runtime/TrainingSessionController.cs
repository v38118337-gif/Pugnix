using System;
using System.Collections;
using UnityEngine;

namespace STRIKON
{
    public sealed class TrainingSessionController : MonoBehaviour
    {
        private CameraPreviewController cameraController;
        private IPoseSource poseSource;
        private PunchMotionDetector punchDetector;
        private Coroutine startupRoutine;
        private float elapsedSeconds;
        private int jabCandidates;
        private bool active;
        private BoxingStance activeStance = BoxingStance.Unconfigured;
        private HandSide lastJabHand;

        public bool IsActive => active;
        public bool IsStarting => startupRoutine != null;
        public float ElapsedSeconds => elapsedSeconds;
        public int JabCandidates => jabCandidates;
        public BoxingStance ActiveStance => activeStance;
        public HandSide LastJabHand => lastJabHand;
        public bool HasConfiguredStance => activeStance != BoxingStance.Unconfigured;
        public string CurrentStatus { get; private set; } = "Selecione sua base de luta antes de iniciar a análise.";

        public event Action SessionChanged;
        public event Action<string> StatusChanged;
        public event Action<HandSide> JabHandDetected;
        public event Action<PoseFrame> PoseFrameReceived;

        public void Initialize(CameraPreviewController camera, IPoseSource source = null)
        {
            if (camera == null)
                throw new ArgumentNullException(nameof(camera));

            if (poseSource != null)
                poseSource.PoseReceived -= SubmitPoseFrame;

            if (punchDetector != null)
                punchDetector.CandidateDetected -= OnPunchCandidate;

            cameraController = camera;
            punchDetector = HasConfiguredStance
                ? new PunchMotionDetector(BoxingStanceRules.GetLeadHand(activeStance))
                : null;
            if (punchDetector != null)
                punchDetector.CandidateDetected += OnPunchCandidate;
            SetPoseSource(source);

            PublishStatus(HasConfiguredStance
                ? "Pronto. Base " + activeStance + " selecionada."
                : "Selecione sua base de luta antes de iniciar a análise.");
        }

        public void SetStance(BoxingStance stance)
        {
            if (stance != BoxingStance.Orthodox &&
                stance != BoxingStance.Southpaw &&
                stance != BoxingStance.Unconfigured)
                throw new ArgumentOutOfRangeException(nameof(stance));

            activeStance = stance;
            if (punchDetector != null)
                punchDetector.CandidateDetected -= OnPunchCandidate;

            punchDetector = HasConfiguredStance
                ? new PunchMotionDetector(BoxingStanceRules.GetLeadHand(activeStance))
                : null;

            if (punchDetector != null)
                punchDetector.CandidateDetected += OnPunchCandidate;

            PublishStatus(HasConfiguredStance
                ? "Base ativa: " + activeStance + ". Jab atribuído à mão " +
                  BoxingStanceRules.GetLeadHand(activeStance) + "."
                : "Base não configurada. A análise de golpes está pausada.");
            SessionChanged?.Invoke();
        }

        public void SwitchStance()
        {
            if (!HasConfiguredStance)
            {
                PublishStatus("Selecione ortodoxa ou southpaw antes de alternar.");
                return;
            }

            SetStance(BoxingStanceRules.Toggle(activeStance));
        }

        public void SetPoseSource(IPoseSource source)
        {
            if (poseSource != null)
            {
                poseSource.PoseReceived -= SubmitPoseFrame;
                if (active && poseSource is IManagedPoseSource previousManaged)
                    previousManaged.Stop();
            }

            poseSource = source;

            if (poseSource != null)
                poseSource.PoseReceived += SubmitPoseFrame;

            if (active && cameraController != null && cameraController.IsRunning &&
                poseSource is IManagedPoseSource managed)
            {
                bool started = TryStartManagedSource(managed);
                PublishStatus(started
                    ? "Câmera e provedor de pose ativos."
                    : "Câmera ativa; o provedor de pose não iniciou.");
            }
            else if (!active)
            {
                string state = poseSource == null
                    ? "Nenhum provedor de pose conectado."
                    : poseSource.IsReady
                        ? "Provedor de pose conectado."
                        : "Provedor de pose conectado; aguardando inicialização.";
                PublishStatus(state);
            }
        }

        private void Update()
        {
            if (!active) return;
            elapsedSeconds += Time.deltaTime;
        }

        public void StartSession()
        {
            if (active || startupRoutine != null || cameraController == null)
                return;

            if (!HasConfiguredStance)
            {
                PublishStatus("Selecione sua base (ortodoxa ou southpaw) antes de iniciar.");
                return;
            }

            startupRoutine = StartCoroutine(StartCameraAndSession());
        }

        private IEnumerator StartCameraAndSession()
        {
            yield return null;
            PublishStatus("Solicitando permissão da câmera...");
            yield return cameraController.StartCamera();

            if (this == null)
                yield break;

            if (!cameraController.IsRunning)
            {
                PublishStatus("Câmera indisponível. Verifique a permissão e tente novamente.");
                startupRoutine = null;
                yield break;
            }

            elapsedSeconds = 0f;
            jabCandidates = 0;
            if (punchDetector != null)
                punchDetector.Reset();
            active = true;
            startupRoutine = null;

            if (poseSource is IManagedPoseSource managed)
            {
                bool started = TryStartManagedSource(managed);
                PublishStatus(started
                    ? "Câmera e provedor de pose ativos."
                    : "Câmera ativa, mas a inferência de pose não iniciou. Nenhum golpe será analisado.");
            }
            else if (poseSource == null)
                PublishStatus("Câmera ativa. Conecte um provedor de pose para analisar golpes.");
            else if (!poseSource.IsReady)
                PublishStatus("Câmera ativa. Aguardando o provedor de pose.");
            else
                PublishStatus("Câmera e provedor de pose ativos.");

            SessionChanged?.Invoke();
        }

        private void PublishStatus(string message)
        {
            CurrentStatus = message;
            StatusChanged?.Invoke(message);
        }

        private bool TryStartManagedSource(IManagedPoseSource managed)
        {
            try
            {
                return managed.Start(cameraController.Texture, cameraController.IsFrontFacing) && managed.IsReady;
            }
            catch (Exception exception)
            {
                Debug.LogError("Falha ao iniciar provedor de pose: " + exception.Message);
                return false;
            }
        }

        public void StopSession()
        {
            if (startupRoutine != null)
            {
                StopCoroutine(startupRoutine);
                startupRoutine = null;
            }

            active = false;
            if (poseSource is IManagedPoseSource managed)
                managed.Stop();

            if (cameraController != null)
                cameraController.StopCamera();

            PublishStatus("Sessão encerrada.");
            SessionChanged?.Invoke();
        }

        public void SubmitPoseFrame(PoseFrame frame)
        {
            if (!active) return;

            PoseFrameReceived?.Invoke(frame);
            if (HasConfiguredStance && frame != null && punchDetector != null)
                punchDetector.Process(frame);
        }

        private void OnPunchCandidate(HandSide hand)
        {
            if (!active) return;
            lastJabHand = hand;
            jabCandidates++;
            JabHandDetected?.Invoke(hand);
            SessionChanged?.Invoke();
        }

        private void OnDestroy()
        {
            if (poseSource != null)
                poseSource.PoseReceived -= SubmitPoseFrame;

            if (punchDetector != null)
                punchDetector.CandidateDetected -= OnPunchCandidate;

            StopSession();
        }
    }
}
