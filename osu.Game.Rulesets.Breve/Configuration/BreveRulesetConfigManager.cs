using osu.Game.Configuration;
using osu.Game.Rulesets.Configuration;

namespace osu.Game.Rulesets.Breve.Configuration
{
    public class BreveRulesetConfigManager : RulesetConfigManager<BreveRulesetSetting>
    {
        public BreveRulesetConfigManager(SettingsStore? settings, RulesetInfo ruleset, int? variant = null)
            : base(settings, ruleset, variant)
        {
        }

        protected override void InitialiseDefaults()
        {
            base.InitialiseDefaults();

            SetDefault(BreveRulesetSetting.ShowBorderLines, true);
        }
    }

    public enum BreveRulesetSetting
    {
        ShowBorderLines,
    }
}
