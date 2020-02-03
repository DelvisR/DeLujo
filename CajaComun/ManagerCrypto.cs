using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;

namespace CajaComun
{
    public class KeyPairPaths
    {
        public string PublicKeyPath { get; set; }
        public string PrivateKeyPath { get; set; }
    }

    public class DataSign
    {
        public string Sign { get; set; }
        public string Data { get; set; }
    }

    public enum SerialState
    {
        Unpaid = 1,
        Paid = 2,
        Canceled = 3
    }

    public class Serial
    {
        public SerialState State { get; set; }
        public string SerialTypeName { get; set; }
        public string Entity { get; set; }
        public string EntityReupCode { get; set; }
        public string OwnerName { get; set; }
        public string OwnerEmail { get; set; }
        public string[] SToken { get; set; }
        public DateTime StartDate { get; set; }
        public int Years { get; set; }
        public int ExtentionDays { get; set; }
        public string Modules { get; set; }
    }

    public static class ManagerCrypto
    {
        public static KeyPairPaths CreateKeyPairs(string sufijo = "DeLujo")
        {
            var cspParams = new CspParameters
            {
                ProviderType = 1,
                KeyContainerName = "DeLujoKeys",
                Flags = CspProviderFlags.UseMachineKeyStore,
                ProviderName = "Microsoft Strong Cryptographic Provider"
            };
            var rsa = new RSACryptoServiceProvider(4096, cspParams) {PersistKeyInCsp = false};
            const string keyDirs = "Keys";
            sufijo = (string.IsNullOrEmpty(sufijo) ? Guid.NewGuid().ToString().Replace("-", "") : sufijo);
            var privateKeyFileName = "PrivateKey-" + sufijo + ".key";
            var privateKeyFilePath = string.Join("/", keyDirs, privateKeyFileName);
            var publicKeyFileName = "PublicKey-" + sufijo + ".pub";
            var publicKeyFilePath = string.Join("/", keyDirs, publicKeyFileName);
            File.WriteAllText(privateKeyFilePath, rsa.ToXmlString(true));
            File.WriteAllText(publicKeyFilePath, rsa.ToXmlString(false));
            return new KeyPairPaths { PrivateKeyPath = privateKeyFilePath, PublicKeyPath = publicKeyFilePath };
        }

        public static DataSign EncryptAndSign(string text, string privateKeyPathToSign, string publicKeyPathEncrypt)
        {
            var publicKeyEncrypt = new RSACryptoServiceProvider { PersistKeyInCsp = false };
            publicKeyEncrypt.FromXmlString(File.ReadAllText(publicKeyPathEncrypt));

            var data = Encoding.UTF8.GetBytes(text);
            var dataEncrypted = publicKeyEncrypt.Encrypt(data, false);
            var dataEncryptedString = Convert.ToBase64String(dataEncrypted);

            var publicKeySign = new RSACryptoServiceProvider { PersistKeyInCsp = false };
            publicKeySign.FromXmlString(File.ReadAllText(privateKeyPathToSign));
            var signatureString = Convert.ToBase64String(publicKeySign.SignData(dataEncrypted, CryptoConfig.CreateFromName("SHA256")));

            return new DataSign
            {
                Sign = signatureString,
                Data = dataEncryptedString
            };
        }

        public static string CheckSignAndDecrypt(DataSign dataSign, string privateKey, string publicKey)
        {
            var privateKeyCm = new RSACryptoServiceProvider { PersistKeyInCsp = false };
            privateKeyCm.FromXmlString(publicKey);
            var dataEncrypted = Convert.FromBase64String(dataSign.Data);
            var isValid = privateKeyCm.VerifyData(dataEncrypted,
                CryptoConfig.CreateFromName("SHA256"), Convert.FromBase64String(dataSign.Sign));
            if (!isValid) throw new Exception("El dato fue violado.");
            var keyPairExterno = new RSACryptoServiceProvider { PersistKeyInCsp = false };
            keyPairExterno.FromXmlString(privateKey);
            var decrypted = keyPairExterno.Decrypt(dataEncrypted, false);
            return Encoding.UTF8.GetString(decrypted);

        }
    }
}
