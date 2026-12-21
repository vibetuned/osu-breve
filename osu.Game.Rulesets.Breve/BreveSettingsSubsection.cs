using osu.Framework.Allocation;
using osu.Framework.Graphics;
using osu.Game.Graphics.UserInterfaceV2;
using osu.Game.Overlays.Settings;
using osu.Game.Rulesets.Breve.Configuration;

namespace osu.Game.Rulesets.Breve
{
    public partial class BreveSettingsSubsection : RulesetSettingsSubsection
    {
        public BreveSettingsSubsection(BreveRuleset ruleset)
            : base(ruleset)
        {
        }

        [BackgroundDependencyLoader]
        private void load()
        {
            var config = (BreveRulesetConfigManager)Config;

            Children = new Drawable[]
            {
                new SettingsItemV2(new FormCheckBox
                {
                    Caption = "Show border lines",
                    HintText = "Show drifting dotted lines where the scan line turns around.",
                    Current = config.GetBindable<bool>(BreveRulesetSetting.ShowBorderLines),
                }),
            };
        }
    }
}
