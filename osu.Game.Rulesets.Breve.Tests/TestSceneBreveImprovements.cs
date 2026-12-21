using System;
using System.Linq;
using NUnit.Framework;
using osu.Framework.Input;
using osu.Framework.Testing;
using osu.Framework.Utils;
using osu.Game.Beatmaps;
using osu.Game.Rulesets.Breve.Objects;
using osu.Game.Rulesets.Breve.UI;
using osu.Game.Tests.Visual;
using osuTK;
using osuTK.Input;

namespace osu.Game.Rulesets.Breve.Tests
{
    public partial class TestSceneBreveImprovements : PlayerTestScene
    {
        protected override Ruleset CreatePlayerRuleset() => new BreveRuleset();

        protected override IBeatmap CreateBeatmap(RulesetInfo ruleset) => DoublesBeatmap.Create(ruleset);

        [SetUp]
        public void SetUp() => Schedule(() =>
        {
            InputManager.EndTouch(new Touch(TouchSource.Touch1, Vector2.Zero));
        });

        [Test]
        public void TestLaneGuidesShowOnKeyboardAndHideOnTouch()
        {
            AddAssert("lane guides hidden initially", () => laneGuides.State.Value == Framework.Graphics.Containers.Visibility.Hidden);

            AddStep("press a keyboard key", () => InputManager.Key(Key.F));
            AddAssert("lane guides visible after keyboard input", () => laneGuides.State.Value == Framework.Graphics.Containers.Visibility.Visible);

            AddStep("touch screen", () =>
            {
                var touch = new Touch(TouchSource.Touch1, Player.DrawableRuleset.Playfield.ScreenSpaceDrawQuad.Centre);
                InputManager.BeginTouch(touch);
                InputManager.EndTouch(touch);
            });
            AddAssert("lane guides hidden after touch input", () => laneGuides.State.Value == Framework.Graphics.Containers.Visibility.Hidden);
        }

        [Test]
        public void TestHoldSurvivesBriefDropWithinGracePeriod()
        {
            // The double hold in lanes 2 and 6 lasts two beats (1000ms). Briefly dropping lane 2 for 50ms mid-hold should recover.
            AddStep("hold lane 2 with brief mid-hold drop", () =>
            {
                atTime(DoublesBeatmap.HOLD_TIME - 10, () => inputManager.KeyBindingContainer.TriggerPressed(BreveAction.Lane3));
                atTime(DoublesBeatmap.HOLD_TIME + 300, () => inputManager.KeyBindingContainer.TriggerReleased(BreveAction.Lane3));
                atTime(DoublesBeatmap.HOLD_TIME + 350, () => inputManager.KeyBindingContainer.TriggerPressed(BreveAction.Lane3));
                atTime(DoublesBeatmap.HOLD_TIME + 2 * NoteTypesBeatmap.BEAT_LENGTH + 50, () => inputManager.KeyBindingContainer.TriggerReleased(BreveAction.Lane3));
            });

            AddUntilStep("lane 2 hold judged", () => Player.Results.Any(r => r.HitObject is Hold h && h.Lane == 2 && Precision.AlmostEquals(h.StartTime, DoublesBeatmap.HOLD_TIME)));
            AddAssert("lane 2 hold hit", () => Player.Results.Single(r => r.HitObject is Hold h && h.Lane == 2 && Precision.AlmostEquals(h.StartTime, DoublesBeatmap.HOLD_TIME)).IsHit);
        }

        private LaneGuides laneGuides => Player.DrawableRuleset.ChildrenOfType<LaneGuides>().Single();

        private BreveInputManager inputManager => this.ChildrenOfType<BreveInputManager>().Single();

        private void atTime(double time, Action action) => Add(new TimedAction(() => Player.DrawableRuleset.FrameStableClock.CurrentTime >= time, action));
    }
}
