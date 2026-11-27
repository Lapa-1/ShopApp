public class User
{
    public int UserId { get; set; }  
    public string Email { get; set; } = string.Empty;
    public string Fio { get; set; } = string.Empty;  
    public string Phone { get; set; } = string.Empty;
    public DateTime? BirthDate { get; set; }
    public string PasswordHash { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.Now;
    public DateTime? LastVisit { get; set; }
    public decimal TotalPurchases { get; set; }
    public string? AdditionalInfo { get; set; }
    public List<string> Roles { get; set; } = new();
}