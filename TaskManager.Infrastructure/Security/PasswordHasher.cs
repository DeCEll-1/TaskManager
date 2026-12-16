using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;
using TaskManager.Application.Interfaces;
using TaskManager.Infrastructure.Constants;

namespace TaskManager.Infrastructure.Security;

public sealed class PasswordHasher : IPasswordHasher
{
    private const int SaltSizeBytes = 16;
    private const int KeySizeBytes = 32;
    private const int Iterations =
#if DEBUG
        100_000;
#else
        600_000;
#endif
    private const char SegmentDelimiter = '.';

    public string HashPassword(string password)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(password);

        byte[] salt = RandomNumberGenerator.GetBytes(SaltSizeBytes);
        // instead of this Argon2id can be used with different libraries,
        // but for this project this is simple enough
        byte[] hash = Rfc2898DeriveBytes.Pbkdf2(
            password,
            salt,
            Iterations,
            HashAlgorithmName.SHA256,
            KeySizeBytes);
        // however, it must be noted that bcrypt is not an option unless max password length is changed in the app layer
        // as well, since bcrypt haves a 72 byte limit for its input excluding the salt

        return string.Join(
            SegmentDelimiter,
            Iterations,
            Convert.ToBase64String(salt),
            Convert.ToBase64String(hash));
    }

    public bool VerifyPassword(string password, string passwordHash)
    {
        if (string.IsNullOrWhiteSpace(password) || string.IsNullOrWhiteSpace(passwordHash))
            return false;

        string[] parts = passwordHash.Split(SegmentDelimiter);
        if (parts.Length != 3)
            return false;

        if (!int.TryParse(parts[0], out int iterations))
            return false;

        if (iterations < PasswordConstants.MinVerificationIterations || iterations > PasswordConstants.MaxVerificationIterations)
            return false;

        try
        {
            byte[] salt = Convert.FromBase64String(parts[1]);
            if (salt.Length < PasswordConstants.MinSaltByteLength)
                return false;
            byte[] expectedHash = Convert.FromBase64String(parts[2]);
            byte[] actualHash = Rfc2898DeriveBytes.Pbkdf2(
                password,
                salt,
                iterations,
                HashAlgorithmName.SHA256,
                expectedHash.Length);

            return CryptographicOperations.FixedTimeEquals(actualHash, expectedHash);
        }
        catch (FormatException)
        {
            return false;
        }
    }
}
