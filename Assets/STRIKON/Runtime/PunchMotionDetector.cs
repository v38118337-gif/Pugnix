using System;
using UnityEngine;

namespace STRIKON
{
    /// <summary>
    /// Conservative single-hand punch-motion candidate detector.
    /// Uses the shoulder-elbow-wrist angle in the image plane. This is a
    /// movement candidate only; it does not validate punch quality or power.
    /// A separate instance should be used for each anatomical hand.
    /// </summary>
    public sealed class PunchMotionDetector
    {
        private enum Phase { WaitingForExtension, Extended }

        private readonly HandSide hand;
        private readonly float minimumConfidence;
        private readonly float extensionAngleDegrees;
        private readonly float returnAngleDegrees;
        private readonly double minimumCycleSeconds;
        private readonly double maximumFrameGapSeconds;
        private readonly double cooldownSeconds;

        private Phase phase;
        private double extensionStartedAt;
        private double lastTimestamp = double.NegativeInfinity;
        private double lastCandidateAt = double.NegativeInfinity;

        public event Action<HandSide> CandidateDetected;
        public event Action<HandSide, double> CandidateDetectedAt;

        public PunchMotionDetector(
            HandSide hand,
            float minimumConfidence = 0.70f,
            float extensionAngleDegrees = 155f,
            float returnAngleDegrees = 125f,
            double minimumCycleSeconds = 0.08,
            double maximumFrameGapSeconds = 0.20,
            double cooldownSeconds = 0.35)
        {
            if (extensionAngleDegrees <= returnAngleDegrees ||
                returnAngleDegrees < 0f || extensionAngleDegrees > 180f)
                throw new ArgumentOutOfRangeException(nameof(extensionAngleDegrees));
            if (minimumCycleSeconds < 0 || maximumFrameGapSeconds <= 0 || cooldownSeconds < 0)
                throw new ArgumentOutOfRangeException(nameof(minimumCycleSeconds));

            this.hand = hand;
            this.minimumConfidence = Mathf.Clamp01(minimumConfidence);
            this.extensionAngleDegrees = extensionAngleDegrees;
            this.returnAngleDegrees = returnAngleDegrees;
            this.minimumCycleSeconds = minimumCycleSeconds;
            this.maximumFrameGapSeconds = maximumFrameGapSeconds;
            this.cooldownSeconds = cooldownSeconds;
        }

        public void Reset()
        {
            phase = Phase.WaitingForExtension;
            extensionStartedAt = 0;
            lastTimestamp = double.NegativeInfinity;
            lastCandidateAt = double.NegativeInfinity;
        }

        public void Process(PoseFrame frame)
        {
            if (frame == null) { ResetMotion(); return; }

            if (double.IsNaN(frame.TimestampSeconds) ||
                double.IsInfinity(frame.TimestampSeconds) ||
                frame.TimestampSeconds <= lastTimestamp)
            {
                ResetMotion();
                return;
            }

            if (!double.IsNegativeInfinity(lastTimestamp) &&
                frame.TimestampSeconds - lastTimestamp > maximumFrameGapSeconds)
            {
                phase = Phase.WaitingForExtension;
            }
            lastTimestamp = frame.TimestampSeconds;

            BodyLandmark shoulderKey = hand == HandSide.Left
                ? BodyLandmark.LeftShoulder : BodyLandmark.RightShoulder;
            BodyLandmark elbowKey = hand == HandSide.Left
                ? BodyLandmark.LeftElbow : BodyLandmark.RightElbow;
            BodyLandmark wristKey = hand == HandSide.Left
                ? BodyLandmark.LeftWrist : BodyLandmark.RightWrist;

            if (!frame.TryGet(shoulderKey, out Landmark shoulder) ||
                !frame.TryGet(elbowKey, out Landmark elbow) ||
                !frame.TryGet(wristKey, out Landmark wrist) ||
                shoulder.Confidence < minimumConfidence ||
                elbow.Confidence < minimumConfidence ||
                wrist.Confidence < minimumConfidence)
            {
                phase = Phase.WaitingForExtension;
                return;
            }

            Vector2 upperArm = shoulder.Position - elbow.Position;
            Vector2 forearm = wrist.Position - elbow.Position;
            if (upperArm.sqrMagnitude < 0.0001f || forearm.sqrMagnitude < 0.0001f)
            {
                phase = Phase.WaitingForExtension;
                return;
            }

            float angle = Vector2.Angle(upperArm, forearm);
            if (phase == Phase.WaitingForExtension)
            {
                if (angle >= extensionAngleDegrees &&
                    frame.TimestampSeconds - lastCandidateAt >= cooldownSeconds)
                {
                    extensionStartedAt = frame.TimestampSeconds;
                    phase = Phase.Extended;
                }
                return;
            }

            if (angle <= returnAngleDegrees)
            {
                double cycleDuration = frame.TimestampSeconds - extensionStartedAt;
                phase = Phase.WaitingForExtension;
                if (cycleDuration < minimumCycleSeconds)
                    return;

                lastCandidateAt = frame.TimestampSeconds;
                CandidateDetected?.Invoke(hand);
                CandidateDetectedAt?.Invoke(hand, frame.TimestampSeconds);
            }
        }

        private void ResetMotion()
        {
            phase = Phase.WaitingForExtension;
            lastTimestamp = double.NegativeInfinity;
        }
    }
}