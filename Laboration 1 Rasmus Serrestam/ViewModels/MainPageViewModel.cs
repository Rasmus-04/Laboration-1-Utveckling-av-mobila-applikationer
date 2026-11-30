using System.Collections.ObjectModel;
using System.Windows.Input;
using Laboration_1_Rasmus_Serrestam.Models;
using Laboration_1_Rasmus_Serrestam.Services;

namespace Laboration_1_Rasmus_Serrestam.ViewModels
{
    public class MainPageViewModel : BaseViewModel
    {
        private readonly ItemService _itemService;
        private readonly FavoriteService _favoriteService;

        // Alla produkter från databasen
        private readonly List<Item> _allItems = new();

        public ObservableCollection<Item> Items { get; } = new();

        // Tillgängliga skick
        public ObservableCollection<ItemCondition> Conditions { get; } = new();

        private bool _isBusy;

        public bool IsBusy
        {
            get => _isBusy;
            set => SetProperty(ref _isBusy, value);
        }

        // Filtrera endast favoritprodukter
        private bool _showFavoritesOnly;

        public bool ShowFavoritesOnly
        {
            get => _showFavoritesOnly;
            set
            {
                if (SetProperty(ref _showFavoritesOnly, value))
                {
                    ApplyFilters();
                }
            }
        }

        // Valt skick i Picker
        private ItemCondition? _selectedCondition;
        public ItemCondition? SelectedCondition
        {
            get => _selectedCondition;
            set
            {
                if (SetProperty(ref _selectedCondition, value))
                    ApplyFilters();
            }
        }

        public ICommand LoadItemsCommand { get; }
        public ICommand SelectItemCommand { get; }
        public ICommand ResetFiltersCommand { get; }
        public ICommand ToggleFavoriteCommand { get; }

        public ICommand AddItemCommand { get; }

        public MainPageViewModel(ItemService itemService, FavoriteService favoriteService)
        {
            _itemService = itemService;
            _favoriteService = favoriteService;

            LoadItemsCommand = new Command(async () => await LoadItemsAsync());

            SelectItemCommand = new Command<Item>(async (item) => await SelectItemAsync(item));
            ResetFiltersCommand = new Command(ResetFilters);
            ToggleFavoriteCommand = new Command<Item>(ToggleFavorite);
            AddItemCommand = new Command(async () => await AddItemAsync());
        }

        public async Task LoadItemsAsync()
        {
            if (IsBusy)
                return;

            try
            {
                var selectedId = SelectedCondition?.Id ?? 0;

                IsBusy = true;

                var items = await _itemService.GetAllItemsAsync();
                var conditions = await _itemService.GetAllConditionsAsync();

                _allItems.Clear();
                Conditions.Clear();

                // Lägg till alternativet Visa alla
                Conditions.Add(new ItemCondition {Id = 0, Name = "Visa alla"});

                // Lägg till skick från databasen
                foreach (var condition in conditions)
                    Conditions.Add(condition);


                SelectedCondition = Conditions.FirstOrDefault(c => c.Id == selectedId) ?? Conditions.FirstOrDefault();

                var favoriteIds = _favoriteService.GetFavoriteIds();

                foreach (var item in items)
                {
                    item.IsFavorite = favoriteIds.Contains(item.Id);
                    _allItems.Add(item);
                }

                ApplyFilters();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex);
                await Shell.Current.DisplayAlertAsync("Fel", "Det gick inte att ladda produkterna.", "OK");
            }
            finally
            {
                IsBusy = false;
            }
        }

        private async Task AddItemAsync()
        {
            await Shell.Current.GoToAsync("AddEditItemPage");
        }

        private void ApplyFilters()
        {
            var filteredItems = _allItems.AsEnumerable();

            // Filtrera efter skick
            if (SelectedCondition != null && SelectedCondition.Id != 0)
            {
                filteredItems = filteredItems.Where(item => item.ConditionId == SelectedCondition.Id);
            }

            // Filtrera efter favoriter
            if (ShowFavoritesOnly)
            {
                filteredItems = filteredItems.Where(item => item.IsFavorite);
            }

            // Uppdatera produktlistan
            Items.Clear();

            foreach (var item in filteredItems)
            {
                Items.Add(item);
            }
        }

        public void ResetFilters()
        {
            SelectedCondition = Conditions.FirstOrDefault();
            ShowFavoritesOnly = false;
        }

        private async Task SelectItemAsync(Item item)
        {
            if (item == null)
                return;

            await Shell.Current.GoToAsync($"ItemDetailsPage?itemId={item.Id}");
        }

        private void ToggleFavorite(Item item)
        {
            if (item == null)
                return;

            item.IsFavorite = _favoriteService.ToggleFavorite(item.Id);

            if (ShowFavoritesOnly)
                ApplyFilters();
        }
    }
}
