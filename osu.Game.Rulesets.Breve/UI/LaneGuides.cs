using osu.Framework.Allocation;
using osu.Framework.Graphics;
using osu.Framework.Graphics.Colour;
using osu.Framework.Graphics.Containers;
using osu.Framework.Graphics.Shapes;
using osu.Framework.Input.Events;
using osuTK;

namespace osu.Game.Rulesets.Breve.UI
{
    /// <summary>
    /// Subtle vertical lane rails and key-press column highlights shown only when playing with a keyboard or MIDI controller.
    /// Hidden by default and whenever the screen is touched, so touch gameplay stays uncluttered.
    /// </summary>
    /// <remarks>
    /// It's behind the notes, which take the presses they play, so the column highlights follow <see cref="LaneActivity"/>, which sees every lane press.
    /// </remarks>
    public partial class LaneGuides : VisibilityContainer
    {
        private const int centre_lane = BrevePlayfield.LANE_COUNT / 2;

        [Resolved]
        private LaneActivity laneActivity { get; set; } = null!;

        private readonly bool[] lit = new bool[BrevePlayfield.LANE_COUNT];

        // Its visibility only affects how it looks: it always listens for input so it can show on keyboard/MIDI and hide on touch.
        public override bool PropagatePositionalInputSubTree => true;
        public override bool PropagateNonPositionalInputSubTree => true;

        private Container guides = null!;
        private readonly Box[] highlights = new Box[BrevePlayfield.LANE_COUNT];

        public override bool ReceivePositionalInputAt(Vector2 screenSpacePos) => true;

        [BackgroundDependencyLoader]
        private void load()
        {
            RelativeSizeAxes = Axes.Both;

            float top = BrevePlayfield.ScanLineY(1);
            float bottom = BrevePlayfield.ScanLineY(0);
            float height = bottom - top;

            Child = guides = new Container
            {
                RelativeSizeAxes = Axes.Both,
                Alpha = 0,
            };

            for (int lane = 0; lane < BrevePlayfield.LANE_COUNT; lane++)
            {
                float x = BrevePlayfield.LaneX(lane);
                bool isCentre = lane == centre_lane;

                guides.Add(highlights[lane] = new Box
                {
                    Origin = Anchor.TopCentre,
                    Position = new Vector2(x, top),
                    Size = new Vector2(BrevePlayfield.LaneWidth * 0.85f, height),
                    Colour = ColourInfo.GradientVertical(Colour4.White.Opacity(0.25f), Colour4.White.Opacity(0.75f)),
                    Blending = BlendingParameters.Additive,
                    Alpha = 0,
                });

                guides.Add(new Box
                {
                    Origin = Anchor.TopCentre,
                    Position = new Vector2(x, top),
                    Size = new Vector2(isCentre ? 1.5f : 1f, height),
                    Colour = Colour4.White,
                    Alpha = isCentre ? 0.14f : 0.06f,
                });
            }
        }

        protected override bool OnKeyDown(KeyDownEvent e)
        {
            Show();
            return false;
        }

        protected override bool OnMidiDown(MidiDownEvent e)
        {
            Show();
            return false;
        }

        protected override bool OnTouchDown(TouchDownEvent e)
        {
            Hide();
            return false;
        }

        protected override void Update()
        {
            base.Update();

            for (int lane = 0; lane < BrevePlayfield.LANE_COUNT; lane++)
            {
                bool held = laneActivity.IsHeld(lane);

                if (held == lit[lane])
                    continue;

                lit[lane] = held;

                if (held)
                    highlights[lane].FadeTo(0.18f, 40, Easing.OutQuint);
                else
                    highlights[lane].FadeOut(220, Easing.OutQuint);
            }
        }

        /// <summary>
        /// Whether a lane is lit up, as it is while its key is held.
        /// </summary>
        public bool IsLit(int lane) => lit[lane];

        protected override void PopIn() => guides.FadeIn(300, Easing.OutQuint);

        protected override void PopOut() => guides.FadeOut(200);
    }
}
