namespace STRIKON
{
    public enum BoxingStance
    {
        Unconfigured,
        Orthodox,
        Southpaw
    }

    public enum HandSide
    {
        Left,
        Right
    }

    /// <summary>
    /// Maps anatomical hands to boxing roles for the currently active stance.
    /// Camera mirroring must never change anatomical landmark identity.
    /// </summary>
    public static class BoxingStanceRules
    {
        public static HandSide GetLeadHand(BoxingStance stance)
        {
            switch (stance)
            {
                case BoxingStance.Orthodox: return HandSide.Left;
                case BoxingStance.Southpaw: return HandSide.Right;
                default: throw new System.InvalidOperationException(
                    "A boxing stance must be selected before classifying the lead hand.");
            }
        }

        public static HandSide GetRearHand(BoxingStance stance)
        {
            return GetLeadHand(stance) == HandSide.Left ? HandSide.Right : HandSide.Left;
        }

        public static BoxingStance Toggle(BoxingStance stance)
        {
            switch (stance)
            {
                case BoxingStance.Orthodox: return BoxingStance.Southpaw;
                case BoxingStance.Southpaw: return BoxingStance.Orthodox;
                default: return BoxingStance.Unconfigured;
            }
        }
    }
}
