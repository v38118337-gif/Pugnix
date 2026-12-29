using UnityEngine;
using UnityEngine.UI;

namespace STRIKON
{
    /// <summary>
    /// Functional first-pass mobile training screen.
    /// The scene setup tool creates the Canvas; this component builds its controls.
    /// </summary>
    public sealed class STRIKONMobileUI : MonoBehaviour
    {
        private CameraPreviewController cameraController;
        private TrainingSessionController session;
        private RawImage cameraView;
        private Text statusText;
        private Text stanceText;
        private Text timerText;
        private Text jabText;
        private Button startButton;
        private Button stopButton;
        private Button stanceButton;
        private AspectRatioFitter previewAspect;
        private int appliedRotation = -1;
        private bool appliedVerticalMirror;
        private bool appliedFrontFacing;

        private void Awake()
        {
            cameraController = GetComponent<CameraPreviewController>();
            if (cameraController == null)
                cameraController = gameObject.AddComponent<CameraPreviewController>();

            session = GetComponent<TrainingSessionController>();
            if (session == null)
                session = gameObject.AddComponent<TrainingSessionController>();

            session.Initialize(cameraController);
        }

        private void Start()
        {
            BuildInterface();
            session.SessionChanged += Refresh;
            session.StatusChanged += SetStatus;
            session.PunchCandidateDetected += OnPunchCandidate;
            session.CombinationCandidateDetected += OnCombinationDetected;
            session.PoseFrameReceived += OnPoseFrame;
            SetStatus(session.CurrentStatus);
            Refresh();
        }

        private void Update()
        {
            if (cameraView != null && cameraController != null && cameraController.Texture != null)
            {
                WebCamTexture texture = cameraController.Texture;
                cameraView.texture = texture;

                int rotation = texture.videoRotationAngle;
                bool verticalMirror = texture.videoVerticallyMirrored;
                bool frontFacing = cameraController.IsFrontFacing;
                if (rotation != appliedRotation || verticalMirror != appliedVerticalMirror ||
                    frontFacing != appliedFrontFacing)
                {
                    appliedRotation = rotation;
                    appliedVerticalMirror = verticalMirror;
                    appliedFrontFacing = frontFacing;
                    cameraView.rectTransform.localEulerAngles = new Vector3(0f, 0f, -rotation);
                    cameraView.uvRect = new Rect(
                        frontFacing ? 1f : 0f,
                        verticalMirror ? 1f : 0f,
                        frontFacing ? -1f : 1f,
                        verticalMirror ? -1f : 1f);
                }

                if (previewAspect != null && texture.width > 16)
                {
                    bool quarterTurn = rotation == 90 || rotation == 270;
                    previewAspect.aspectRatio = quarterTurn
                        ? (float)texture.height / texture.width
                        : (float)texture.width / texture.height;
                }
            }

            if (timerText != null && session != null)
                timerText.text = FormatTime(session.ElapsedSeconds);
        }

