using osu.Framework.Graphics;
using osu.Framework.Localisation;
using osu.Game.Rulesets.Breve.Objects;
using osu.Game.Rulesets.Breve.Objects.Drawables;
using osu.Game.Rulesets.Mods;
using osu.Game.Rulesets.Objects.Drawables;

namespace osu.Game.Rulesets.Breve.Mods
{
    /// <summary>
    /// Fades notes out as the scan line approaches them, so they have to be read ahead.
    /// </summary>
    public class BreveModHidden : ModHidden
    {
        private const double fade_out_start_proportion = 0.45;
        private const double fade_out_duration_proportion = 0.35;

        public override LocalisableString Description => "Notes fade out as the scan line approaches.";

        protected override void ApplyIncreasedVisibilityState(DrawableHitObject hitObject, ArmedState state)
        {
        }

        protected override void ApplyNormalVisibilityState(DrawableHitObject hitObject, ArmedState state)
        {
            if (hitObject is not DrawableBreveHitObject breveObject)
                return;

            BreveHitObject note = breveObject.HitObject;
            double fadeStart = note.StartTime - note.TimePreempt * fade_out_start_proportion;
            double fadeDuration = note.TimePreempt * fade_out_duration_proportion;

            // A hold's head fades like any note, but the rest of it stays: it can go on into later sweeps, which only show up once the head has passed.
            if (breveObject is DrawableHold hold)
            {
                hold.FadeOutHead(fadeStart, fadeDuration);
                return;
            }

            using (breveObject.BeginAbsoluteSequence(fadeStart))
                breveObject.FadeOut(fadeDuration);
        }
    }
}
