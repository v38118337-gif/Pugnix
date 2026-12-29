using System;

namespace STRIKON
{
    public enum PunchType { Jab, Cross }
    public enum PunchCombination { JabCross, CrossJab }

    /// <summary>
    /// Conservative lead/rear arm movement candidates with anatomical handedness preserved.
    /// These events are not validated boxing strikes or impact measurements.
    /// </summary>
    public sealed class PunchRecognitionPipeline
    {
        private readonly PunchMotionDetector leadDetector;
        private readonly PunchMotionDetector rearDetector;
        private readonly PunchCombinationTracker combinationTracker;

        public BoxingStance Stance { get; }
        public event Action<PunchType, HandSide, double> PunchCandidateDetected;
        public event Action<PunchCombination, double> CombinationCandidateDetected;

        public PunchRecognitionPipeline(BoxingStance stance, double maximumCombinationGapSeconds = 1.2)
        {
            if (stance != BoxingStance.Orthodox && stance != BoxingStance.Southpaw)
                throw new ArgumentOutOfRangeException(nameof(stance));

            Stance = stance;
            leadDetector = new PunchMotionDetector(BoxingStanceRules.GetLeadHand(stance));
            rearDetector = new PunchMotionDetector(BoxingStanceRules.GetRearHand(stance));
            combinationTracker = new PunchCombinationTracker(maximumCombinationGapSeconds);
            leadDetector.CandidateDetectedAt += OnLeadCandidate;
            rearDetector.CandidateDetectedAt += OnRearCandidate;
        }

        public void Reset()
        {
            leadDetector.Reset();
            rearDetector.Reset();
            combinationTracker.Reset();
        }

        public void Process(PoseFrame frame)
        {
            leadDetector.Process(frame);
            rearDetector.Process(frame);
        }

        private void OnLeadCandidate(HandSide hand, double timestampSeconds)
        {
            Register(PunchType.Jab, hand, timestampSeconds);
        }

        private void OnRearCandidate(HandSide hand, double timestampSeconds)
        {
            Register(PunchType.Cross, hand, timestampSeconds);
        }

        private void Register(PunchType type, HandSide hand, double timestampSeconds)
        {
            PunchCandidateDetected?.Invoke(type, hand, timestampSeconds);
            if (combinationTracker.TryRegister(type, timestampSeconds, out PunchCombination combination))
                CombinationCandidateDetected?.Invoke(combination, timestampSeconds);
        }
    }

    /// <summary>
    /// Recognizes only two consecutive opposite-hand candidates within a time window.
    /// It does not infer target contact, force, technique quality, or intent.
    /// </summary>
    internal sealed class PunchCombinationTracker
    {
        private readonly double maximumGapSeconds;
        private PunchType? previousType;
        private double previousTimestamp;

        public PunchCombinationTracker(double maximumGapSeconds)
        {
            if (maximumGapSeconds <= 0 || double.IsNaN(maximumGapSeconds) || double.IsInfinity(maximumGapSeconds))
                throw new ArgumentOutOfRangeException(nameof(maximumGapSeconds));
            this.maximumGapSeconds = maximumGapSeconds;
        }

        public void Reset()
        {
            previousType = null;
            previousTimestamp = 0;
        }

        public bool TryRegister(PunchType currentType, double timestampSeconds, out PunchCombination combination)
        {
            combination = default;
            if (double.IsNaN(timestampSeconds) || double.IsInfinity(timestampSeconds))
            {
                Reset();
                return false;
            }

            bool detected = false;
            if (previousType.HasValue)
            {
                double gap = timestampSeconds - previousTimestamp;
                if (gap > 0 && gap <= maximumGapSeconds && previousType.Value != currentType)
                {
                    combination = previousType.Value == PunchType.Jab
                        ? PunchCombination.JabCross
                        : PunchCombination.CrossJab;
                    detected = true;
                }
            }

            previousType = currentType;
            previousTimestamp = timestampSeconds;
            return detected;
        }
    }
}