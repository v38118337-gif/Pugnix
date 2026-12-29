using System;
using UnityEngine;

namespace STRIKON
{
    public enum BodyLandmark
    {
        // Keep these first eight ordinals stable: PunchMotionDetector depends on them.
        LeftShoulder, RightShoulder, LeftElbow, RightElbow,
        LeftWrist, RightWrist, LeftHip, RightHip,
        Nose, LeftEyeInner, LeftEye, LeftEyeOuter,
        RightEyeInner, RightEye, RightEyeOuter, LeftEar, RightEar,
        MouthLeft, MouthRight, LeftPinky, RightPinky,
        LeftIndex, RightIndex, LeftThumb, RightThumb,
        LeftKnee, RightKnee, LeftAnkle, RightAnkle,
        LeftHeel, RightHeel, LeftFootIndex, RightFootIndex
    }

    [Serializable]
    public struct Landmark
    {
        public Vector2 Position;
        [Range(0f, 1f)] public float Confidence;

        public Landmark(Vector2 position, float confidence)
        {
            Position = position;
            Confidence = Mathf.Clamp01(confidence);
        }
    }

    [Serializable]
    public sealed class PoseFrame
    {
        public double TimestampSeconds { get; }
        public Landmark[] Landmarks { get; }

        public PoseFrame(double timestampSeconds, Landmark[] landmarks)
        {
            TimestampSeconds = timestampSeconds;
            Landmarks = landmarks ?? throw new ArgumentNullException(nameof(landmarks));
        }

        public bool TryGet(BodyLandmark landmark, out Landmark value)
        {
            int index = (int)landmark;
            if (index < 0 || index >= Landmarks.Length)
            {
                value = default;
                return false;
            }

            value = Landmarks[index];
            return true;
        }
    }

    public interface IPoseSource
    {
        bool IsReady { get; }
        event Action<PoseFrame> PoseReceived;
    }
}
