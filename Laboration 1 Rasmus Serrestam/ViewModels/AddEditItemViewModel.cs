using System.Collections.ObjectModel;
using System.ComponentModel.DataAnnotations;
using System.Globalization;
using System.Windows.Input;
using Laboration_1_Rasmus_Serrestam.Models;
using Laboration_1_Rasmus_Serrestam.Services;

namespace Laboration_1_Rasmus_Serrestam.ViewModels;

public class AddEditItemViewModel : BaseViewModel, IQueryAttributable
{
    private readonly ItemService _itemService;

    private int? _itemId;
    private bool _isInitialized;

    private string _title = string.Empty;
    private string _price = string.Empty;
    private string _description = string.Empty;
    private string _sellerEmail = string.Empty;
    private string _errorMessage = string.Empty;

    private ItemCondition? _selectedCondition;
    public ObservableCollection<ItemCondition> Conditions { get; } = new();

    // Formulärets egenskaper
    public string Title
    {
        get => _title;
        set => SetProperty(ref _title, value);
    }

    public string Price
    {
        get => _price;
        set => SetProperty(ref _price, value);
    }

    public string Description
    {
        get => _description;
        set => SetProperty(ref _description, value);
    }

    public string SellerEmail
    {
        get => _sellerEmail;
        set => SetProperty(ref _sellerEmail, value);
    }

    public ItemCondition? SelectedCondition
    {
        get => _selectedCondition;
        set => SetProperty(ref _selectedCondition, value);
    }

    // Felmeddelande som visas i formuläret
    public string ErrorMessage
    {
        get => _errorMessage;
        set => SetProperty(ref _errorMessage, value);
    }

    // Dynamiska texter beroende på om vi skapar eller redigerar
    public bool IsEditMode => _itemId.HasValue;

    public string PageTitle => IsEditMode ? "Redigera produkt" : "Lägg till produkt";

    public string SaveButtonText => IsEditMode ? "Spara ändringar" : "Lägg till produkt";

    // Commands
    public ICommand SaveCommand { get; }
    public ICommand CancelCommand { get; }

    public AddEditItemViewModel(ItemService itemService)
    {
        _itemService = itemService;

        SaveCommand = new Command(async () => await SaveAsync());
        CancelCommand = new Command(async () => await CancelAsync());
    }

    // Ta emot produktens ID vid redigering
    public void ApplyQueryAttributes(IDictionary<string, object> query)
    {
        if (query.TryGetValue("itemId", out var value) && int.TryParse(value?.ToString(), out int itemId))
        {
            _itemId = itemId;
            OnPropertyChanged(nameof(IsEditMode));
            OnPropertyChanged(nameof(PageTitle));
            OnPropertyChanged(nameof(SaveButtonText));
        }
    }

    // Initiera formuläret
    public async Task InitializeAsync()
    {
        if (_isInitialized)
            return;

        try
        {
            var conditions = await _itemService.GetAllConditionsAsync();

            Conditions.Clear();

            foreach (var condition in conditions)
                Conditions.Add(condition);

            if (_itemId.HasValue)
            {
                await LoadItemAsync(_itemId.Value);
            }
            else
            {
                SelectedCondition = Conditions.FirstOrDefault();
            }

            _isInitialized = true;
        }
        catch (Exception ex)
        {
            ErrorMessage = $"Kunde inte initiera formuläret: {ex.Message}";
        }
    }

    // Hämta befintlig produkt vid redigering
    private async Task LoadItemAsync(int itemId)
    {
        var item = await _itemService.GetItemByIdAsync(itemId);

        if (item == null)
        {
            ErrorMessage = "Produkten kunde inte hittas.";
            return;
        }

        Title = item.Title;
        Price = item.Price.ToString(CultureInfo.CurrentCulture);
        Description = item.Description;
        SellerEmail = item.SellerEmail;

        SelectedCondition = Conditions.FirstOrDefault(c => c.Id == item.ConditionId);
    }

    // Validera och spara produkt
    private async Task SaveAsync()
    {
        ErrorMessage = string.Empty;

        if (!decimal.TryParse(Price, NumberStyles.Number, CultureInfo.CurrentCulture, out decimal parsedPrice) &&
            !decimal.TryParse(Price, NumberStyles.Number, CultureInfo.InvariantCulture, out parsedPrice))
        {
            ErrorMessage = "Ange ett giltigt pris.";
            return;
        }

        if (SelectedCondition == null)
        {
            ErrorMessage = "Du måste välja produktens skick.";
            return;
        }

        var item = new Item
        {
            Title = Title.Trim(),
            Price = parsedPrice,
            ConditionId = SelectedCondition.Id,
            Description = Description.Trim(),
            SellerEmail = SellerEmail.Trim()
        };
        if (IsEditMode)
        {
            item.Id = _itemId!.Value;
        }

        // Kontrollera modellens Data Annotations
        var validationResults = new List<ValidationResult>();

        var validationContext = new ValidationContext(item);

        bool isValid = Validator.TryValidateObject(item, validationContext, validationResults, validateAllProperties: true);

        if (!isValid)
        {
            ErrorMessage = string.Join( "\n", validationResults.Select(result => result.ErrorMessage));
            return;
        }

        try
        {
            if (IsEditMode)
            {
                bool updated = await _itemService.UpdateItemAsync(item);

                if (!updated)
                {
                    ErrorMessage = "Produkten kunde inte hittas.";
                    return;
                }
            }
            else
            {
                await _itemService.AddItemAsync(item);
            }

            await Shell.Current.GoToAsync("..");
        }
        catch (Exception ex)
        {
            ErrorMessage = $"Kunde inte spara produkten: {ex.Message}";
        }
    }

    // Avbryt och gå tillbaka
    private async Task CancelAsync()
    {
        await Shell.Current.GoToAsync("..");
    }
}
