using NUnit.Framework;
using UnityEngine;

namespace STRIKON.Tests
{
    public class JabDetectorTests
    {
        private static PoseFrame Frame(float shoulderX, float wristX, float confidence = 0.95f)
        {
            var landmarks = new Landmark[8];
            landmarks[(int)BodyLandmark.LeftShoulder] = new Landmark(new Vector2(shoulderX, 0.3f), confidence);
            landmarks[(int)BodyLandmark.LeftWrist] = new Landmark(new Vector2(wristX, 0.3f), confidence);
            return new PoseFrame(0, landmarks);
        }

        [Test]
        public void EmitsCandidateAfterExtensionAndReturn()
        {
            var detector = new JabDetector(0.6f, 0.12f, 0.06f);
            int count = 0;
            detector.JabCandidateDetected += () => count++;
            detector.Process(Frame(0.6f, 0.42f));
            detector.Process(Frame(0.6f, 0.58f));
            Assert.AreEqual(1, count);
        }

        [Test]
        public void IgnoresLowConfidenceLandmarks()
        {
            var detector = new JabDetector(0.7f, 0.12f, 0.06f);
            int count = 0;
            detector.JabCandidateDetected += () => count++;
            detector.Process(Frame(0.6f, 0.42f, 0.2f));
            detector.Process(Frame(0.6f, 0.58f, 0.2f));
            Assert.AreEqual(0, count);
        }

        [Test]
        public void DoesNotEmitWithoutExtension()
        {
            var detector = new JabDetector();
            int count = 0;
            detector.JabCandidateDetected += () => count++;
            detector.Process(Frame(0.6f, 0.55f));
            detector.Process(Frame(0.6f, 0.58f));
            Assert.AreEqual(0, count);
        }
    }
}
