namespace Landing.Application.Common.Interfaces.Services
{
    public interface IHasher
    {
        string Hash(string password);
        (bool Verified, bool NeedsUpgrade) Check(string hash, string password);
    }
}