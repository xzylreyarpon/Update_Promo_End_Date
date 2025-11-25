namespace KCC.Update_Promo_End_Date.Portal.Models
{
    using System;
    using Enyim.Caching;
    using System.Configuration;
    using Core.Model;
    using Newtonsoft.Json;
    using Core;
    using Microsoft.Ajax.Utilities;

    public class CookieValidator
    {
        /// <summary>
        /// Validate Cookie Status
        /// </summary>
        /// <param name="requestCookie">Value of Request Cookie</param>
        /// <returns>Returns Cookie Status</returns>
        
        public CookieStatus ValidateCookie(string requestCookie)
        {
            if (string.IsNullOrWhiteSpace(requestCookie))
            {
                return CookieStatus.IsNull;
            }

            // Decrypt and validate
            try
            {
                OracleConnection encryption = new OracleConnection();
                string decrypted = encryption.Decrypt(requestCookie);
                var model = JsonConvert.DeserializeObject<ConnectionModel>(decrypted);

                if (model != null && model.UserId > 0)
                {
                    using (MemcachedClient memCached = new MemcachedClient())
                    {
                        string cacheTimeStamp = memCached.Get<string>(GeneralModel.CookieName + "_" + model.UserId);
                        if (!string.IsNullOrEmpty(cacheTimeStamp))
                        {
                            DateTime reqTimeStamp = Convert.ToDateTime(model.TimeStamp);
                            DateTime cacheTime = Convert.ToDateTime(cacheTimeStamp);

                            // Allow up to 5 minutes difference (adjust as needed)
                            if (Math.Abs((reqTimeStamp - cacheTime).TotalMinutes) < 1)
                            {
                                return CookieStatus.IsValid;
                            }
                            else
                            {
                                return CookieStatus.IsExpired;
                            }

                        }
                        return CookieStatus.IsNull;
                    }
                }
            }
            catch
            {
                return CookieStatus.IsInvalid;
            }

            return CookieStatus.IsInvalid;
        }

    }
}
