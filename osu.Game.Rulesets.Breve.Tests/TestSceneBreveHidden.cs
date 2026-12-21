using System.Linq;
using NUnit.Framework;
using osu.Framework.Utils;
using osu.Game.Beatmaps;
using osu.Game.Rulesets.Breve.Mods;
using osu.Game.Rulesets.Breve.Objects.Drawables;
using osu.Game.Rulesets.Mods;
using osu.Game.Tests.Visual;

namespace osu.Game.Rulesets.Breve.Tests
{
    /// <summary>
    /// Autoplay with Hidden, on a hold four beats long (see <see cref="NoteTypesBeatmap"/>), which goes on into the next sweep.
    /// </summary>
    public partial class TestSceneBreveHidden : PlayerTestScene
    {
        protected override Ruleset CreatePlayerRuleset() => new BreveRuleset();

        protected override IBeatmap CreateBeatmap(RulesetInfo ruleset) => NoteTypesBeatmap.Create(ruleset);

        protected override bool Autoplay => true;

        [Test]
        public void TestHoldStaysVisibleWhileItsHeld()
        {
            AddStep("load with hidden", () => LoadPlayer(new Mod[] { new BreveModHidden() }));
            AddUntilStep("late in the hold", () => Player.DrawableRuleset.FrameStableClock.CurrentTime >= NoteTypesBeatmap.SLIDER_TIME + 3 * NoteTypesBeatmap.BEAT_LENGTH);
            AddAssert("hold still shown", () => hold.Alpha, () => Is.GreaterThan(0));
            AddAssert("its head faded out", () => hold.HeadAlpha, () => Is.EqualTo(0));
        }

        private DrawableHold hold => Player.DrawableRuleset.Playfield.AllHitObjects.OfType<DrawableHold>().Single(h => Precision.AlmostEquals(h.HitObject.StartTime, NoteTypesBeatmap.SLIDER_TIME));
    }
}
