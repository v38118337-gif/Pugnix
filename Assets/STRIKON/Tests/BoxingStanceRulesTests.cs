using NUnit.Framework;

namespace STRIKON.Tests
{
    public class BoxingStanceRulesTests
    {
        [Test]
        public void OrthodoxUsesLeftLeadAndRightRear()
        {
            Assert.AreEqual(HandSide.Left, BoxingStanceRules.GetLeadHand(BoxingStance.Orthodox));
            Assert.AreEqual(HandSide.Right, BoxingStanceRules.GetRearHand(BoxingStance.Orthodox));
        }

        [Test]
        public void SouthpawUsesRightLeadAndLeftRear()
        {
            Assert.AreEqual(HandSide.Right, BoxingStanceRules.GetLeadHand(BoxingStance.Southpaw));
            Assert.AreEqual(HandSide.Left, BoxingStanceRules.GetRearHand(BoxingStance.Southpaw));
        }

        [Test]
        public void ToggleSwitchesBetweenOrthodoxAndSouthpaw()
        {
            Assert.AreEqual(BoxingStance.Southpaw, BoxingStanceRules.Toggle(BoxingStance.Orthodox));
            Assert.AreEqual(BoxingStance.Orthodox, BoxingStanceRules.Toggle(BoxingStance.Southpaw));
        }

        [Test]
        public void UnconfiguredStanceCannotBeClassifiedAsLeadHand()
        {
            Assert.Throws<System.InvalidOperationException>(
                () => BoxingStanceRules.GetLeadHand(BoxingStance.Unconfigured));
        }
    }
}
