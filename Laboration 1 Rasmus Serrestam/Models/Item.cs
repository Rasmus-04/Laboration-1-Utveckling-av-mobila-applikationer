using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Runtime.CompilerServices;

namespace Laboration_1_Rasmus_Serrestam.Models;

public class Item : INotifyPropertyChanged
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int Id { get; set; }

    [Required(ErrorMessage = "Titeln måste anges.")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "Titeln måste ges och vara mellan 2 och 100 tecken.")]
    public string Title { get; set; } = string.Empty;

    [Required(ErrorMessage = "Priset måste anges.")]
    [Range(typeof(decimal), "0.01", "999999999", ErrorMessage = "Priset måste vara minst {1} kr och får inte överstiga {2} kr.")]
    public decimal Price { get; set; }

    public int ConditionId { get; set; }

    public ItemCondition Condition { get; set; } = null!;

    [Required(ErrorMessage = "Beskrivningen måste anges.")]
    [StringLength(2000, MinimumLength = 2, ErrorMessage = "Beskrivningen måste ges och vara mellan 2 och 2000 tecken.")]
    public string Description { get; set; } = string.Empty;

    [Required(ErrorMessage = "Säljarens e-postadress måste anges.")]
    [EmailAddress(ErrorMessage = "Ange en giltig e-postadress.")]
    [StringLength(254, ErrorMessage = "E-postadressen får innehålla högst 254 tecken.")]
    public string SellerEmail { get; set; } = string.Empty;

    private bool _isFavorite;

    [NotMapped]
    public bool IsFavorite
    {
        get => _isFavorite;
        set
        {
            if (_isFavorite == value)
                return;

            _isFavorite = value;
            OnPropertyChanged();
        }
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    protected void OnPropertyChanged([CallerMemberName] string? propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}
