using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

public class RepairRequest : INotifyPropertyChanged
{
    private string _equipmentName = string.Empty;
    private string _description = string.Empty;
    private string _status = "New";
    private string _requestedBy = string.Empty;
    private string _priority = "Medium";

    public int Id { get; set; }

    [Required(ErrorMessage = "Название оборудования обязательно")]
    public string EquipmentName
    {
        get => _equipmentName;
        set
        {
            _equipmentName = value;
            OnPropertyChanged(nameof(EquipmentName));
            OnPropertyChanged(nameof(IsValid));
        }
    }

    [Required(ErrorMessage = "Описание проблемы обязательно")]
    public string Description
    {
        get => _description;
        set
        {
            _description = value;
            OnPropertyChanged(nameof(Description));
            OnPropertyChanged(nameof(IsValid));
        }
    }

    public string Status
    {
        get => _status;
        set
        {
            _status = value;
            OnPropertyChanged(nameof(Status));
        }
    }

    public DateTime RequestDate { get; set; } = DateTime.Now;
    public DateTime? CompletionDate { get; set; }

    [Required(ErrorMessage = "Имя заявителя обязательно")]
    public string RequestedBy
    {
        get => _requestedBy;
        set
        {
            _requestedBy = value;
            OnPropertyChanged(nameof(RequestedBy));
            OnPropertyChanged(nameof(IsValid));
        }
    }

    public string? AssignedTo { get; set; }

    public string Priority
    {
        get => _priority;
        set
        {
            _priority = value;
            OnPropertyChanged(nameof(Priority));
        }
    }

    public DateTime CreatedDate { get; set; } = DateTime.Now;

    public bool IsValid =>
        !string.IsNullOrWhiteSpace(EquipmentName) &&
        !string.IsNullOrWhiteSpace(Description) &&
        !string.IsNullOrWhiteSpace(RequestedBy);

    public event PropertyChangedEventHandler? PropertyChanged;
    protected virtual void OnPropertyChanged(string propertyName)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}