        private void BuildInterface()
        {
            var canvasObject = new GameObject("STRIKON Canvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            canvasObject.transform.SetParent(transform, false);
            var canvas = canvasObject.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;

            var scaler = canvasObject.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1080f, 1920f);
            scaler.matchWidthOrHeight = 0.5f;

            cameraView = CreateRawImage(canvasObject.transform, "Camera Preview",
                new Vector2(0f, 0f), new Vector2(1f, 1f), new Vector2(0f, 0f), new Vector2(1f, 1f));
            cameraView.color = new Color(1f, 1f, 1f, 1f);
            previewAspect = cameraView.gameObject.AddComponent<AspectRatioFitter>();
            previewAspect.aspectMode = AspectRatioFitter.AspectMode.FitInParent;
            previewAspect.aspectRatio = 16f / 9f;

            var panel = CreatePanel(canvasObject.transform, "Training HUD",
                new Vector2(0.04f, 0.03f), new Vector2(0.96f, 0.34f));
            panel.GetComponent<Image>().color = new Color(0.035f, 0.045f, 0.06f, 0.92f);

            CreateText(panel.transform, "STRIKON", new Vector2(0.05f, 0.78f), new Vector2(0.95f, 0.98f), 44, TextAnchor.MiddleLeft);
            statusText = CreateText(panel.transform, "Status", new Vector2(0.05f, 0.60f), new Vector2(0.95f, 0.78f), 28, TextAnchor.MiddleLeft);
            stanceText = CreateText(panel.transform, "Stance", new Vector2(0.05f, 0.45f), new Vector2(0.55f, 0.61f), 28, TextAnchor.MiddleLeft);
            timerText = CreateText(panel.transform, "Timer", new Vector2(0.58f, 0.45f), new Vector2(0.95f, 0.61f), 28, TextAnchor.MiddleRight);
            jabText = CreateText(panel.transform, "Punch Counters", new Vector2(0.05f, 0.31f), new Vector2(0.95f, 0.46f), 22, TextAnchor.MiddleLeft);

            var stanceRow = CreatePanel(panel.transform, "Stance Buttons",
                new Vector2(0.04f, 0.15f), new Vector2(0.96f, 0.30f));
            CreateButton(stanceRow.transform, "ORTODOXA", new Vector2(0f, 0f), new Vector2(0.32f, 1f),
                () => session.SetStance(BoxingStance.Orthodox));
            CreateButton(stanceRow.transform, "SOUTHPAW", new Vector2(0.34f, 0f), new Vector2(0.66f, 1f),
                () => session.SetStance(BoxingStance.Southpaw));
            stanceButton = CreateButton(stanceRow.transform, "ALTERNAR", new Vector2(0.68f, 0f), new Vector2(1f, 1f),
                session.SwitchStance);

            var actionRow = CreatePanel(panel.transform, "Session Buttons",
                new Vector2(0.04f, 0.015f), new Vector2(0.96f, 0.145f));
            startButton = CreateButton(actionRow.transform, "INICIAR TREINO", new Vector2(0f, 0f), new Vector2(0.49f, 1f), session.StartSession);
            stopButton = CreateButton(actionRow.transform, "ENCERRAR", new Vector2(0.51f, 0f), new Vector2(1f, 1f), session.StopSession);

            if (FindObjectOfType<UnityEngine.EventSystems.EventSystem>() == null)
            {
                var eventSystem = new GameObject("EventSystem",
                    typeof(UnityEngine.EventSystems.EventSystem),
                    typeof(UnityEngine.EventSystems.StandaloneInputModule));
                DontDestroyOnLoad(eventSystem);
            }
        }

        private static GameObject CreatePanel(Transform parent, string objectName, Vector2 anchorMin, Vector2 anchorMax)
        {
            var panel = new GameObject(objectName, typeof(RectTransform), typeof(Image));
            panel.transform.SetParent(parent, false);
            var rect = panel.GetComponent<RectTransform>();
            rect.anchorMin = anchorMin;
            rect.anchorMax = anchorMax;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
            return panel;
        }

        private static RawImage CreateRawImage(Transform parent, string objectName,
            Vector2 anchorMin, Vector2 anchorMax, Vector2 offsetMin, Vector2 offsetMax)
        {
            var image = new GameObject(objectName, typeof(RectTransform), typeof(RawImage));
            image.transform.SetParent(parent, false);
            var rect = image.GetComponent<RectTransform>();
            rect.anchorMin = anchorMin;
            rect.anchorMax = anchorMax;
            rect.offsetMin = offsetMin;
            rect.offsetMax = offsetMax;
            return image.GetComponent<RawImage>();
        }

