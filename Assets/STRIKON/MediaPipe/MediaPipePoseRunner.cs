#if STRIKON_MEDIAPIPE_PLUGIN
using System;
using System.Collections;
using System.Diagnostics;
using Mediapipe.Tasks.Vision.PoseLandmarker;
using Mediapipe.Unity.Experimental;
using UnityEngine;
using Debug = UnityEngine.Debug;

namespace STRIKON.MediaPipe
{
    /// <summary>
    /// CPU-first adapter for homuler MediaPipeUnityPlugin v0.16.3.
    /// Assign the official pose_landmarker_lite.bytes or pose_landmarker_full.bytes
    /// model in the Inspector. Frames and landmarks stay on-device.
    /// </summary>
    public sealed class MediaPipePoseRunner : MonoBehaviour, IMediaPipePoseRunner
    {
        [SerializeField] private TextAsset modelAsset;
        [SerializeField, Range(5, 30)] private int inferenceFramesPerSecond = 15;
        [SerializeField, Range(0.1f, 1f)] private float minimumDetectionConfidence = 0.6f;
        [SerializeField, Range(0.1f, 1f)] private float minimumPresenceConfidence = 0.6f;
        [SerializeField, Range(0.1f, 1f)] private float minimumTrackingConfidence = 0.6f;

        private PoseLandmarker landmarker;
        private TextureFrame textureFrame;
        private PoseLandmarkerResult result;
        private Stopwatch clock;
        private Coroutine processingRoutine;
        private bool running;
        private long lastInferenceTimestampMilliseconds = -1;
        private bool cameraIsFrontFacing;

        public bool IsRunning => running;
        public event Action<double, MediaPipeLandmarkSample[]> PoseResultReceived;

        public bool Start(WebCamTexture cameraTexture, bool isFrontFacing)
        {
            if (running)
                return true;

            if (cameraTexture == null || !cameraTexture.isPlaying || cameraTexture.width <= 16)
                return false;

            if (modelAsset == null || modelAsset.bytes == null || modelAsset.bytes.Length == 0)
            {
                Debug.LogError("STRIKON MediaPipe: atribua o modelo Pose Landmarker (.bytes) ao campo Model Asset.");
                return false;
            }

            try
            {
                cameraIsFrontFacing = isFrontFacing;
                var options = new PoseLandmarkerOptions(
                    new Mediapipe.Tasks.Core.BaseOptions(
                        Mediapipe.Tasks.Core.BaseOptions.Delegate.CPU,
                        modelAssetBuffer: modelAsset.bytes),
                    runningMode: Mediapipe.Tasks.Vision.Core.RunningMode.VIDEO,
                    numPoses: 1,
                    minPoseDetectionConfidence: minimumDetectionConfidence,
                    minPosePresenceConfidence: minimumPresenceConfidence,
                    minTrackingConfidence: minimumTrackingConfidence,
                    outputSegmentationMasks: false);

                landmarker = PoseLandmarker.CreateFromOptions(options);
                result = PoseLandmarkerResult.Alloc(1, false);
                textureFrame = new TextureFrame(cameraTexture.width, cameraTexture.height, TextureFormat.RGBA32);
                clock = Stopwatch.StartNew();
                lastInferenceTimestampMilliseconds = -1;
                running = true;
                processingRoutine = StartCoroutine(ProcessFrames(cameraTexture));
                return true;
            }
            catch (Exception exception)
            {
                Debug.LogError("STRIKON MediaPipe: falha ao iniciar Pose Landmarker: " + exception);
                running = false;
                processingRoutine = null;
                ReleaseResources();
                return false;
            }
        }

        private IEnumerator ProcessFrames(WebCamTexture cameraTexture)
        {
            var waitForEndOfFrame = new WaitForEndOfFrame();
            long minimumIntervalMilliseconds = Math.Max(1, 1000 / Mathf.Clamp(inferenceFramesPerSecond, 5, 30));

            while (running && cameraTexture != null && cameraTexture.isPlaying)
            {
                yield return waitForEndOfFrame;

                if (!running || !cameraTexture.didUpdateThisFrame || cameraTexture.width <= 16)
                    continue;

                long timestampMilliseconds = clock.ElapsedMilliseconds;
                if (lastInferenceTimestampMilliseconds >= 0 &&
                    timestampMilliseconds - lastInferenceTimestampMilliseconds < minimumIntervalMilliseconds)
                    continue;

                lastInferenceTimestampMilliseconds = timestampMilliseconds;

                try
                {
                    var transformationOptions = ImageTransformationOptions.Build(
                        shouldFlipHorizontally: cameraIsFrontFacing,
                        isVerticallyFlipped: cameraTexture.videoVerticallyMirrored,
                        rotation: (RotationAngle)cameraTexture.videoRotationAngle);
                    var imageProcessingOptions = new Mediapipe.Tasks.Vision.Core.ImageProcessingOptions(
                        rotationDegrees: (int)transformationOptions.rotationAngle);

                    textureFrame.ReadTextureOnCPU(
                        cameraTexture,
                        transformationOptions.flipHorizontally,
                        transformationOptions.flipVertically);

                    using (var image = textureFrame.BuildCPUImage())
                    {
                        bool detected = landmarker.TryDetectForVideo(
                            image,
                            timestampMilliseconds,
                            imageProcessingOptions,
                            ref result);

                        bool emittedPose = false;
                        if (detected &&
                            result.poseLandmarks != null &&
                            result.poseLandmarks.Count > 0)
                        {
                            var points = result.poseLandmarks[0].landmarks;
                            if (points != null && points.Count >= 33)
                            {
                                var samples = new MediaPipeLandmarkSample[33];
                                for (int i = 0; i < samples.Length; i++)
                                {
                                    var point = points[i];
                                    samples[i] = new MediaPipeLandmarkSample(
                                        new Vector3(point.x, point.y, point.z),
                                        point.visibility.GetValueOrDefault(),
                                        point.presence.GetValueOrDefault(),
                                        point.visibility.HasValue,
                                        point.presence.HasValue);
                                }

                                PoseResultReceived?.Invoke(timestampMilliseconds, samples);
                                emittedPose = true;
                            }
                        }

                        if (!emittedPose)
                            PoseResultReceived?.Invoke(timestampMilliseconds, null);
                    }
                }
                catch (Exception exception)
                {
                    Debug.LogError("STRIKON MediaPipe: erro durante inferência: " + exception);
                    break;
                }

                yield return null;
            }

            PoseResultReceived?.Invoke(clock != null ? clock.ElapsedMilliseconds : 0d, null);
            running = false;
            processingRoutine = null;
            ReleaseResources();
        }

        public void Stop()
        {
            bool wasRunning = running;
            running = false;
            if (processingRoutine != null)
            {
                StopCoroutine(processingRoutine);
                processingRoutine = null;
            }

            try
            {
                if (wasRunning)
                    PoseResultReceived?.Invoke(clock != null ? clock.ElapsedMilliseconds : 0d, null);
            }
            finally
            {
                ReleaseResources();
            }
        }

        private void ReleaseResources()
        {
            if (landmarker != null)
            {
                ((IDisposable)landmarker).Dispose();
                landmarker = null;
            }

            if (textureFrame != null)
            {
                textureFrame.Dispose();
                textureFrame = null;
            }

            clock?.Stop();
            clock = null;
            result = default;
            lastInferenceTimestampMilliseconds = -1;
            cameraIsFrontFacing = false;
        }

        private void OnDisable() => Stop();
        private void OnDestroy() => Stop();
    }
}
#endif
