using System;
using UnityEngine;

namespace STRIKON
{
    /// <summary>
    /// Lifecycle-capable pose providers can be started with the active camera
    /// texture and stopped with the training session.
    /// </summary>
    public interface IManagedPoseSource : IPoseSource
    {
        bool Start(WebCamTexture cameraTexture, bool isFrontFacing);
        void Stop();
    }

    /// <summary>
    /// Narrow boundary implemented by the pinned MediaPipe plugin integration.
    /// Keeping the native plugin behind this interface prevents MediaPipe
    /// namespaces and native binaries from leaking into STRIKON's core.
    /// </summary>
    public interface IMediaPipePoseRunner
    {
        bool IsRunning { get; }
        event Action<double, MediaPipeLandmarkSample[]> PoseResultReceived;
        bool Start(WebCamTexture cameraTexture, bool isFrontFacing);
        void Stop();
    }

    /// <summary>
    /// Converts the concrete plugin runner's results to the app's normalized
    /// IPoseSource contract. The runner lives in a separately gated assembly.
    /// </summary>
    public sealed class MediaPipePoseSource : IManagedPoseSource, IDisposable
    {
        private readonly IMediaPipePoseRunner runner;
        private bool subscribed;

        public bool IsReady => runner != null && runner.IsRunning;
        public event Action<PoseFrame> PoseReceived;

        public MediaPipePoseSource(IMediaPipePoseRunner runner)
        {
            this.runner = runner ?? throw new ArgumentNullException(nameof(runner));
        }

        public bool Start(WebCamTexture cameraTexture, bool isFrontFacing)
        {
            if (cameraTexture == null || !cameraTexture.isPlaying)
                return false;

            Subscribe();
            bool started;
            try
            {
                started = runner.Start(cameraTexture, isFrontFacing);
            }
            catch
            {
                Unsubscribe();
                throw;
            }

            if (!started)
                Unsubscribe();

            return started;
        }

        public void Stop()
        {
            try
            {
                runner.Stop();
            }
            finally
            {
                Unsubscribe();
            }
        }

        private void Subscribe()
        {
            if (subscribed) return;
            runner.PoseResultReceived += OnPoseResult;
            subscribed = true;
        }

        private void Unsubscribe()
        {
            if (!subscribed) return;
            runner.PoseResultReceived -= OnPoseResult;
            subscribed = false;
        }

        private void OnPoseResult(double timestampMilliseconds, MediaPipeLandmarkSample[] landmarks)
        {
            if (MediaPipePoseMapper.TryMap(timestampMilliseconds, landmarks, out PoseFrame frame))
                PoseReceived?.Invoke(frame);
            else
                PoseReceived?.Invoke(null);
        }

        public void Dispose() => Stop();
    }
}