        private static Text CreateText(Transform parent, string value,
            Vector2 anchorMin, Vector2 anchorMax, int fontSize, TextAnchor alignment)
        {
            var label = new GameObject(value, typeof(RectTransform), typeof(Text));
            label.transform.SetParent(parent, false);
            var rect = label.GetComponent<RectTransform>();
            rect.anchorMin = anchorMin;
            rect.anchorMax = anchorMax;
            rect.offsetMin = new Vector2(8f, 2f);
            rect.offsetMax = new Vector2(-8f, -2f);

            var text = label.GetComponent<Text>();
            text.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
            text.fontSize = fontSize;
            text.alignment = alignment;
            text.color = Color.white;
            text.text = value;
            text.horizontalOverflow = HorizontalWrapMode.Wrap;
            text.verticalOverflow = VerticalWrapMode.Truncate;
            return text;
        }

        private static Button CreateButton(Transform parent, string label,
            Vector2 anchorMin, Vector2 anchorMax, UnityEngine.Events.UnityAction action)
        {
            var buttonObject = new GameObject(label, typeof(RectTransform), typeof(Image), typeof(Button));
            buttonObject.transform.SetParent(parent, false);
            var rect = buttonObject.GetComponent<RectTransform>();
            rect.anchorMin = anchorMin;
            rect.anchorMax = anchorMax;
            rect.offsetMin = new Vector2(4f, 4f);
            rect.offsetMax = new Vector2(-4f, -4f);

            var image = buttonObject.GetComponent<Image>();
            image.color = new Color(0.12f, 0.48f, 0.78f, 1f);
            var button = buttonObject.GetComponent<Button>();
            button.targetGraphic = image;
            button.onClick.AddListener(action);

            var labelText = CreateText(buttonObject.transform, label,
                Vector2.zero, Vector2.one, 26, TextAnchor.MiddleCenter);
            labelText.raycastTarget = false;
            return button;
        }

        private void Refresh()
        {
            if (session == null) return;
            if (stanceText != null)
                stanceText.text = session.HasConfiguredStance
                    ? "BASE: " + session.ActiveStance
                    : "BASE: NÃO CONFIGURADA";
            if (jabText != null)
                jabText.text = "JAB: " + session.JabCandidates + "   CROSS: " + session.CrossCandidates +
                    "   COMBOS: " + session.CombinationCandidates;
            if (startButton != null)
                startButton.interactable = !session.IsActive && !session.IsStarting && session.HasConfiguredStance;
            if (stopButton != null)
                stopButton.interactable = session.IsActive || session.IsStarting;
            if (stanceButton != null)
                stanceButton.interactable = !session.IsStarting;
        }

        private void SetStatus(string message)
        {
            if (statusText != null)
                statusText.text = message;
        }

        private void OnPunchCandidate(PunchType type, HandSide hand, double timestampSeconds)
        {
            string label = type == PunchType.Jab ? "Jab" : "Cross";
            SetStatus(label + " candidato detectado pela mão " + hand +
                ". Movimento experimental; não confirma impacto ou técnica.");
        }

        private void OnCombinationDetected(PunchCombination combination, double timestampSeconds)
        {
            string label = combination == PunchCombination.JabCross ? "Jab-Cross" : "Cross-Jab";
            SetStatus("Combinação candidata: " + label +
                ". A sequência não confirma contato ou execução correta.");
        }

        private void OnPoseFrame(PoseFrame frame)
        {
            SetStatus(frame == null
                ? "Corpo não detectado. Ajuste distância, iluminação e enquadramento."
                : "Corpo detectado. Mantenha ombros, mãos e pés visíveis.");
        }

        private static string FormatTime(float seconds)
        {
            int total = Mathf.Max(0, Mathf.FloorToInt(seconds));
            return string.Format("{0:00}:{1:00}", total / 60, total % 60);
        }

        private void OnDestroy()
        {
            if (session == null) return;
            session.SessionChanged -= Refresh;
            session.StatusChanged -= SetStatus;
            session.PunchCandidateDetected -= OnPunchCandidate;
            session.CombinationCandidateDetected -= OnCombinationDetected;
            session.PoseFrameReceived -= OnPoseFrame;
            session.StopSession();
        }
    }
}
