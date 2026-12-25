using System;

namespace Dizzlow.ImpactCue
{
    internal static partial class StandaloneSettingsWindow
    {
        // Close() may be triggered by a control DURING an IMGUI pass. Do not
        // mutate view buffers or layout options until the next Update tick.
        private static bool _transientCacheReleasePending;

        private static void ScheduleTransientCacheRelease()
        {
            _transientCacheReleasePending = true;
        }

        private static void ReleasePendingTransientCaches()
        {
            if (!_transientCacheReleasePending)
                return;
            _transientCacheReleasePending = false;
            InvalidateLocalizedSearchCaches();

            // All entries below are derived from the current F10 layout or
            // the last edited control, never persisted user preferences.
            Settings.Clear();
            MajorCategories.Clear();
            Categories.Clear();
            SubcategoryViews.Clear();
            RangeMetadataCache.Clear();
            AcceptableListCache.Clear();
            EnumValuesCache.Clear();
            NumericPaintedFields.Clear();
            NumericFieldPool.Clear();
            NumericEditBuffers.Clear();
            NumericEditSourceValues.Clear();
            NumericEditKeyCache.Clear();
            FavoriteSettingIdCache.Clear();
            ToggleAnimationKeyCache.Clear();
            InlinePreviewAnimationKeyCache.Clear();
            NavigationHoverAnimationKeyCache.Clear();
            NavigationSelectionAnimationKeyCache.Clear();
            TabScrollAnimationKeyCache.Clear();
            ButtonHoverAnimations.Clear();
            ButtonPressAnimations.Clear();
            ButtonSelectionAnimations.Clear();
            SearchSuggestions.Clear();
            SearchSuggestionKeys.Clear();
            SearchResultSettings.Clear();
            _searchSuggestionsDirty = true;
            _searchResultsDirty = true;
            _searchSuggestionsQuery = string.Empty;
            _searchResultsQuery = string.Empty;

            FavoriteSettingsBuffer.Clear();
            _favoriteSettingsBufferLayoutVersion = -1;
            _favoriteSettingsBufferSnapshot = string.Empty;
            ResponsiveSettingsBuffer.Clear();
            _responsiveSettingsLayoutVersion = -1;
            _responsiveSettingsCategory = string.Empty;
            HudEditorVisibleSettings.Clear();
            _hudEditorVisibleSettingsLayoutVersion = -1;
            _hudEditorVisibleSettingsSearch = string.Empty;
            SubcategoryTabWidthCache.Clear();
            ResetCompactSettingCardHeightCache();
            ResetF10LayoutOptionCaches();
            // Recreate cards on the next Layout pass when a different settings
            // surface is already open (e.g. switching between F10 and HUD edit).
            if (_open || _hudEditorOpen)
                _layoutDirty = true;
        }

        private static void InvalidateLocalizedSearchCaches()
        {
            SearchHighlightCache.Clear();
            SearchHighlightBuilder.Length = 0;
            if (SearchHighlightBuilder.Capacity > 2048)
                SearchHighlightBuilder.Capacity = 256;
            _normalizedSearchInput = null;
            _normalizedSearchQuery = string.Empty;
        }
    }
}
