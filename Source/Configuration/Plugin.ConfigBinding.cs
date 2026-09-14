using BepInEx.Configuration;
using UnityEngine;

namespace Dizzlow.ImpactCue
{
    public sealed partial class Plugin
    {
        private void BindConfiguration()
        {
            // 01. General
            ImpactCueEnabled = Config.Bind("01. General", "ImpactCue Enabled", true,
                new ConfigDescription("Master switch for ImpactCue HUD rendering.", null, Ui(1000)));
            HudPositionEditMode = Config.Bind("01. General", "HUD Position Edit Mode", false,
                new ConfigDescription(
                    "Enable, close F12, then drag Kill Feed / Hit Marker / Floating Damage directly on screen. Disable to lock and save the positions.",
                    null,
                    new ConfigurationManagerAttributes
                    {
                        CustomDrawer = DrawHudPositionEditButton,
                        Order = 990
                    }));
            GlobalHudScale = Config.Bind("01. General", "HUD Scale", 1.00f,
                new ConfigDescription("Global size multiplier applied to all ImpactCue HUD elements.",
                    new AcceptableValueRange<float>(0.60f, 1.60f), Ui(980)));
            GlobalHudOpacity = Config.Bind("01. General", "HUD Opacity", 1.00f,
                new ConfigDescription("Global opacity applied to all ImpactCue HUD elements.",
                    new AcceptableValueRange<float>(0.20f, 1.00f), Ui(970)));

            // 02. Hit Marker
            EnableHitMarker = Config.Bind("02. Hit Marker", "Hit Marker Enabled", true,
                new ConfigDescription("Show the hit marker when your attack damages another player/bot.", null, Ui(900)));
            ShowHitMarkerWhileAiming = Config.Bind("02. Hit Marker", "Show Hit Marker While Scoped", true,
                new ConfigDescription("Disable to hide only the hit marker while aiming/scoped. Floating damage remains independent.", null, Ui(890)));
            HitMarkerStyle = Config.Bind("02. Hit Marker", "Style", MarkerStyleMode.ClassicX,
                new ConfigDescription("Procedural ImpactCue marker style. No external UI assets are used.", null, Ui(880)));
            HitMarkerColor = Config.Bind("02. Hit Marker", "Color", Color.white,
                new ConfigDescription("Normal hit marker color.", null, Ui(870)));
            MarkerScale = Config.Bind("02. Hit Marker", "Size", 0.88f,
                new ConfigDescription("Hit marker size multiplier.", new AcceptableValueRange<float>(0.50f, 2.00f), Ui(860)));
            HitDuration = Config.Bind("02. Hit Marker", "Duration", 0.24f,
                new ConfigDescription("Hit marker lifetime in seconds.", new AcceptableValueRange<float>(0.08f, 1.00f), Ui(850)));
            MarkerThickness = Config.Bind("02. Hit Marker", "Thickness", 1.75f,
                new ConfigDescription("Base marker line thickness at 1080p.", new AcceptableValueRange<float>(0.80f, 4.00f), Ui(840)));
            MarkerGap = Config.Bind("02. Hit Marker", "Gap", 17.0f,
                new ConfigDescription("Final gap between the marker and screen center at 1080p.", new AcceptableValueRange<float>(6.0f, 36.0f), Ui(830)));
            UseKillMarkerColor = Config.Bind("02. Hit Marker", "Use Kill Color", false,
                new ConfigDescription("Use a separate color when the registered hit is lethal.", null, Ui(820)));
            KillMarkerColor = Config.Bind("02. Hit Marker", "Kill Color", Color.white,
                new ConfigDescription("Color used for lethal-hit markers when Use Kill Color is enabled.", null, Ui(810)));
            UseHeadshotMarkerColor = Config.Bind("02. Hit Marker", "Use Headshot Color", false,
                new ConfigDescription("Use a separate color for head hits.", null, Ui(800)));
            HeadshotHitMarkerColor = Config.Bind("02. Hit Marker", "Headshot Color", Color.white,
                new ConfigDescription("Color used for head-hit markers when Use Headshot Color is enabled.", null, Ui(790)));

            // 03. Floating Damage
            ShowDamageNumber = Config.Bind("03. Floating Damage", "Floating Damage Enabled", true,
                new ConfigDescription("Show floating damage numbers independently from the hit marker.", null, Ui(700)));
            DamageColor = Config.Bind("03. Floating Damage", "Color", Color.white,
                new ConfigDescription("Normal floating damage color.", null, Ui(690)));
            HeadshotDamageColor = Config.Bind("03. Floating Damage", "Headshot Color", Color.white,
                new ConfigDescription("Floating damage color for head hits. Default remains white.", null, Ui(680)));
            DamageScale = Config.Bind("03. Floating Damage", "Font Size", 0.92f,
                new ConfigDescription("Floating damage text size multiplier.", new AcceptableValueRange<float>(0.55f, 1.80f), Ui(670)));
            DamageFloatDuration = Config.Bind("03. Floating Damage", "Duration", 0.68f,
                new ConfigDescription("Floating damage lifetime in seconds.", new AcceptableValueRange<float>(0.25f, 1.50f), Ui(660)));
            DamageFloatRise = Config.Bind("03. Floating Damage", "Float Distance", 42f,
                new ConfigDescription("How far damage numbers rise in screen pixels at 1080p.", new AcceptableValueRange<float>(10f, 100f), Ui(650)));
            DamageFadeOut = Config.Bind("03. Floating Damage", "Fade Out", true,
                new ConfigDescription("Fade damage numbers near the end of their lifetime.", null, Ui(640)));
            DamageShowDecimal = Config.Bind("03. Floating Damage", "Show Decimal", false,
                new ConfigDescription("Show one decimal place instead of rounded whole damage.", null, Ui(630)));
            CombineRapidHits = Config.Bind("03. Floating Damage", "Combine Rapid Hits", false,
                new ConfigDescription("Combine rapid hits on the same target into one floating number.", null, Ui(620)));
            DamageMergeWindow = Config.Bind("03. Floating Damage", "Combine Window", 0.15f,
                new ConfigDescription("Maximum time between hits that may be combined.", new AcceptableValueRange<float>(0.05f, 0.50f), Ui(610)));
            PreventDamageOverlap = Config.Bind("03. Floating Damage", "Prevent Overlap", true,
                new ConfigDescription("Prevent active floating-damage labels from covering each other.", null, Ui(600)));
            DamageSpreadMode = Config.Bind("03. Floating Damage", "Damage Spread Pattern", DamageSpreadPattern.Smart,
                new ConfigDescription("Overlap layout: Smart finds nearby open slots, Alternating fans left/right, Vertical stacks upward, None disables collision repositioning.", null, Ui(590)));
            DamageMinimumSeparation = Config.Bind("03. Floating Damage", "Minimum Damage Separation", 18f,
                new ConfigDescription("Minimum extra spacing used by floating-damage collision avoidance at 1080p.", new AcceptableValueRange<float>(0f, 40f), Ui(580)));
            DamageMaximumOffset = Config.Bind("03. Floating Damage", "Maximum Damage Offset", 80f,
                new ConfigDescription("Maximum distance a collision-resolved damage label may move from its intended position at 1080p.", new AcceptableValueRange<float>(20f, 180f), Ui(570)));

            // 04. Kill Feed
            EnableKillFeed = Config.Bind("04. Kill Feed", "Kill Feed Enabled", true,
                new ConfigDescription("Show the frameless ImpactCue kill feed.", null, Ui(600)));
            OwnKillsOnly = Config.Bind("04. Kill Feed", "Own Kills Only", true,
                new ConfigDescription("Only show your kills. Disable to include observed kill events.", null, Ui(590)));
            FeedScale = Config.Bind("04. Kill Feed", "Font / UI Size", 0.82f,
                new ConfigDescription("Kill feed size multiplier.", new AcceptableValueRange<float>(0.55f, 1.50f), Ui(580)));
            FeedDuration = Config.Bind("04. Kill Feed", "Display Duration", 4.5f,
                new ConfigDescription("Seconds each entry remains visible.", new AcceptableValueRange<float>(1.0f, 15.0f), Ui(570)));
            MaxFeedEntries = Config.Bind("04. Kill Feed", "Max Entries", 6,
                new ConfigDescription("Maximum visible kill feed entries.", new AcceptableValueRange<int>(1, 10), Ui(560)));
            FeedFadeDuration = Config.Bind("04. Kill Feed", "Fade Duration", 0.50f,
                new ConfigDescription("Fade-out duration in seconds.", new AcceptableValueRange<float>(0.10f, 1.50f), Ui(550)));
            KillerNameColor = Config.Bind("04. Kill Feed", "Killer Name Color", Color.white,
                new ConfigDescription("Killer-name color.", null, Ui(540)));
            VictimNameColor = Config.Bind("04. Kill Feed", "Victim Name Color", new Color(1.00f, 0.23f, 0.23f, 1f),
                new ConfigDescription("Victim-name color. Default is red.", null, Ui(530)));
            DistanceColor = Config.Bind("04. Kill Feed", "Distance Color", new Color(0.49f, 0.94f, 0.42f, 1f),
                new ConfigDescription("Kill-distance color.", null, Ui(520)));
            WeaponNameColor = Config.Bind("04. Kill Feed", "Weapon Name Color", Color.white,
                new ConfigDescription("Color of the localized EFT/SPT weapon ShortName; unresolved values fall back to a broad weapon category.", null, Ui(510)));
            HeadshotColor = Config.Bind("04. Kill Feed", "Headshot Marker Color", new Color(1.00f, 0.20f, 0.18f, 1f),
                new ConfigDescription("Headshot-only kill feed marker color.", null, Ui(500)));

            // 05. Kill Feed Layout
            FeedAnchorPreset = Config.Bind("05. Kill Feed Layout", "Kill Feed Anchor", KillFeedAnchorPreset.TopCenter,
                new ConfigDescription("Screen anchor for the kill feed. Custom uses the advanced Custom Kill Feed X/Y values.", null, Ui(500)));
            FeedOffsetX = Config.Bind("05. Kill Feed Layout", "Kill Feed Offset X", 0f,
                new ConfigDescription("Horizontal pixel offset from the selected anchor at 1080p.", new AcceptableValueRange<float>(-1000f, 1000f), Ui(490)));
            FeedOffsetY = Config.Bind("05. Kill Feed Layout", "Kill Feed Offset Y", 32f,
                new ConfigDescription("Vertical pixel offset from the selected anchor at 1080p. Default is 32px lower than the safe-area anchor.", new AcceptableValueRange<float>(-500f, 1000f), Ui(480)));
            FeedHeaderMode = Config.Bind("05. Kill Feed Layout", "Kill Feed Header", KillFeedHeaderMode.EditModeOnly,
                new ConfigDescription("KILL FEED header visibility: Hidden, EditModeOnly, or Always.", null, Ui(470)));
            FeedHeaderSpacing = Config.Bind("05. Kill Feed Layout", "Kill Feed Header Spacing", 16f,
                new ConfigDescription("Vertical spacing between the KILL FEED header and the first entry at 1080p.", new AcceptableValueRange<float>(0f, 48f), Ui(460)));
            FeedEntrySpacing = Config.Bind("05. Kill Feed Layout", "Kill Feed Entry Spacing", 2f,
                new ConfigDescription("Vertical gap between kill feed rows at 1080p.", new AcceptableValueRange<float>(0f, 16f), Ui(450)));
            FeedElementSpacing = Config.Bind("05. Kill Feed Layout", "Kill Feed Element Spacing", 12f,
                new ConfigDescription("Horizontal spacing between killer, weapon, victim, distance, and headshot elements at 1080p.", new AcceptableValueRange<float>(2f, 28f), Ui(440)));

            // 06. Kill Feed Safe Area
            UseKillFeedSafeArea = Config.Bind("06. Kill Feed Safe Area", "Use Safe Area", true,
                new ConfigDescription("Keep the anchored kill feed inside configurable screen-edge margins.", null, Ui(400)));
            SafeMarginTop = Config.Bind("06. Kill Feed Safe Area", "Safe Margin Top", 48f,
                new ConfigDescription("Top screen margin at 1080p.", new AcceptableValueRange<float>(0f, 300f), Ui(390)));
            SafeMarginBottom = Config.Bind("06. Kill Feed Safe Area", "Safe Margin Bottom", 32f,
                new ConfigDescription("Bottom screen margin at 1080p.", new AcceptableValueRange<float>(0f, 300f), Ui(380)));
            SafeMarginLeft = Config.Bind("06. Kill Feed Safe Area", "Safe Margin Left", 24f,
                new ConfigDescription("Left screen margin at 1080p.", new AcceptableValueRange<float>(0f, 300f), Ui(370)));
            SafeMarginRight = Config.Bind("06. Kill Feed Safe Area", "Safe Margin Right", 24f,
                new ConfigDescription("Right screen margin at 1080p.", new AcceptableValueRange<float>(0f, 300f), Ui(360)));

            // 07. Kill Feed Animation
            FeedAnimationPreset = Config.Bind("07. Kill Feed Animation", "Animation Preset", KillFeedAnimationPreset.SlidePulse,
                new ConfigDescription("Kill-feed entrance animation: Clean, Slide, SlidePulse, Lift, Snap, ReverseSlide, Drop, Shock, or Stagger.", null, Ui(400)));
            FeedAnimationSpeed = Config.Bind("07. Kill Feed Animation", "Animation Speed", 1.00f,
                new ConfigDescription("Speed multiplier for kill-feed entrance animations.", new AcceptableValueRange<float>(0.50f, 2.00f), Ui(390)));
            VictimHighlight = Config.Bind("07. Kill Feed Animation", "Victim Highlight Style", VictimHighlightStyle.Pulse,
                new ConfigDescription("Victim emphasis: None, Pulse, Flash, Flicker, or BracketBlink. This is independent of the entrance animation preset.", null, Ui(380)));
            VictimPulseStrength = Config.Bind("07. Kill Feed Animation", "Victim Pulse Strength", 0.75f,
                new ConfigDescription("Strength of victim-name Pulse/Flicker/Flash effects. 0 disables intensity changes.", new AcceptableValueRange<float>(0.00f, 1.00f), Ui(370)));
            VictimPulseCount = Config.Bind("07. Kill Feed Animation", "Victim Pulse Count", 3,
                new ConfigDescription("Number of pulse cycles used by Pulse and BracketBlink.", new AcceptableValueRange<int>(1, 6), Ui(360)));
            VictimHighlightDuration = Config.Bind("07. Kill Feed Animation", "Victim Highlight Duration", 0.45f,
                new ConfigDescription("How long victim-name emphasis remains active after the entry appears.", new AcceptableValueRange<float>(0.15f, 1.20f), Ui(350)));
            VictimFlickerSpeed = Config.Bind("07. Kill Feed Animation", "Victim Flicker Speed", 14f,
                new ConfigDescription("Flicker changes per second for the Flicker highlight style.", new AcceptableValueRange<float>(4f, 30f), Ui(340)));

            // 08. Kill Feed Elements
            ShowKillerName = Config.Bind("08. Kill Feed Elements", "Show Killer Name", true,
                new ConfigDescription("Show the killer name.", null, Ui(300)));
            ShowVictimName = Config.Bind("08. Kill Feed Elements", "Show Victim Name", true,
                new ConfigDescription("Show the victim name.", null, Ui(290)));
            ShowWeaponName = Config.Bind("08. Kill Feed Elements", "Show Weapon Name", true,
                new ConfigDescription("Show localized weapon ShortName; unresolved numeric/locale keys fall back to AR, SMG, SG, SR, Pistol, LMG, and similar categories.", null, Ui(280)));
            ShowDistance = Config.Bind("08. Kill Feed Elements", "Show Distance", true,
                new ConfigDescription("Show kill distance in meters when available.", null, Ui(270)));
            ShowFeedHeadshotMarker = Config.Bind("08. Kill Feed Elements", "Show Headshot Marker", true,
                new ConfigDescription("Show the small red headshot marker only for headshot kills.", null, Ui(260)));

            // 09. HUD Position
            FeedAnchorX = Config.Bind("09. HUD Position", "Custom Kill Feed X", 0.50f,
                new ConfigDescription("Custom kill-feed horizontal position used only when Kill Feed Anchor = Custom.", new AcceptableValueRange<float>(0.00f, 1.00f), Ui(220, true)));
            FeedAnchorY = Config.Bind("09. HUD Position", "Custom Kill Feed Y", 0.075f,
                new ConfigDescription("Custom kill-feed vertical position used only when Kill Feed Anchor = Custom.", new AcceptableValueRange<float>(0.00f, 1.00f), Ui(210, true)));
            HitMarkerX = Config.Bind("09. HUD Position", "Hit Marker X", 0.50f,
                new ConfigDescription("Hit marker horizontal position. 0 = left, 1 = right.", new AcceptableValueRange<float>(0.00f, 1.00f), Ui(200, true)));
            HitMarkerY = Config.Bind("09. HUD Position", "Hit Marker Y", 0.50f,
                new ConfigDescription("Hit marker vertical position. 0 = top, 1 = bottom.", new AcceptableValueRange<float>(0.00f, 1.00f), Ui(190, true)));
            DamageAnchorX = Config.Bind("09. HUD Position", "Floating Damage X", 0.50f,
                new ConfigDescription("Floating damage horizontal origin. 0 = left, 1 = right.", new AcceptableValueRange<float>(0.00f, 1.00f), Ui(180, true)));
            DamageAnchorY = Config.Bind("09. HUD Position", "Floating Damage Y", 0.528f,
                new ConfigDescription("Floating damage vertical origin. 0 = top, 1 = bottom.", new AcceptableValueRange<float>(0.00f, 1.00f), Ui(170, true)));
            HudCenterSnap = Config.Bind("09. HUD Position", "Center Snap", true,
                new ConfigDescription("Snap dragged HUD elements to horizontal/vertical screen center when close.", null, Ui(160, true)));
            HudSnapDistance = Config.Bind("09. HUD Position", "Center Snap Distance", 14f,
                new ConfigDescription("Screen-pixel distance used by center snapping at 1080p.", new AcceptableValueRange<float>(0f, 100f), Ui(150, true)));
            HudSafeAreaSnap = Config.Bind("09. HUD Position", "Safe Area Snap", true,
                new ConfigDescription("While dragging Kill Feed, snap it to the configured safe-area edges when close.", null, Ui(140, true)));
            ResetKillFeedPositionAction = Config.Bind("09. HUD Position", "Reset Kill Feed Position", false,
                new ConfigDescription("Reset only Kill Feed position/anchor.", null,
                    new ConfigurationManagerAttributes { CustomDrawer = DrawResetKillFeedPositionButton, Order = 130, IsAdvanced = true }));
            ResetHitMarkerPositionAction = Config.Bind("09. HUD Position", "Reset Hit Marker Position", false,
                new ConfigDescription("Reset only Hit Marker position.", null,
                    new ConfigurationManagerAttributes { CustomDrawer = DrawResetHitMarkerPositionButton, Order = 120, IsAdvanced = true }));
            ResetDamagePositionAction = Config.Bind("09. HUD Position", "Reset Floating Damage Position", false,
                new ConfigDescription("Reset only Floating Damage position.", null,
                    new ConfigurationManagerAttributes { CustomDrawer = DrawResetDamagePositionButton, Order = 110, IsAdvanced = true }));
            ResetHudPositionsAction = Config.Bind("09. HUD Position", "Reset All HUD Positions", false,
                new ConfigDescription("Reset all ImpactCue HUD positions to their defaults.", null,
                    new ConfigurationManagerAttributes { CustomDrawer = DrawResetHudPositionsButton, Order = 100, IsAdvanced = true }));

            // 10. Advanced
            MaxActiveDamageNumbers = Config.Bind("10. Advanced", "Maximum Damage Numbers", 24,
                new ConfigDescription("Maximum floating damage entries kept at once.", new AcceptableValueRange<int>(4, 64), Ui(100, true)));
            UiAnimationFpsIndependent = Config.Bind("10. Advanced", "UI Animation FPS Independent", true,
                new ConfigDescription("Use unscaled real-time for HUD animation so game time-scale changes do not distort animation timing.", null, Ui(90, true)));
            DebugLogging = Config.Bind("10. Advanced", "Debug Logging", false,
                new ConfigDescription("Enable extra ImpactCue diagnostic logging.", null, Ui(80, true)));
        }
    }
}
