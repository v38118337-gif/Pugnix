using NUnit.Framework;
using UnityEngine;

namespace STRIKON.Tests
{
    public class JabDetectorTests
    {
        private static PoseFrame Frame(float leftShoulderX, float leftWristX,
                                       float rightShoulderX = 0.4f, float rightWristX = 0.4f,
                                       float confidence = 0.95f)
        {
            var landmarks = new Landmark[8];
            landmarks[(int)BodyLandmark.LeftShoulder] = new Landmark(new Vector2(leftShoulderX, 0.3f), confidence);
            landmarks[(int)BodyLandmark.LeftWrist] = new Landmark(new Vector2(leftWristX, 0.3f), confidence);
            landmarks[(int)BodyLandmark.RightShoulder] = new Landmark(new Vector2(rightShoulderX, 0.3f), confidence);
            landmarks[(int)BodyLandmark.RightWrist] = new Landmark(new Vector2(rightWristX, 0.3f), confidence);
            return new PoseFrame(0, landmarks);
        }

        [Test]
        public void EmitsCandidateAfterLeftHandExtensionAndReturn()
        {
            var detector = new JabDetector(0.6f, 0.12f, 0.06f);
            HandSide? detected = null;
            detector.HandJabCandidateDetected += hand => detected = hand;
            detector.Process(Frame(0.6f, 0.42f), HandSide.Left);
            detector.Process(Frame(0.6f, 0.58f), HandSide.Left);
            Assert.AreEqual(HandSide.Left, detected);
        }

        [Test]
        public void EmitsCandidateAfterRightHandExtensionAndReturn()
        {
            var detector = new JabDetector(0.6f, 0.12f, 0.06f);
            HandSide? detected = null;
            detector.HandJabCandidateDetected += hand => detected = hand;
            detector.Process(Frame(0.6f, 0.6f, 0.4f, 0.58f), HandSide.Right);
            detector.Process(Frame(0.6f, 0.6f, 0.4f, 0.42f), HandSide.Right);
            Assert.AreEqual(HandSide.Right, detected);
        }

        [Test]
        public void OrthodoxAndSouthpawMapJabToDifferentAnatomicalHands()
        {
            Assert.AreEqual(HandSide.Left, BoxingStanceRules.GetLeadHand(BoxingStance.Orthodox));
            Assert.AreEqual(HandSide.Right, BoxingStanceRules.GetLeadHand(BoxingStance.Southpaw));
        }

        [Test]
        public void SwitchTogglesActiveStance()
        {
            Assert.AreEqual(BoxingStance.Southpaw, BoxingStanceRules.Toggle(BoxingStance.Orthodox));
            Assert.AreEqual(BoxingStance.Orthodox, BoxingStanceRules.Toggle(BoxingStance.Southpaw));
        }

        [Test]
        public void UnconfiguredStanceCannotBeClassified()
        {
            Assert.Throws<System.InvalidOperationException>(
                () => BoxingStanceRules.GetLeadHand(BoxingStance.Unconfigured));
        }

        [Test]
        public void IgnoresLowConfidenceLandmarks()
        {
            var detector = new JabDetector(0.7f, 0.12f, 0.06f);
            int count = 0;
            detector.JabCandidateDetected += () => count++;
            detector.Process(Frame(0.6f, 0.42f, confidence: 0.2f));
            detector.Process(Frame(0.6f, 0.58f, confidence: 0.2f));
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
