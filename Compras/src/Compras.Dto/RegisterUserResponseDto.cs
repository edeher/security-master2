namespace Compras.Dto;

public class RegisterUserResponseDto
{
    public string Token { get; set; }
    public DateTime ExpirationDate { get; set; }
    public string UserId { get; set; }
}