namespace KCC.Update_Promo_End_Date.Portal.Controllers
{
    using Enyim.Caching;
    using Enyim.Caching.Memcached;
    using KCC.Update_Promo_End_Date.Core;
    using KCC.Update_Promo_End_Date.Core.BusinessLogic;
    using KCC.Update_Promo_End_Date.Core.Model;
    using KCC.Update_Promo_End_Date.Portal.Models;
    using Newtonsoft.Json;
    using System;
    using System.Configuration;
    using System.Reflection;
    using System.Web;
    using System.Web.Mvc;

    public class LoginController : Controller
    {
        /// <summary>
        /// Information Details Model for Private Response
        /// </summary>
        private ResponseModel _response = new ResponseModel();
        
        public ActionResult Index()
        {
            var cookie = Request.Cookies[GeneralModel.CookieName];

            if (cookie != null && !string.IsNullOrWhiteSpace(cookie.Value))
            {
                try
                {
                    var cookieValidator = new CookieValidator();
                    if (cookieValidator.ValidateCookie(cookie.Value) == CookieStatus.IsValid)
                    {
                        return RedirectToAction("Index", "UPED");
                    }
                    else
                    {
                        cookie.Expires = DateTime.Now.AddDays(-1);
                        Response.Cookies.Add(cookie);
                    }
                }
                catch
                {
                    if (cookie != null)
                    {
                        cookie.Expires = DateTime.Now.AddDays(-1);
                        Response.Cookies.Add(cookie);
                    }
                }
            }

            return View();
        }


        public ActionResult Logout()
        {
            if (this.Request.Cookies[GeneralModel.CookieName] != null)
            {
                string reqCookie = this.Request.Cookies[GeneralModel.CookieName].Value;
                using (MemcachedClient memCached = new MemcachedClient())
                {
                    OracleConnection encryption = new OracleConnection();
                    ConnectionModel userCreds = new ConnectionModel();
                    userCreds = JsonConvert.DeserializeObject<ConnectionModel>(encryption.Decrypt(reqCookie));

                    CookieValidator cookieValidator = new CookieValidator();

                    if (cookieValidator.ValidateCookie(reqCookie) == CookieStatus.IsValid)
                        memCached.Remove(GeneralModel.CookieName + "_" + userCreds.UserId);
                }
            }

            return RedirectToRoute(new { controller = "Login", action = "Index" });
        }

        [HttpPost]
        public JsonResult CheckUserCredentials(string username, string password)
        {
            using (MemcachedClient client = new MemcachedClient())
            {
                User user = new User();
                string currentDate = DateTime.UtcNow.ToString("o"); // ISO 8601

                this._response = user.GetUserByCredentials(username, password);

                if (this._response.Status == 1)
                {
                    var userData = JsonConvert.DeserializeObject<UserModel>(JsonConvert.SerializeObject(this._response.Data));
                    
                    string cookieKey = GeneralModel.CookieName + "_" + userData.userId;
                    client.Store(StoreMode.Set, cookieKey, currentDate);
                    
                    var cookieData = new ConnectionModel
                    {
                        UserId = userData.userId,
                        Username = userData.UserName,
                        TimeStamp = currentDate
                    };

                    // Encrypt the full ConnectionModel
                    OracleConnection encryption = new OracleConnection();
                    string encryptedCookie = encryption.Encrypt(JsonConvert.SerializeObject(cookieData));

                    // Set the cookie
                    HttpCookie cookie = new HttpCookie(GeneralModel.CookieName, encryptedCookie)
                    {
                        Expires = DateTime.Now.AddHours(14),
                        HttpOnly = true,
                        Secure = true
                    };
                    Response.Cookies.Add(cookie);

                    // Return the redirect URL
                    dynamic response = new
                    {
                        Status = this._response.Status,
                        Message = this._response.Message,
                        Data = userData,
                        RedirectUrl = Url.Action("Index", "UPED")
                    };

                    return Json(response, JsonRequestBehavior.AllowGet);
                }

                return Json(new
                {
                    Status = this._response.Status,
                    Message = this._response.Message
                }, JsonRequestBehavior.AllowGet);
            }
        }
        
    }
}