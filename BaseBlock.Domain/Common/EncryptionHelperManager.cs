using System.IO;
using System.Security.Cryptography;

namespace DailyTracker.Base.Domain;

public record KeyIVPair(byte[] Key, byte[] IV);
public record UnwrappedArray(byte[] Key, byte[] IV, byte[] UnWrappedArray) : KeyIVPair(Key,IV);

public static partial class HelperMethods
{
    public static bool ValidateRfcDerivedEncrypt(string toValidate, byte[] Expected)
    {
        var tempKeyIvUnwrappedBuffer = GetDecryptKeyIV(Expected);

        var result = RfcDerivedEncrypt(toValidate, tempKeyIvUnwrappedBuffer);

        return result.SequenceEqual(tempKeyIvUnwrappedBuffer.UnWrappedArray);
    }

    public static byte[] RfcDerivedEncrypt(string password,KeyIVPair keyIVPair = null)
    {
        var passwordArray = Encoding.UTF8.GetBytes(password);
        
        (var Key, var IV) = GetKeyIV(keyIVPair);
        
        var encrypted = Rfc2898DeriveBytes.Pbkdf2(passwordArray, Key, 1000,HashAlgorithmName.SHA256,passwordArray.Length + 8);

        if (keyIVPair != null)
            return encrypted;

        return InsertKeyIv(encrypted, Key, IV);
    }

    public static async Task<byte[]> TopEncrypt(string plainText, KeyIVPair KeyIV = null)
    {
        return await AesEncrypt(strEncrypt(plainText),KeyIV).ConfigureAwait(false);
    }

    public static async  Task<byte[]> AesEncrypt(string plainText, KeyIVPair KeyIV = null)
    {
        try
        {
            byte[] encrypted = null;
            (var Key, var IV) = GetKeyIV(KeyIV);

            using (var AesCrypto = Aes.Create())
            {
                AesCrypto.Mode = CipherMode.CBC;
                AesCrypto.KeySize = 256;
                AesCrypto.Padding = PaddingMode.ISO10126;

                (var fKey, var fIV) = GetAesKeyIV(Key, IV);
                var encryptor = AesCrypto.CreateEncryptor(fKey, fIV);

                using var ms = new MemoryStream();
                using var cs = new CryptoStream(ms, encryptor, CryptoStreamMode.Write);
                using (var sw = new StreamWriter(cs))
                {
                    var sfs = plainText;
                    await sw.WriteAsync(sfs).ConfigureAwait(false);
                }
                encrypted = ms.ToArray();
            }

            if (KeyIV != null)
            {
                return encrypted;
            }

            return InsertKeyIv(encrypted, Key, IV);
        }
        catch (Exception) { return Encoding.UTF8.GetBytes("فشل التشفير"); }
    }

    private static byte[] InsertKeyIv(byte[] encrypted, byte[] Key, byte[] IV)
    {
        var encryptMultiplayer = (byte)GetRandomInt(8, Math.Min(256 / Key.Length, 256 / IV.Length));

        var toReturn = new byte[encrypted.Length + Key.Length + IV.Length + 2];
        encrypted.CopyTo(toReturn, IV.Length + 1);

        toReturn[0] = (byte)(Key.Length * encryptMultiplayer);
        Key.CopyTo(toReturn, toReturn.Length - Key.Length);

        toReturn[toReturn.Length - Key.Length - 1] = (byte)(IV.Length * encryptMultiplayer);
        IV.CopyTo(toReturn, 1);

        var finalReturn = new byte[toReturn.Length + 1];
        var position = (int)Math.Floor((decimal)toReturn.Length / 2);
        finalReturn[position] = encryptMultiplayer;

        Array.Copy(toReturn, 0, finalReturn, 0, position);
        Array.Copy(toReturn, position, finalReturn, position + 1, toReturn.Length - position);

        return finalReturn;
    }

    public static KeyIVPair GetKeyIV(KeyIVPair KeyIV)
    {
        if (KeyIV != null && KeyIV.Key != null && KeyIV.IV != null)
            return KeyIV;

        var Key = new byte[Convert.ToByte(GetRandomInt(20, 32))];
        RandomNumberGenerator.Fill(Key);

        var IV = new byte[Convert.ToByte(GetRandomInt(20, 32))];
        RandomNumberGenerator.Fill(IV);

        return new KeyIVPair(Key, IV);
    }

    public static (byte[], byte[]) GetAesKeyIV(byte[] Key, byte[] IV)
    {
        var fKey = new byte[32];
        var fIV = new byte[16];

        for (var fCount = 0; fCount < 16; fCount++)
        {
            fKey[fCount] = Key[fCount % Key.Length];
            fIV[fCount] = IV[fCount % IV.Length];
        }

        for (var fCount = 16; fCount < 32; fCount++)
            fKey[fCount] = Key[fCount % Key.Length];

        return (fKey, fIV);
    }

