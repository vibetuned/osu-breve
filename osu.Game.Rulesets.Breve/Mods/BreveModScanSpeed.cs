using osu.Framework.Bindables;
using osu.Framework.Localisation;
using osu.Game.Beatmaps;
using osu.Game.Configuration;
using osu.Game.Rulesets.Breve.Beatmaps;
using osu.Game.Rulesets.Breve.Objects;
using osu.Game.Rulesets.Breve.UI;
using osu.Game.Rulesets.Mods;
using osu.Game.Rulesets.UI;

namespace osu.Game.Rulesets.Breve.Mods
{
    /// <summary>
    /// Changes the target duration of each scan-line sweep, making sweeps faster or slower while staying locked to the music's meter.
    /// </summary>
    public class BreveModScanSpeed : Mod, IApplicableToBeatmapConverter, IApplicableToDrawableRuleset<BreveHitObject>
    {
        public override string Name => "Sweep Speed";

        public override string Acronym => "SP";

        public override LocalisableString Description => "Adjust how long each scan-line sweep targets.";

        public override ModType Type => ModType.Conversion;

        [SettingSource("Target sweep duration (ms)", "Shorter sweeps move the scan line faster across the playfield.")]
        public BindableDouble TargetPageDuration { get; } = new BindableDouble(PageTiming.TARGET_PAGE_DURATION)
        {
            MinValue = 1000,
            MaxValue = 2400,
            Precision = 100,
        };

        public void ApplyToBeatmapConverter(IBeatmapConverter beatmapConverter)
            => ((BreveBeatmapConverter)beatmapConverter).TargetPageDuration = TargetPageDuration.Value;

        public void ApplyToDrawableRuleset(DrawableRuleset<BreveHitObject> drawableRuleset)
            => ((DrawableBreveRuleset)drawableRuleset).TargetPageDuration = TargetPageDuration.Value;
    }
}
