using System;
using UnityEngine;

namespace Dizzlow.ImpactCue
{
    internal static partial class ImpactGui
    {
        private static void HandleFeedDrag(Rect bounds, float width, float totalHeight, float screenScale)
        {
            var e = Event.current;
            if (e == null)
                return;

            if (e.type == EventType.MouseDown && e.button == 0 && _dragTarget == DragTarget.None && bounds.Contains(e.mousePosition))
            {
                _dragTarget = DragTarget.KillFeed;
                _dragLastMouse = e.mousePosition;
                e.Use();
            }
            else if (e.type == EventType.MouseDrag && e.button == 0 && _dragTarget == DragTarget.KillFeed)
            {
                var current = GetFeedBasePosition(width, totalHeight, screenScale);
                var target = current + GetDragDelta(e);
                target = ApplyCenterSnapToRect(target, width, Math.Max(22f, totalHeight));
                target = ApplySafeAreaSnapToRect(target, width, Math.Max(22f, totalHeight), screenScale);
                target = ClampFeedToBounds(target, width, Math.Max(22f, totalHeight), screenScale);

                var anchorOrigin = GetFeedAnchorOrigin(width, totalHeight, screenScale);
                Plugin.FeedOffsetX.Value = (target.x - anchorOrigin.x) / Math.Max(0.01f, screenScale);
                Plugin.FeedOffsetY.Value = (target.y - anchorOrigin.y) / Math.Max(0.01f, screenScale);
                e.Use();
            }
            else if (e.type == EventType.MouseUp && e.button == 0 && _dragTarget == DragTarget.KillFeed)
            {
                _dragTarget = DragTarget.None;
                Plugin.SaveConfig();
                e.Use();
            }
        }

        private static void HandleMarkerDrag(Rect bounds)
        {
            var e = Event.current;
            if (e == null)
                return;

            if (e.type == EventType.MouseDown && e.button == 0 && _dragTarget == DragTarget.None && bounds.Contains(e.mousePosition))
            {
                _dragTarget = DragTarget.HitMarker;
                _dragLastMouse = e.mousePosition;
                e.Use();
            }
            else if (e.type == EventType.MouseDrag && e.button == 0 && _dragTarget == DragTarget.HitMarker)
            {
                var current = new Vector2(Plugin.HitMarkerX.Value * Screen.width, Plugin.HitMarkerY.Value * Screen.height);
                var center = current + GetDragDelta(e);
                center = ApplyCenterSnapToPoint(center);
                center.x = Mathf.Clamp(center.x, 0f, Screen.width);
                center.y = Mathf.Clamp(center.y, 0f, Screen.height);
                Plugin.HitMarkerX.Value = Mathf.Clamp01(center.x / Math.Max(1f, Screen.width));
                Plugin.HitMarkerY.Value = Mathf.Clamp01(center.y / Math.Max(1f, Screen.height));
                e.Use();
            }
            else if (e.type == EventType.MouseUp && e.button == 0 && _dragTarget == DragTarget.HitMarker)
            {
                _dragTarget = DragTarget.None;
                Plugin.SaveConfig();
                e.Use();
            }
        }

        private static void HandleDamageDrag(Rect bounds)
        {
            var e = Event.current;
            if (e == null)
                return;

            if (e.type == EventType.MouseDown && e.button == 0 && _dragTarget == DragTarget.None && bounds.Contains(e.mousePosition))
            {
                _dragTarget = DragTarget.FloatingDamage;
                _dragLastMouse = e.mousePosition;
                e.Use();
            }
            else if (e.type == EventType.MouseDrag && e.button == 0 && _dragTarget == DragTarget.FloatingDamage)
            {
                var current = new Vector2(Plugin.DamageAnchorX.Value * Screen.width, Plugin.DamageAnchorY.Value * Screen.height);
                var center = current + GetDragDelta(e);
                center = ApplyCenterSnapToPoint(center);
                center.x = Mathf.Clamp(center.x, 0f, Screen.width);
                center.y = Mathf.Clamp(center.y, 0f, Screen.height);
                Plugin.DamageAnchorX.Value = Mathf.Clamp01(center.x / Math.Max(1f, Screen.width));
                Plugin.DamageAnchorY.Value = Mathf.Clamp01(center.y / Math.Max(1f, Screen.height));
                e.Use();
            }
            else if (e.type == EventType.MouseUp && e.button == 0 && _dragTarget == DragTarget.FloatingDamage)
            {
                _dragTarget = DragTarget.None;
                Plugin.SaveConfig();
                e.Use();
            }
        }

        private static Vector2 GetDragDelta(Event e)
        {
            var delta = e.mousePosition - _dragLastMouse;
            _dragLastMouse = e.mousePosition;

            if (e.shift)
                delta *= 0.25f;

            if (e.control)
            {
                if (Math.Abs(delta.x) >= Math.Abs(delta.y))
                    delta.y = 0f;
                else
                    delta.x = 0f;
            }

            return delta;
        }

        private static Vector2 GetFeedBasePosition(float width, float totalHeight, float screenScale)
        {
            var position = GetFeedAnchorOrigin(width, totalHeight, screenScale);
            position.x += Plugin.FeedOffsetX.Value * screenScale;
            position.y += Plugin.FeedOffsetY.Value * screenScale;
            return ClampFeedToBounds(position, width, totalHeight, screenScale);
        }

