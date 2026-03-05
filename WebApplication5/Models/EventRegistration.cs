using System.ComponentModel.DataAnnotations;

namespace WebApplication5.Models;

public class EventRegistration
{
    [Required]
    [Display(Name = "Повне ім'я")]
    public string? FullName { get; set; }

    [Required]
    [EmailAddress]
    [Display(Name = "Email")]
    public string? Email { get; set; }

    [Phone]
    [Display(Name = "Номер телефону")]
    public string? Phone { get; set; }

    [Range(0, 150)]
    [Display(Name = "Вік")]
    public int Age { get; set; }

    [Range(1, 100)]
    [Display(Name = "Кількість квитків")]
    public int Quantity { get; set; }

    [Display(Name = "Тип квитка")]
    public TicketType Ticket { get; set; }

    [Display(Name = "Формат участі")]
    public string? ParticipationFormat { get; set; }

    [Display(Name = "Обід включено")]
    public bool LunchIncluded { get; set; }

    [Display(Name = "Потрібен сертифікат")]
    public bool NeedCertificate { get; set; }

    [Display(Name = "Коментар")]
    public string? Comment { get; set; }

    public DateTime RegisteredAt { get; set; }
}
