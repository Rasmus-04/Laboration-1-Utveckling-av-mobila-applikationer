using System;
using System.Collections.Generic;
using System.Text;


namespace Laboration_1_Rasmus_Serrestam.Services
{
    public class FavoriteService
    {
        private const string FavoriteKey = "FavoriteItemIds";

        // Hämta alla sparade favorit-ID:n
        public HashSet<int> GetFavoriteIds()
        {
            var savedIds = Preferences.Get(FavoriteKey, "");

            return savedIds
                .Split(',', StringSplitOptions.RemoveEmptyEntries)
                .Select(id => int.TryParse(id, out int result) ? result : (int?)null)
                .Where(id => id.HasValue)
                .Select(id => id!.Value)
                .ToHashSet();
        }

        // Kontrollera om en produkt är favorit
        public bool IsFavorite(int itemId)
        {
            return GetFavoriteIds().Contains(itemId);
        }

        // Växla favoritstatus
        public bool ToggleFavorite(int itemId)
        {
            var favoriteIds = GetFavoriteIds();

            if (!favoriteIds.Add(itemId))
            {
                favoriteIds.Remove(itemId);
            }

            SaveFavoriteIds(favoriteIds);

            return favoriteIds.Contains(itemId);
        }

        // Ta bort en favorit
        public void RemoveFavorite(int itemId)
        {
            var favoriteIds = GetFavoriteIds();

            if (favoriteIds.Remove(itemId))
            {
                SaveFavoriteIds(favoriteIds);
            }
        }

        // Spara favorit-ID:n
        private void SaveFavoriteIds(HashSet<int> favoriteIds)
        {
            var savedIds = string.Join(",", favoriteIds);

            Preferences.Set(FavoriteKey, savedIds);
        }
    }
}
