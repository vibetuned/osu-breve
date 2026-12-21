using osu.Framework.Allocation;
using osu.Framework.Bindables;
using osu.Framework.Extensions;
using osu.Framework.Graphics;
using osu.Framework.Graphics.Containers;
using osu.Framework.Graphics.Shapes;
using osu.Game.Graphics;
using osu.Game.Graphics.Sprites;
using osu.Game.Rulesets.Breve.Beatmaps;
using osu.Game.Rulesets.Breve.Configuration;
using osu.Game.Rulesets.Breve.Objects;
using osu.Game.Rulesets.Breve.Objects.Drawables;
using osu.Game.Rulesets.Judgements;
using osu.Game.Rulesets.Objects;
using osu.Game.Rulesets.Objects.Drawables;
using osu.Game.Rulesets.Objects.Types;
using osu.Game.Rulesets.Scoring;
using osu.Game.Rulesets.UI;
using osuTK;

namespace osu.Game.Rulesets.Breve.UI
{
    public partial class BrevePlayfield : Playfield
    {
        /// <summary>
        /// The size of the playfield, in the units hit object positions are given in.
        /// It matches osu!'s, so that x positions carry over from converted beatmaps unchanged.
        /// </summary>
        public static readonly Vector2 BASE_SIZE = new Vector2(512, 384);

        /// <summary>
        /// How far from the top and bottom edges the scan line turns around.
        /// </summary>
        public const float VERTICAL_MARGIN = 32;

        /// <summary>
        /// How far from the left and right edges the outermost lanes are: the radius of a tap at circle size 5,
        /// so that the outer lanes' notes stay on the playfield, or only just leave it at lower circle sizes.
        /// </summary>
        public const float HORIZONTAL_MARGIN = 32;

        /// <summary>
        /// The number of lanes notes are placed in. It is odd, so that there is a centre lane.
        /// </summary>
        public const int LANE_COUNT = 9;

        private PageTiming pageTiming;

        // Mods are applied once the playfield has loaded, so Sweep Speed changes the pages of the border lines and scan line after load.
        // The border lines where the scan line turns around show unless they're turned off in the ruleset's settings.
        private readonly BorderLines borderLines;
        private readonly ScanLine scanLine;
        private Container effects = null!;
        private Container judgements = null!;
        private Bindable<bool>? showBorderLinesConfig;

        [Resolved]
        private OsuColour colours { get; set; } = null!;

        [Cached]
        private readonly LaneActivity laneActivity = new LaneActivity();

        public PageTiming PageTiming
        {
            get => pageTiming;
            set
            {
                pageTiming = value;
                borderLines.PageTiming = value;
                scanLine.PageTiming = value;
            }
        }

        public BrevePlayfield(PageTiming pageTiming)
        {
            this.pageTiming = pageTiming;

            borderLines = new BorderLines(pageTiming);
            scanLine = new ScanLine(pageTiming);
        }

        [BackgroundDependencyLoader(true)]
        private void load(BreveRulesetConfigManager? config)
        {
            if (config != null)
            {
                showBorderLinesConfig = config.GetBindable<bool>(BreveRulesetSetting.ShowBorderLines);
                showBorderLinesConfig.BindValueChanged(_ => updateBorderLinesVisibility(), true);
            }
            else
                updateBorderLinesVisibility();

            var laneGuides = new LaneGuides();

            AddRangeInternal(new Drawable[]
            {
                laneGuides,
                borderLines,
                scanLine,
                effects = new Container { RelativeSizeAxes = Axes.Both },
                HitObjectContainer,
                judgements = new Container { RelativeSizeAxes = Axes.Both },
                // In front of the notes, so that it sees every lane press before they do.
                laneActivity,
                new TouchLaneMapper(laneGuides.Hide),
            });

            RegisterPool<Tap, DrawableTap>(20, 100);
            RegisterPool<Hold, DrawableHold>(10, 50);
            RegisterPool<DragNode, DrawableDragNode>(50, 300);
            RegisterPool<Flick, DrawableFlick>(10, 50);
        }

