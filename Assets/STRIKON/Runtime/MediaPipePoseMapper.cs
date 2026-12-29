using System;
using UnityEngine;

namespace STRIKON
{
    /// <summary>
    /// MediaPipe Pose Landmarker landmark indices (0-32).
    /// Values follow the official MediaPipe Pose landmark ordering.
    /// </summary>
    public enum MediaPipePoseLandmark
    {
        Nose = 0,
        LeftEyeInner = 1,
        LeftEye = 2,
        LeftEyeOuter = 3,
        RightEyeInner = 4,
        RightEye = 5,
        RightEyeOuter = 6,
        LeftEar = 7,
        RightEar = 8,
        MouthLeft = 9,
        MouthRight = 10,
        LeftShoulder = 11,
        RightShoulder = 12,
        LeftElbow = 13,
        RightElbow = 14,
        LeftWrist = 15,
        RightWrist = 16,
        LeftPinky = 17,
        RightPinky = 18,
        LeftIndex = 19,
        RightIndex = 20,
        LeftThumb = 21,
        RightThumb = 22,
        LeftHip = 23,
        RightHip = 24,
        LeftKnee = 25,
        RightKnee = 26,
        LeftAnkle = 27,
        RightAnkle = 28,
        LeftHeel = 29,
        RightHeel = 30,
        LeftFootIndex = 31,
        RightFootIndex = 32
    }

    /// <summary>
    /// Plugin-neutral representation of one MediaPipe normalized landmark.
    /// Visibility and presence are optional because Tasks versions expose
    /// these confidence values differently across result types.
    /// </summary>
    [Serializable]
    public struct MediaPipeLandmarkSample
    {
        public Vector3 Position;
        public float Visibility;
        public float Presence;
        public bool HasVisibility;
        public bool HasPresence;

        public MediaPipeLandmarkSample(
            Vector3 position,
            float visibility,
            float presence,
            bool hasVisibility = true,
            bool hasPresence = true)
        {
            Position = position;
            Visibility = visibility;
            Presence = presence;
            HasVisibility = hasVisibility;
            HasPresence = hasPresence;
        }
    }

    /// <summary>
    /// Maps MediaPipe's 33 pose landmarks into STRIKON's stable anatomical
    /// schema. The first eight BodyLandmark ordinals are intentionally kept
    /// compatible with the original detector contract.
    /// </summary>
    public static class MediaPipePoseMapper
    {
        private static readonly int[] MediaPipeIndicesByBodyLandmark =
        {
            11, 12, 13, 14, 15, 16, 23, 24,
            0, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10,
            17, 18, 19, 20, 21, 22, 25, 26, 27, 28, 29, 30, 31, 32
        };

        public static bool TryMap(
            double timestampMilliseconds,
            MediaPipeLandmarkSample[] source,
            out PoseFrame poseFrame)
        {
            poseFrame = null;
            if (source == null || source.Length < 33 ||
                double.IsNaN(timestampMilliseconds) ||
                double.IsInfinity(timestampMilliseconds) ||
                timestampMilliseconds < 0d)
                return false;

            var mapped = new Landmark[MediaPipeIndicesByBodyLandmark.Length];
            for (int bodyIndex = 0; bodyIndex < MediaPipeIndicesByBodyLandmark.Length; bodyIndex++)
            {
                MediaPipeLandmarkSample sample = source[MediaPipeIndicesByBodyLandmark[bodyIndex]];
                float confidence = GetConfidence(sample);
                Vector2 position = new Vector2(sample.Position.x, sample.Position.y);

                if (!IsFinite(position.x) || !IsFinite(position.y))
                    return false;

                mapped[bodyIndex] = new Landmark(position, confidence);
            }

            poseFrame = new PoseFrame(timestampMilliseconds / 1000d, mapped);
            return true;
        }

        private static float GetConfidence(MediaPipeLandmarkSample sample)
        {
            if (!sample.HasVisibility && !sample.HasPresence)
                return 0f;

            float confidence = 1f;
            if (sample.HasVisibility)
                confidence = Mathf.Min(confidence, IsFinite(sample.Visibility)
                    ? Mathf.Clamp01(sample.Visibility) : 0f);
            if (sample.HasPresence)
                confidence = Mathf.Min(confidence, IsFinite(sample.Presence)
                    ? Mathf.Clamp01(sample.Presence) : 0f);
            return confidence;
        }

        private static bool IsFinite(float value) =>
            !float.IsNaN(value) && !float.IsInfinity(value);
    }
}
