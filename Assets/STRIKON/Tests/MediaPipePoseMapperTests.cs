using NUnit.Framework;
using UnityEngine;

namespace STRIKON.Tests
{
    public class MediaPipePoseMapperTests
    {
        private static MediaPipeLandmarkSample[] CreateLandmarks()
        {
            var landmarks = new MediaPipeLandmarkSample[33];
            for (int i = 0; i < landmarks.Length; i++)
                landmarks[i] = new MediaPipeLandmarkSample(
                    new Vector3(i / 32f, (32 - i) / 32f, 0f), 0.9f, 0.8f);
            return landmarks;
        }

        [Test]
        public void MapsAnatomicalShoulderElbowWristAndHipIndices()
        {
            MediaPipeLandmarkSample[] source = CreateLandmarks();
            Assert.IsTrue(MediaPipePoseMapper.TryMap(1250d, source, out PoseFrame frame));

            Assert.AreEqual(1.25d, frame.TimestampSeconds, 0.000001d);
            Assert.AreEqual(33, frame.Landmarks.Length);

            Assert.AreEqual(source[11].Position.x, frame.Landmarks[(int)BodyLandmark.LeftShoulder].Position.x);
            Assert.AreEqual(source[12].Position.x, frame.Landmarks[(int)BodyLandmark.RightShoulder].Position.x);
            Assert.AreEqual(source[13].Position.x, frame.Landmarks[(int)BodyLandmark.LeftElbow].Position.x);
            Assert.AreEqual(source[14].Position.x, frame.Landmarks[(int)BodyLandmark.RightElbow].Position.x);
            Assert.AreEqual(source[15].Position.x, frame.Landmarks[(int)BodyLandmark.LeftWrist].Position.x);
            Assert.AreEqual(source[16].Position.x, frame.Landmarks[(int)BodyLandmark.RightWrist].Position.x);
            Assert.AreEqual(source[23].Position.x, frame.Landmarks[(int)BodyLandmark.LeftHip].Position.x);
            Assert.AreEqual(source[24].Position.x, frame.Landmarks[(int)BodyLandmark.RightHip].Position.x);
        }

        [Test]
        public void UsesLowestAvailableVisibilityAndPresenceAsConfidence()
        {
            MediaPipeLandmarkSample[] source = CreateLandmarks();
            source[11] = new MediaPipeLandmarkSample(Vector3.zero, 0.6f, 0.9f);
            Assert.IsTrue(MediaPipePoseMapper.TryMap(1000d, source, out PoseFrame frame));
            Assert.AreEqual(0.6f, frame.Landmarks[(int)BodyLandmark.LeftShoulder].Confidence, 0.0001f);
        }

        [Test]
        public void MissingConfidenceProducesZeroConfidence()
        {
            MediaPipeLandmarkSample[] source = CreateLandmarks();
            source[11] = new MediaPipeLandmarkSample(Vector3.zero, 0f, 0f, false, false);
            Assert.IsTrue(MediaPipePoseMapper.TryMap(1000d, source, out PoseFrame frame));
            Assert.AreEqual(0f, frame.Landmarks[(int)BodyLandmark.LeftShoulder].Confidence);
        }

        [Test]
        public void RejectsMissingLandmarksAndInvalidTimestamps()
        {
            Assert.IsFalse(MediaPipePoseMapper.TryMap(1000d, new MediaPipeLandmarkSample[32], out _));
            Assert.IsFalse(MediaPipePoseMapper.TryMap(double.NaN, CreateLandmarks(), out _));
            Assert.IsFalse(MediaPipePoseMapper.TryMap(-1d, CreateLandmarks(), out _));
        }

        [Test]
        public void PreservesAnatomicalCoordinatesWithoutMirroring()
        {
            MediaPipeLandmarkSample[] source = CreateLandmarks();
            Assert.IsTrue(MediaPipePoseMapper.TryMap(1000d, source, out PoseFrame frame));
            Assert.AreEqual(source[11].Position.x, frame.Landmarks[(int)BodyLandmark.LeftShoulder].Position.x);
            Assert.AreEqual(source[12].Position.x, frame.Landmarks[(int)BodyLandmark.RightShoulder].Position.x);
        }
        
        [Test]
        public void RejectsNonFiniteLandmarkCoordinates()
        {
            MediaPipeLandmarkSample[] source = CreateLandmarks();
            source[15] = new MediaPipeLandmarkSample(
                new Vector3(float.NaN, 0.5f, 0f), 0.9f, 0.9f);
            Assert.IsFalse(MediaPipePoseMapper.TryMap(1000d, source, out _));
        }

        [Test]
        public void ClampsConfidenceToNormalizedRange()
        {
            MediaPipeLandmarkSample[] source = CreateLandmarks();
            source[11] = new MediaPipeLandmarkSample(Vector3.zero, 1.5f, 1.2f);
            Assert.IsTrue(MediaPipePoseMapper.TryMap(1000d, source, out PoseFrame frame));
            Assert.AreEqual(1f, frame.Landmarks[(int)BodyLandmark.LeftShoulder].Confidence);
        }
    }
}
