using System;
using System.Linq;
using NUnit.Framework;
using osu.Framework.Testing;
using osu.Framework.Utils;
using osu.Game.Beatmaps;
using osu.Game.Rulesets.Breve.Objects;
using osu.Game.Rulesets.Breve.UI;
using osu.Game.Rulesets.Judgements;
using osu.Game.Tests.Visual;

namespace osu.Game.Rulesets.Breve.Tests
{
    /// <summary>
    /// Play the double hold in lanes 2 and 6 (see <see cref="DoublesBeatmap"/>), two beats long, with the key of lane 2 alone.
    /// </summary>
    public partial class TestSceneBreveHoldInput : PlayerTestScene
    {
        private const double hold_end_time = DoublesBeatmap.HOLD_TIME + 2 * NoteTypesBeatmap.BEAT_LENGTH;

        protected override Ruleset CreatePlayerRuleset() => new BreveRuleset();

        protected override IBeatmap CreateBeatmap(RulesetInfo ruleset) => DoublesBeatmap.Create(ruleset);

        [Test]
        public void TestHoldLetGoOfWellBeforeItsEndIsMissed()
        {
            AddStep("let go 230ms before the end, and don't hold again", () =>
            {
                atTime(DoublesBeatmap.HOLD_TIME - 10, () => inputManager.KeyBindingContainer.TriggerPressed(BreveAction.Lane3));
                atTime(hold_end_time - 230, () => inputManager.KeyBindingContainer.TriggerReleased(BreveAction.Lane3));
            });

            AddUntilStep("judged", () => holdResult != null);
            AddAssert("missed", () => holdResult!.IsHit, () => Is.False);
        }

        [Test]
        public void TestLaneLightsWhenItsPressPlaysANote()
        {
            AddStep("start the hold", () => atTime(DoublesBeatmap.HOLD_TIME - 10, () => inputManager.KeyBindingContainer.TriggerPressed(BreveAction.Lane3)));
            AddUntilStep("holding", () => Player.DrawableRuleset.FrameStableClock.CurrentTime >= DoublesBeatmap.HOLD_TIME + 100);
            AddAssert("lane 2 lit", () => laneGuides.IsLit(2));

            AddStep("let go", () => inputManager.KeyBindingContainer.TriggerReleased(BreveAction.Lane3));
            AddUntilStep("lane 2 no longer lit", () => !laneGuides.IsLit(2));
        }

        /// <summary>
        /// A hold started, then seeking back to before it, as in a replay: it hasn't been started any more, and can be played again.
        /// </summary>
        [Test]
        public void TestHoldCanBePlayedAgainAfterSeekingBackBeforeItsPress()
        {
            AddStep("start the hold", () => atTime(DoublesBeatmap.HOLD_TIME - 10, () => inputManager.KeyBindingContainer.TriggerPressed(BreveAction.Lane3)));
            AddUntilStep("holding", () => Player.DrawableRuleset.FrameStableClock.CurrentTime >= DoublesBeatmap.HOLD_TIME + 200);

            AddStep("let go and seek back before it", () =>
            {
                inputManager.KeyBindingContainer.TriggerReleased(BreveAction.Lane3);
                Player.Seek(DoublesBeatmap.HOLD_TIME - 400);
            });
            AddUntilStep("back before it", () => Player.DrawableRuleset.FrameStableClock.CurrentTime < DoublesBeatmap.HOLD_TIME - 100);

            AddStep("play it again", () =>
            {
                atTime(DoublesBeatmap.HOLD_TIME - 10, () => inputManager.KeyBindingContainer.TriggerPressed(BreveAction.Lane3));
                atTime(hold_end_time + 20, () => inputManager.KeyBindingContainer.TriggerReleased(BreveAction.Lane3));
            });

            AddUntilStep("judged", () => holdResult != null);
            AddAssert("hit", () => holdResult!.IsHit);
        }

        private JudgementResult? holdResult => Player.Results.SingleOrDefault(r => r.HitObject is Hold h && h.Lane == 2 && Precision.AlmostEquals(h.StartTime, DoublesBeatmap.HOLD_TIME));

        private LaneGuides laneGuides => Player.DrawableRuleset.ChildrenOfType<LaneGuides>().Single();

        private BreveInputManager inputManager => this.ChildrenOfType<BreveInputManager>().Single();

        // Presses left from a test that ended before they came mustn't play into the next.
        public override void SetUpSteps()
        {
            AddStep("forget earlier presses", () => this.ChildrenOfType<TimedAction>().ToList().ForEach(a => a.Expire()));
            base.SetUpSteps();
        }

        private void atTime(double time, Action action) => Add(new TimedAction(() => Player?.DrawableRuleset?.FrameStableClock.CurrentTime >= time, action));
    }
}