        private static Vector2 GetFeedAnchorOrigin(float width, float totalHeight, float screenScale)
        {
            GetFeedSafeBounds(screenScale, out var left, out var top, out var right, out var bottom);
            var x = left;
            var y = top;

            switch (Plugin.FeedAnchorPreset.Value)
            {
                case KillFeedAnchorPreset.Custom:
                    x = Plugin.FeedAnchorX.Value * Screen.width - width;
                    y = Plugin.FeedAnchorY.Value * Screen.height;
                    break;
                case KillFeedAnchorPreset.TopCenter:
                    x = (Screen.width - width) * 0.5f;
                    y = top;
                    break;
                case KillFeedAnchorPreset.TopRight:
                    x = right - width;
                    y = top;
                    break;
                case KillFeedAnchorPreset.BottomLeft:
                    x = left;
                    y = bottom - totalHeight;
                    break;
                case KillFeedAnchorPreset.BottomCenter:
                    x = (Screen.width - width) * 0.5f;
                    y = bottom - totalHeight;
                    break;
                case KillFeedAnchorPreset.BottomRight:
                    x = right - width;
                    y = bottom - totalHeight;
                    break;
                default:
                    x = left;
                    y = top;
                    break;
            }

            return new Vector2(x, y);
        }

        private static Vector2 ClampFeedToBounds(Vector2 topLeft, float width, float height, float screenScale)
        {
            GetFeedSafeBounds(screenScale, out var left, out var top, out var right, out var bottom);
            var maxX = Math.Max(left, right - width);
            var maxY = Math.Max(top, bottom - height);
            topLeft.x = Mathf.Clamp(topLeft.x, left, maxX);
            topLeft.y = Mathf.Clamp(topLeft.y, top, maxY);
            return topLeft;
        }

        private static void GetFeedSafeBounds(float screenScale, out float left, out float top, out float right, out float bottom)
        {
            if (Plugin.UseKillFeedSafeArea.Value)
            {
                left = Math.Max(0f, Plugin.SafeMarginLeft.Value * screenScale);
                top = Math.Max(0f, Plugin.SafeMarginTop.Value * screenScale);
                right = Math.Min(Screen.width, Screen.width - Math.Max(0f, Plugin.SafeMarginRight.Value * screenScale));
                bottom = Math.Min(Screen.height, Screen.height - Math.Max(0f, Plugin.SafeMarginBottom.Value * screenScale));
            }
            else
            {
                left = 0f;
                top = 0f;
                right = Screen.width;
                bottom = Screen.height;
            }

            if (right < left) right = left;
            if (bottom < top) bottom = top;
        }

        private static Vector2 ApplySafeAreaSnapToRect(Vector2 topLeft, float width, float height, float screenScale)
        {
            if (Plugin.HudSafeAreaSnap == null || !Plugin.HudSafeAreaSnap.Value || !Plugin.UseKillFeedSafeArea.Value)
                return topLeft;

            var snap = GetHudSnapPixels();
            GetFeedSafeBounds(screenScale, out var left, out var top, out var right, out var bottom);
            if (Math.Abs(topLeft.x - left) <= snap)
                topLeft.x = left;
            if (Math.Abs(topLeft.x + width - right) <= snap)
                topLeft.x = right - width;
            if (Math.Abs(topLeft.y - top) <= snap)
                topLeft.y = top;
            if (Math.Abs(topLeft.y + height - bottom) <= snap)
                topLeft.y = bottom - height;
            return topLeft;
        }

        private static Vector2 ApplyCenterSnapToPoint(Vector2 point)
        {
            if (Plugin.HudCenterSnap == null || !Plugin.HudCenterSnap.Value)
                return point;

            var snap = GetHudSnapPixels();
            var screenCenter = new Vector2(Screen.width * 0.5f, Screen.height * 0.5f);
            if (Math.Abs(point.x - screenCenter.x) <= snap)
                point.x = screenCenter.x;
            if (Math.Abs(point.y - screenCenter.y) <= snap)
                point.y = screenCenter.y;
            return point;
        }

        private static Vector2 ApplyCenterSnapToRect(Vector2 topLeft, float width, float height)
        {
            if (Plugin.HudCenterSnap == null || !Plugin.HudCenterSnap.Value)
                return topLeft;

            var snap = GetHudSnapPixels();
            var center = new Vector2(topLeft.x + width * 0.5f, topLeft.y + height * 0.5f);
            var screenCenter = new Vector2(Screen.width * 0.5f, Screen.height * 0.5f);
            if (Math.Abs(center.x - screenCenter.x) <= snap)
                topLeft.x = screenCenter.x - width * 0.5f;
            if (Math.Abs(center.y - screenCenter.y) <= snap)
                topLeft.y = screenCenter.y - height * 0.5f;
            return topLeft;
        }

        private static float GetHudSnapPixels()
        {
            return Math.Max(0f, Plugin.HudSnapDistance.Value * GetScreenScale());
        }

        private static float GetScreenScale()
        {
            return Mathf.Clamp(Screen.height / 1080f, 0.70f, 1.60f);
        }

        private static void DrawEditorHint()
        {
            _editorHintStyle.fontSize = Mathf.RoundToInt(Mathf.Clamp(Screen.height / 1080f, 0.75f, 1.5f) * 12f);
            _editorHintStyle.normal.textColor = new Color(1f, 1f, 1f, 0.72f);
            GUI.Label(new Rect(Screen.width * 0.5f - 410f, 12f, 820f, 22f),
                "IMPACTCUE HUD EDIT  •  DRAG  •  SHIFT = FINE  •  CTRL = AXIS LOCK  •  CENTER / SAFE SNAP  •  RESET IN F12", _editorHintStyle);
        }

        private static void DrawElementLabel(Vector2 center, string text, float scale)
        {
            _editorHintStyle.fontSize = Mathf.RoundToInt(9.5f * scale);
            _editorHintStyle.normal.textColor = new Color(1f, 1f, 1f, 0.58f);
            GUI.Label(new Rect(center.x - 90f * scale, center.y - 9f * scale, 180f * scale, 18f * scale), text, _editorHintStyle);
        }

    }
}