    public static async Task<string> AesDecrypt(byte[] cipherText, Tuple<byte[], byte[]> KeyIV = null)
    {
        if (cipherText == null)
            return "";

        try
        {
            var toDecrypt = cipherText;
            byte[] Key = null;
            byte[] IV = null;
            string plaintext = null;

            if (KeyIV == null)
            {
                var _unwrapped = GetDecryptKeyIV(cipherText);
                Key = _unwrapped.Key;
                IV = _unwrapped.IV;
                toDecrypt = _unwrapped.UnWrappedArray;
            }
            else
            {
                Key = KeyIV.Item1;
                IV = KeyIV.Item2;
            }

            using var AesCrypto = Aes.Create();
            AesCrypto.Mode = CipherMode.CBC;
            AesCrypto.KeySize = 256;
            AesCrypto.Padding = PaddingMode.ISO10126;

            (var fKey, var fIV) = GetAesKeyIV(Key, IV);
            var decryptor = AesCrypto.CreateDecryptor(fKey, fIV);

            using (var ms = new MemoryStream(toDecrypt))
            using (var cs = new CryptoStream(ms, decryptor, CryptoStreamMode.Read))
            using (var reader = new StreamReader(cs))
            {
                plaintext = await reader.ReadToEndAsync().ConfigureAwait(false);
            }

            return plaintext;
        }
        catch (Exception) { return Encoding.Unicode.GetString(cipherText); }
    }

    public static async Task<string> Decrypt(byte[] cipherText, Tuple<byte[], byte[]> KeyIV = null)
    {
        return strDecrypt(await AesDecrypt(cipherText, KeyIV).ConfigureAwait(false));
    }

    public static UnwrappedArray GetDecryptKeyIV(byte[] cipherText)
    {
        var index = cipherText.Length % 2 == 0 ? cipherText.Length / 2 - 1 : cipherText.Length / 2;
        var encryptMultiplayer = cipherText[index];
        var tempCipher = new byte[cipherText.Length - 1];
        
        Array.Copy(cipherText, 0, tempCipher, 0, index);
        Array.Copy(cipherText, index + 1, tempCipher, index, tempCipher.Length - index);

        var keyLength = (byte)(tempCipher[0] / encryptMultiplayer);
        var ivLength = (byte)(tempCipher[tempCipher.Length - keyLength - 1] / encryptMultiplayer);
        
        var Key = new byte[keyLength];
        var IV = new byte[ivLength];

        Array.Copy(tempCipher, tempCipher.Length - keyLength, Key, 0, keyLength);
        Array.Copy(tempCipher, 1, IV, 0, ivLength);

        var toDecrypt = new byte[tempCipher.Length - keyLength - ivLength - 2];
        Array.Copy(tempCipher, ivLength + 1, toDecrypt, 0, toDecrypt.Length);

        return new UnwrappedArray(Key, IV,toDecrypt);
    }

    public static int GetRandomInt(int min, int max) => new Random(Guid.NewGuid().GetHashCode()).Next(min, max);
    public static string strEncrypt(string plainText,int encryptMultiplier = 0)
    {
        var encryptedText = new StringBuilder();
        encryptMultiplier = encryptMultiplier == 0 ? GetRandomInt(1, 256) : encryptMultiplier;
        var textBytes = Encoding.Unicode.GetBytes(plainText);
        foreach (var byt in textBytes)
            SB_Insert(encryptedText, byt, "x4");
        SB_Insert(encryptedText, encryptMultiplier, "x2", (int)Math.Floor((decimal)encryptedText.Length / 2));
        return encryptedText.ToString();
    }
    static void SB_Insert(StringBuilder stringBuilder, int toEncrypt, string stringFormat, int? index = null)
    {
        stringFormat = GetRandomInt(1, 100) % 2 == 0 ? stringFormat.ToLower() : stringFormat.ToUpper();
        if (index.HasValue) stringBuilder.Insert(index.Value, toEncrypt.ToString(stringFormat));
        else stringBuilder.Append(toEncrypt.ToString(stringFormat));
    }
    public static string strDecrypt(string encryptedText)
    {
        if (string.IsNullOrWhiteSpace(encryptedText))
        {
            return encryptedText;
        }

        var index = (int)Math.Floor((decimal)encryptedText.Length / 4) * 2;
        var OriginalByte = new byte[index / 2];
        var encryptMultiplier = FromHex(encryptedText.Substring(index, 2));
        encryptedText = encryptedText.Remove(index, 2);
        
        for (var ind = 0; ind < encryptedText.Length - 3; ind += 4)
        {
            OriginalByte[ind / 4] = (byte)FromHex(encryptedText.Substring(ind, 4));
        }

        return Encoding.Unicode.GetString(OriginalByte);
    }
    public static int FromHex(string Hex) => int.Parse(Hex.ToUpper(), System.Globalization.NumberStyles.HexNumber);
}
