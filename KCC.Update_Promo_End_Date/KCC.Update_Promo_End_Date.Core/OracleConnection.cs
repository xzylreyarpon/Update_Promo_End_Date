namespace KCC.Update_Promo_End_Date.Core
{
    using KCC.Update_Promo_End_Date.Core.Model;
    using KCC.MIS.Core.ConHelper.ManagedOracle;
    using Newtonsoft.Json;
    using System;
    using System.Configuration;
    using System.Security.Cryptography;
    using System.Text;

    /// <summary>
    /// Oracle Connection for Credential Access
    /// </summary>
    public class OracleConnection
    {
        /// <summary>
        /// Initialization of Connection Model
        /// </summary>
        private ConnectionModel _connectionModel = new ConnectionModel();

        #region "Initialize Oracle Connection"

        /// <summary>
        /// Initializes a new instance of the <see cref="OracleConnection"/> class
        /// </summary>
        public OracleConnection()
        {
            this.Cmd = this.BaseInitialize();
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="OracleConnection"/> class
        /// </summary>
        /// <param name="username">Username Credential of the User</param>
        /// <param name="password">Password Credential of the User</param>
        public OracleConnection(string username, string password)
        {
            this._connectionModel.Username = username;
            this._connectionModel.Password = password;

            this.Cmd = this.Initialize(this._connectionModel);
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="OracleConnection"/> class
        /// </summary>
        /// <param name="credits">Connection Model of the User Details[UserId, Username, Password]</param>
        public OracleConnection(ConnectionModel credits)
        {
            string key = string.Empty;
            key = this.Decrypt(credits.Key);

            ConnectionModel connectModel = JsonConvert.DeserializeObject<ConnectionModel>(key);
            credits.UserId = connectModel.UserId;
            credits.Username = connectModel.Username;
            credits.OrganizationId = connectModel.OrganizationId;
            credits.Password = this.Decrypt(connectModel.DBPassword);

            this.UserId = credits.UserId;
            this.UserName = credits.Username;
            this.OrganizationId = credits.OrganizationId;
            this.Password = credits.Password;
            this.Cmd = this.Initialize(credits);
        }

        #endregion "Initialize Oracle Connection"

        /// <summary>
        /// Gets or sets ID for User Credentials
        /// </summary>
        public int UserId { get; set; }

        /// <summary>
        /// Gets or sets Organization Id
        /// </summary>
        public int OrganizationId { get; set; }

        /// <summary>
        /// Gets or sets Username for User Credentials
        /// </summary>
        public string UserName { get; set; }

        /// <summary>
        /// Gets or sets Password for User Credentials
        /// </summary>
        public string Password { get; set; }

        /// <summary>
        /// Gets or sets Oracle Command Connection
        /// </summary>
        public CommandOracle Cmd { get; set; }

        #region "User Credentials"

        /// <summary>
        /// Gets the User Credentials using the Encrypted Key
        /// </summary>
        /// <param name="credits">Connection Model of the User Details[UserId, Username, Password]</param>
        /// <returns>Returns Connection Model Credential Detials</returns>
        public ConnectionModel GetKeyDetails(ConnectionModel credits)
        {
            string key = string.Empty;
            key = this.Decrypt(credits.Key);

            ConnectionModel connectModel = JsonConvert.DeserializeObject<ConnectionModel>(key);
            credits.UserId = connectModel.UserId;
            credits.Username = connectModel.Username;
            credits.Password = this.Decrypt(connectModel.DBPassword);

            return credits;
        }

        #endregion "User Credentials"

        #region "Initialize and Base Initialize"

        /// <summary>
        /// Initialized Connection in Command Oracle
        /// </summary>
        /// <param name="connection">Connection Model Details[Username and Password]</param>
        /// <returns>Returns Command Oracle for Connection</returns>
        public CommandOracle Initialize(ConnectionModel connection)
        {
            ConnectionModel.Host = ConfigurationManager.AppSettings["IPAddress"];
            ConnectionModel.Port = ConfigurationManager.AppSettings["Port"];
            ConnectionModel.Catalog = ConfigurationManager.AppSettings["Catalog"];
            ConnectionModel.Schema = ConfigurationManager.AppSettings["SchemaName"];

            this.Cmd = new CommandOracle(ConnectionModel.Host, ConnectionModel.Port, connection.Username, connection.Password, ConnectionModel.Catalog);
            return this.Cmd;
        }

        /// <summary>
        /// Base Initialization of Command Oracle
        /// </summary>
        /// <returns>Returns Command Oracle for Connection</returns>
        public CommandOracle BaseInitialize()
        {
            string username = ConfigurationManager.AppSettings["Username"];
            string password = ConfigurationManager.AppSettings["Password"];
            ConnectionModel.Schema = ConfigurationManager.AppSettings["SchemaName"];
            ConnectionModel.Catalog = ConfigurationManager.AppSettings["Catalog"];
            CommandOracle cmd;
            cmd = new CommandOracle(ConfigurationManager.AppSettings["IPAddress"], ConfigurationManager.AppSettings["Port"], username, password, ConfigurationManager.AppSettings["Catalog"]);
            return cmd;
        }

        #endregion "Initialize and Base Initialize"

        #region "Encrypt and Decrypt"

        /// <summary>
        /// Encrypt JSON Object String
        /// Modify WebConfig add the following: AppName Setting and Assignned Value
        /// </summary>
        /// <param name="toEncrypt">String to Encrypt</param>
        /// <returns>Returns Encrypted text based on Application Name</returns>
        public string Encrypt(string toEncrypt)
        {
            byte[] keyArray;
            byte[] toEncryptArray = UTF8Encoding.UTF8.GetBytes(toEncrypt);

            System.Configuration.AppSettingsReader settingsReader = new AppSettingsReader();
            string key = (string)settingsReader.GetValue("AppName", typeof(string));

            MD5CryptoServiceProvider hashmd5 = new MD5CryptoServiceProvider();
            keyArray = hashmd5.ComputeHash(UTF8Encoding.UTF8.GetBytes(key));
            hashmd5.Clear();

            TripleDESCryptoServiceProvider tdes = new TripleDESCryptoServiceProvider();
            tdes.Key = keyArray;
            tdes.Mode = CipherMode.ECB;
            tdes.Padding = PaddingMode.PKCS7;
            ICryptoTransform cryptoTransfrom = tdes.CreateEncryptor();
            byte[] resultArray = cryptoTransfrom.TransformFinalBlock(toEncryptArray, 0, toEncryptArray.Length);
            tdes.Clear();
            return Convert.ToBase64String(resultArray, 0, resultArray.Length);
        }

        /// <summary>
        /// Decrypt Data based on Application Configuration Name
        /// </summary>
        /// <param name="cipherString">Encrypted String Values</param>
        /// <returns>Returns Non-Encrypted String</returns>
        public string Decrypt(string cipherString)
        {
            if (string.IsNullOrEmpty(cipherString))
                return null;

            byte[] keyArray;
            byte[] toEncryptArray = Convert.FromBase64String(cipherString);

            System.Configuration.AppSettingsReader settingsReader = new AppSettingsReader();
            string key = (string)settingsReader.GetValue("AppName", typeof(string));
            MD5CryptoServiceProvider hashmd5 = new MD5CryptoServiceProvider();
            keyArray = hashmd5.ComputeHash(UTF8Encoding.UTF8.GetBytes(key));
            hashmd5.Clear();

            TripleDESCryptoServiceProvider desEncryp = new TripleDESCryptoServiceProvider();
            desEncryp.Key = keyArray;
            desEncryp.Mode = CipherMode.ECB;
            desEncryp.Padding = PaddingMode.PKCS7;

            ICryptoTransform cryptoTransform = desEncryp.CreateDecryptor();
            byte[] resultArray = cryptoTransform.TransformFinalBlock(toEncryptArray, 0, toEncryptArray.Length);
            desEncryp.Clear();
            return UTF8Encoding.UTF8.GetString(resultArray);
        }



        #endregion "Encrypt and Decrypt"

        #region "Encrypt and Decrypt"

        /// <summary>
        /// Clears database sessions
        /// </summary>
        public void ClearSessions()
        {
            try
            {
                Oracle.DataAccess.Client.OracleConnection.ClearAllPools();
            }
            catch
            {
                throw;
            }

            try
            {
                Oracle.ManagedDataAccess.Client.OracleConnection.ClearAllPools();
            }
            catch
            {
                throw;
            }
        }

        #endregion "Encrypt and Decrypt"
    }
}