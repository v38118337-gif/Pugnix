using NUnit.Framework;
using UnityEngine;

namespace STRIKON.Tests
{
    public class PunchMotionDetectorTests
    {
        private static PoseFrame Frame(double time, float elbowAngle, float confidence = 0.95f)
        {
            // Shoulder at (0,0), elbow at (0.5,0). Wrist position is chosen
            // to create the requested internal elbow angle.
            float radians = elbowAngle * Mathf.Deg2Rad;
            var landmarks = new Landmark[8];
            landmarks[(int)BodyLandmark.LeftShoulder] = new Landmark(new Vector2(0f, 0f), confidence);
            landmarks[(int)BodyLandmark.LeftElbow] = new Landmark(new Vector2(0.5f, 0f), confidence);
            landmarks[(int)BodyLandmark.LeftWrist] = new Landmark(
                new Vector2(0.5f + Mathf.Cos(Mathf.PI - radians) * 0.5f,
                            Mathf.Sin(Mathf.PI - radians) * 0.5f), confidence);
            landmarks[(int)BodyLandmark.RightShoulder] = new Landmark(new Vector2(1f, 0f), confidence);
            landmarks[(int)BodyLandmark.RightElbow] = new Landmark(new Vector2(1f, 0.5f), confidence);
            landmarks[(int)BodyLandmark.RightWrist] = new Landmark(new Vector2(1f, 1f), confidence);
            return new PoseFrame(time, landmarks);
        }

        [Test]
        public void EmitsOneCandidateAfterExtensionAndReturn()
        {
            var detector = new PunchMotionDetector(HandSide.Left);
            int count = 0;
            detector.CandidateDetected += _ => count++;
            detector.Process(Frame(0.00, 90f));
            detector.Process(Frame(0.08, 165f));
            detector.Process(Frame(0.16, 170f));
            detector.Process(Frame(0.24, 110f));
            detector.Process(Frame(0.32, 90f));
            Assert.AreEqual(1, count);
        }

        [Test]
        public void DoesNotEmitForLowConfidenceLandmarks()
        {
            var detector = new PunchMotionDetector(HandSide.Left);
            int count = 0;
            detector.CandidateDetected += _ => count++;
            detector.Process(Frame(0.00, 90f));
            detector.Process(Frame(0.08, 165f, 0.2f));
            detector.Process(Frame(0.16, 100f));
            Assert.AreEqual(0, count);
        }

        [Test]
        public void IgnoresDuplicateOrOutOfOrderTimestamps()
        {
            var detector = new PunchMotionDetector(HandSide.Left);
            int count = 0;
            detector.CandidateDetected += _ => count++;
            detector.Process(Frame(0.00, 90f));
            detector.Process(Frame(0.10, 165f));
            detector.Process(Frame(0.10, 100f));
            Assert.AreEqual(0, count);
        }

        [Test]
        public void DoesNotBridgeLongTrackingGap()
        {
            var detector = new PunchMotionDetector(HandSide.Left);
            int count = 0;
            detector.CandidateDetected += _ => count++;
            detector.Process(Frame(0.00, 90f));
            detector.Process(Frame(0.10, 165f));
            detector.Process(Frame(0.50, 100f));
            Assert.AreEqual(0, count);
        }

        [Test]
        public void DoesNotCountExtensionWithoutReturn()
        {
            var detector = new PunchMotionDetector(HandSide.Left);
            int count = 0;
            detector.CandidateDetected += _ => count++;
            detector.Process(Frame(0.00, 90f));
            detector.Process(Frame(0.10, 165f));
            detector.Process(Frame(0.20, 170f));
            Assert.AreEqual(0, count);
        }
    }
}