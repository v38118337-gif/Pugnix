using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

namespace STRIKON.Tests
{
    public class PunchRecognitionPipelineTests
    {
        private static PoseFrame Frame(double time, float leftAngle, float rightAngle)
        {
            float leftRadians = leftAngle * Mathf.Deg2Rad;
            float rightRadians = rightAngle * Mathf.Deg2Rad;
            var landmarks = new Landmark[8];

            landmarks[(int)BodyLandmark.LeftShoulder] = new Landmark(new Vector2(0f, 0f), 0.95f);
            landmarks[(int)BodyLandmark.LeftElbow] = new Landmark(new Vector2(0.5f, 0f), 0.95f);
            landmarks[(int)BodyLandmark.LeftWrist] = new Landmark(
                new Vector2(0.5f + Mathf.Cos(Mathf.PI - leftRadians) * 0.5f,
                            Mathf.Sin(Mathf.PI - leftRadians) * 0.5f), 0.95f);

            landmarks[(int)BodyLandmark.RightShoulder] = new Landmark(new Vector2(1f, 0f), 0.95f);
            landmarks[(int)BodyLandmark.RightElbow] = new Landmark(new Vector2(1f, 0.5f), 0.95f);
            landmarks[(int)BodyLandmark.RightWrist] = new Landmark(
                new Vector2(1f + Mathf.Sin(rightRadians) * 0.5f,
                            0.5f - Mathf.Cos(rightRadians) * 0.5f), 0.95f);
            return new PoseFrame(time, landmarks);
        }

        [Test]
        public void OrthodoxMapsLeftJabRightCrossAndDetectsJabCross()
        {
            var pipeline = new PunchRecognitionPipeline(BoxingStance.Orthodox);
            var punches = new List<PunchType>();
            var hands = new List<HandSide>();
            var combinations = new List<PunchCombination>();
            pipeline.PunchCandidateDetected += (type, hand, _) => { punches.Add(type); hands.Add(hand); };
            pipeline.CombinationCandidateDetected += (combo, _) => combinations.Add(combo);

            pipeline.Process(Frame(0.00, 90f, 90f));
            pipeline.Process(Frame(0.10, 165f, 90f));
            pipeline.Process(Frame(0.25, 110f, 90f));
            pipeline.Process(Frame(0.45, 110f, 165f));
            pipeline.Process(Frame(0.60, 110f, 110f));

            CollectionAssert.AreEqual(new[] { PunchType.Jab, PunchType.Cross }, punches);
            CollectionAssert.AreEqual(new[] { HandSide.Left, HandSide.Right }, hands);
            CollectionAssert.AreEqual(new[] { PunchCombination.JabCross }, combinations);
        }

        [Test]
        public void SouthpawMapsRightJabAndLeftCross()
        {
            var pipeline = new PunchRecognitionPipeline(BoxingStance.Southpaw);
            var punches = new List<PunchType>();
            var hands = new List<HandSide>();
            pipeline.PunchCandidateDetected += (type, hand, _) => { punches.Add(type); hands.Add(hand); };

            pipeline.Process(Frame(0.00, 90f, 90f));
            pipeline.Process(Frame(0.10, 90f, 165f));
            pipeline.Process(Frame(0.25, 90f, 110f));
            pipeline.Process(Frame(0.45, 165f, 110f));
            pipeline.Process(Frame(0.60, 110f, 110f));

            CollectionAssert.AreEqual(new[] { PunchType.Jab, PunchType.Cross }, punches);
            CollectionAssert.AreEqual(new[] { HandSide.Right, HandSide.Left }, hands);
        }

        [Test]
        public void DoesNotCombineCandidatesOutsideTimeWindow()
        {
            var pipeline = new PunchRecognitionPipeline(BoxingStance.Orthodox);
            int combinations = 0;
            pipeline.CombinationCandidateDetected += (_, __) => combinations++;

            pipeline.Process(Frame(0.00, 90f, 90f));
            pipeline.Process(Frame(0.10, 165f, 90f));
            pipeline.Process(Frame(0.25, 110f, 90f));
            pipeline.Process(Frame(2.00, 110f, 165f));
            pipeline.Process(Frame(2.15, 110f, 110f));

            Assert.AreEqual(0, combinations);
        }

        [Test]
        public void RecognizesCrossJabInReverseOrder()
        {
            var pipeline = new PunchRecognitionPipeline(BoxingStance.Orthodox);
            var combinations = new List<PunchCombination>();
            pipeline.CombinationCandidateDetected += (combo, _) => combinations.Add(combo);

            pipeline.Process(Frame(0.00, 90f, 90f));
            pipeline.Process(Frame(0.10, 90f, 165f));
            pipeline.Process(Frame(0.25, 90f, 110f));
            pipeline.Process(Frame(0.45, 165f, 110f));
            pipeline.Process(Frame(0.60, 110f, 110f));

            CollectionAssert.AreEqual(new[] { PunchCombination.CrossJab }, combinations);
        }
    }
}