using System.ComponentModel.DataAnnotations;

namespace FastKart101.UserViewModels;

public class LoginVm
{
    [EmailAddress]
    public string EmailAddress { get; set; } = string.Empty;
    [Required, MaxLength(50), DataType(DataType.Password)]
    public string Password { get; set; } = string.Empty;
}
