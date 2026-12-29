using System;

namespace STRIKON
{
    /// <summary>
    /// Experimental extension/return detector. Not a biomechanical technique score.
    /// </summary>
    public sealed class JabDetector
    {
        private readonly float confidenceThreshold;
        private readonly float extensionThreshold;
        private readonly float returnThreshold;
        private bool extended;

        public event Action JabCandidateDetected;

        public JabDetector(float confidenceThreshold = 0.65f,
                           float extensionThreshold = 0.13f,
                           float returnThreshold = 0.07f)
        {
            this.confidenceThreshold = confidenceThreshold;
            this.extensionThreshold = extensionThreshold;
            this.returnThreshold = returnThreshold;
        }

        public void Reset() => extended = false;

        public void Process(PoseFrame frame, bool detectLeft = true)
        {
            if (frame == null) return;

            BodyLandmark shoulderKey = detectLeft ? BodyLandmark.LeftShoulder : BodyLandmark.RightShoulder;
            BodyLandmark wristKey = detectLeft ? BodyLandmark.LeftWrist : BodyLandmark.RightWrist;

            if (!frame.TryGet(shoulderKey, out Landmark shoulder) ||
                !frame.TryGet(wristKey, out Landmark wrist) ||
                shoulder.Confidence < confidenceThreshold ||
                wrist.Confidence < confidenceThreshold)
                return;

            float signedReach = detectLeft
                ? shoulder.Position.x - wrist.Position.x
                : wrist.Position.x - shoulder.Position.x;

            if (!extended && signedReach >= extensionThreshold)
            {
                extended = true;
                return;
            }

            if (extended && signedReach <= returnThreshold)
            {
                extended = false;
                JabCandidateDetected?.Invoke();
            }
        }
    }
}