        protected override void LoadComplete()
        {
            base.LoadComplete();

            NewResult += onNewResult;
        }

        private void updateBorderLinesVisibility()
        {
            borderLines.Alpha = (showBorderLinesConfig?.Value ?? true) ? 1 : 0;
        }

        private void onNewResult(DrawableHitObject judgedObject, JudgementResult result)
        {
            if (judgedObject is not DrawableBreveHitObject breveObject)
                return;

            Colour4 colour = burstColourFor(result.Type);
            bool isDrag = breveObject is DrawableDragNode;
            float size = breveObject.HitObject.Diameter * (isDrag ? 0.85f : 1f);

            // Holds are judged as they're let go of, or as they end, so the burst is where the scan line is on them, not at their head.
            Vector2 position = breveObject is DrawableHold hold ? hold.ScanPositionAt(Time.Current) : breveObject.HitObject.Position;

            var ring = new CircularContainer
            {
                Origin = Anchor.Centre,
                Position = position,
                Size = new Vector2(size),
                Masking = true,
                BorderThickness = isDrag ? 3 : 4,
                BorderColour = colour,
                Blending = BlendingParameters.Additive,
                Child = new Box
                {
                    RelativeSizeAxes = Axes.Both,
                    Alpha = 0,
                    AlwaysPresent = true,
                },
            };

            effects.Add(ring);
            ring.ScaleTo(result.IsHit ? (isDrag ? 1.5f : 1.75f) : 0.7f, 260, Easing.OutQuint)
                .FadeOut(260, Easing.OutQuad)
                .Expire();

            if (isDrag)
                return;

            var text = new OsuSpriteText
            {
                Origin = Anchor.Centre,
                Position = position - new Vector2(0, breveObject.HitObject.Diameter * 0.45f),
                Text = result.Type == HitResult.Meh ? "Bad" : result.Type.GetLocalisableDescription(),
                Font = OsuFont.Default.With(size: 16, weight: FontWeight.Bold),
                Colour = colours.ForHitResult(result.Type),
            };

            judgements.Add(text);
            text.MoveToOffset(new Vector2(0, -14), 450, Easing.OutQuint).FadeOut(450).Expire();
        }

        private Colour4 burstColourFor(HitResult result) => result switch
        {
            HitResult.Perfect => Colour4.FromHex("fff2a6"),
            HitResult.Good => Colour4.FromHex("66ccff"),
            HitResult.Meh => Colour4.FromHex("ffaa44"),
            _ => colours.ForHitResult(result),
        };

        /// <summary>
        /// Converts a scan line position, from 0 at the bottom of its sweep to 1 at the top, into a y coordinate on the playfield.
        /// </summary>
        public static float ScanLineY(double position) => (float)(BASE_SIZE.Y - VERTICAL_MARGIN - position * (BASE_SIZE.Y - 2 * VERTICAL_MARGIN));

        /// <summary>
        /// The distance between the centres of neighbouring lanes. Lanes are spread evenly between the horizontal margins.
        /// </summary>
        public static float LaneWidth => (BASE_SIZE.X - 2 * HORIZONTAL_MARGIN) / (LANE_COUNT - 1);

        /// <summary>
        /// Retrieves the x coordinate of a lane's centre, counting lanes from the left.
        /// </summary>
        public static float LaneX(int lane) => HORIZONTAL_MARGIN + lane * LaneWidth;

        protected override HitObjectLifetimeEntry CreateLifetimeEntry(HitObject hitObject) => new BreveHitObjectLifetimeEntry(hitObject);

        private class BreveHitObjectLifetimeEntry : HitObjectLifetimeEntry
        {
            public BreveHitObjectLifetimeEntry(HitObject hitObject)
                : base(hitObject)
            {
                // Prevent past objects in idle states from remaining alive, as their end times are skipped in non-frame-stable contexts.
                LifetimeEnd = HitObject.GetEndTime() + HitObject.HitWindows.WindowFor(HitResult.Miss);
            }

            protected override double InitialLifetimeOffset => ((BreveHitObject)HitObject).TimePreempt;
        }
    }
}
