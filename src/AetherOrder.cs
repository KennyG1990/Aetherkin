namespace Aetherkin
{
    /// <summary>
    /// How the last order of Kin &amp; Craft went. It goes back with the record of the creature, so that the simulation settles an
    /// order by what happened and not by the clock. Orders without a number, and those it gives itself, are not reported.
    /// </summary>
    public sealed class AetherOrder
    {
        public const string Going = "going", There = "there", Done = "done", Refused = "refused", Broken = "broken";

        /// <summary>The number that came with it. 0 when there was none. It is not saved.</summary>
        public long Number { get; private set; }
        public string State { get; private set; } = "";
        bool setOut;

        bool Open => Number != 0 && State is Going or There;

        public void Takes(long number) { Number = number; State = number == 0 ? "" : Going; setOut = false; }

        /// <summary>It is under way, or has arrived. Once it was there it does not count as going again.</summary>
        public void Carries(bool arrived) { if (!Open) return; setOut = true; if (arrived) State = There; }

        /// <summary>It has what it came for.</summary>
        public void Finishes() { if (Open) State = Done; }

        /// <summary>Its owner, a rider or another wish came between.</summary>
        public void Breaks() { if (Open) State = setOut ? Broken : Refused; }

        /// <summary>The time of the order is over, or it has taken up something else by itself.</summary>
        public void TimeIsUp() { if (Open) State = State == There ? Done : Broken; }
    }
}
