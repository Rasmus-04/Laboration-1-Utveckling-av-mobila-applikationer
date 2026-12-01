
using Laboration_1_Rasmus_Serrestam.Models;
using Laboration_1_Rasmus_Serrestam.Services;
using Microsoft.Maui.ApplicationModel.Communication;
using Microsoft.Maui.Storage;
using System.Collections.Generic;
using System.Windows.Input;

namespace Laboration_1_Rasmus_Serrestam.ViewModels
{
    public class ItemDetailsViewModel : BaseViewModel, IQueryAttributable
    {
        private readonly ItemService _itemService;
        private readonly FavoriteService _favoriteService;

        private Item? _item;
        public Item? Item
        {
            get => _item;
            set
            {
                if (SetProperty(ref _item, value))
                {
                    OnPropertyChanged(nameof(FavoriteButtonText));
                    OnPropertyChanged(nameof(FavoriteButtonColor));
                }
            }
        }

        public string FavoriteButtonText => Item?.IsFavorite == true ? "Ta bort från favoriter" : "Lägg till som favorit";
        public Color FavoriteButtonColor => Item?.IsFavorite == true ? Color.FromArgb("#64748B") : Color.FromArgb("#EC4899");

        public ICommand ToggleFavoriteCommand { get; }
        public ICommand ContactSellerCommand { get; }
        public ICommand DeleteItemCommand { get; }
        public ICommand EditItemCommand { get; }

        public ItemDetailsViewModel(ItemService itemService, FavoriteService favoriteService)
        {
            _itemService = itemService;
            _favoriteService = favoriteService;

            ToggleFavoriteCommand = new Command(ToggleFavorite);
            ContactSellerCommand = new Command(async () => await ContactSellerAsync());
            DeleteItemCommand = new Command(async () => await DeleteItemAsync());
            EditItemCommand = new Command(async () => await EditItemAsync());
        }

        public void ApplyQueryAttributes(IDictionary<string, object> query)
        {
            if (query.TryGetValue("itemId", out var value) && int.TryParse(value?.ToString(), out int itemId))
            {
                _ = LoadItemAsync(itemId);
            }
        }

        private async Task EditItemAsync()
        {
            if (Item == null)
                return;

            await Shell.Current.GoToAsync($"AddEditItemPage?itemId={Item.Id}");
        }

        private async Task LoadItemAsync(int itemId)
        {
            try
            {
                Item = await _itemService.GetItemByIdAsync(itemId);

                if (Item == null)
                {
                    await Shell.Current.DisplayAlertAsync("Fel", "Produkten kunde inte hittas.", "OK");

                    await Shell.Current.GoToAsync("..");
                    return;
                }

                Item.IsFavorite = _favoriteService.IsFavorite(Item.Id);
                OnPropertyChanged(nameof(FavoriteButtonText));
                OnPropertyChanged(nameof(FavoriteButtonColor));
            }
            catch (Exception ex)
            {
                await Shell.Current.DisplayAlertAsync("Fel", $"Kunde inte hämta produkten: {ex.Message}", "OK");
            }
        }

        private void ToggleFavorite()
        {
            if (Item == null)
                return;

            Item.IsFavorite = _favoriteService.ToggleFavorite(Item.Id);

            OnPropertyChanged(nameof(FavoriteButtonText));
            OnPropertyChanged(nameof(FavoriteButtonColor));
        }

        private async Task ContactSellerAsync()
        {
            if (Item == null)
                return;

            if (!Email.Default.IsComposeSupported)
            {
                await Shell.Current.DisplayAlertAsync("E-post", "Ingen e-postapp är tillgänglig på enheten.", "OK");
                return;
            }

            var message = new EmailMessage
            {
                Subject = $"Intresse för: {Item.Title}",
                Body = $"Hej!\n\n" +
                       $"Jag är intresserad av din annons:\n" +
                       $"{Item.Title}\n" +
                       $"Pris: {Item.Price:N2} kr\n\n" +
                       "Är produkten fortfarande tillgänglig?\n\n" +
                       "Med vänliga hälsningar",
                To = new List<string> { Item.SellerEmail }
            };

            try
            {
                await Email.Default.ComposeAsync(message);
            }
            catch (Exception ex)
            {
                await Shell.Current.DisplayAlertAsync("Fel", $"Kunde inte öppna e-postappen: {ex.Message}", "OK");
            }
        }

        private async Task DeleteItemAsync()
        {
            if (Item == null)
                return;

            bool confirm = await Shell.Current.DisplayAlertAsync(
                "Ta bort produkt",
                $"Är du säker på att du vill ta bort {Item.Title}?",
                "Ja",
                "Avbryt");

            if (!confirm)
                return;

            try
            {
                // Ta bort produkten från databasen
                await _itemService.DeleteItemAsync(Item.Id);

                // Ta bort produkten från favoriter
                _favoriteService.RemoveFavorite(Item.Id);

                await Shell.Current.DisplayAlertAsync("Klart", "Produkten har tagits bort.", "OK");

                await Shell.Current.GoToAsync("..");
            }
            catch (Exception ex)
            {
                await Shell.Current.DisplayAlertAsync("Fel", $"Kunde inte ta bort produkten: {ex.Message}", "OK");
            }
        }
    }
}
