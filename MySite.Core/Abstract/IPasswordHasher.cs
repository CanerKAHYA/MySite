namespace MySite.Core.Abstract
{
    // Şifreyi geri döndürülemez şekilde saklamak için hash sözleşmesi.
    public interface IPasswordHasher
    {
        string Hash(string password);
        bool Verify(string password, string hash);
    }
}
