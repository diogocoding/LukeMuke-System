namespace StoreManagerApi.Models;

public class Usuario
{
    public int Id { get; set; }
    public string Email { get; set; } = string.Empty;
    // Armazena o hash gerado por PasswordHasher, nunca a senha em texto puro.
    public string Senha { get; set; } = string.Empty;
}
