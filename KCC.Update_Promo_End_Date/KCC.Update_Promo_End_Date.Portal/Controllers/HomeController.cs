namespace KCC.Update_Promo_End_Date.Portal.Controllers
{
    using Enyim.Caching;
    using Enyim.Caching.Memcached;
    using KCC.Update_Promo_End_Date.Core;
    using KCC.Update_Promo_End_Date.Core.BusinessLogic;
    using KCC.Update_Promo_End_Date.Core.Model;
    using Newtonsoft.Json;
    using Portal.Models;
    using System;
    using System.Collections.Generic;
    using System.Configuration;
    using System.Data;
    using System.Linq;
    using System.Web;
    using System.Web.Configuration;
    using System.Web.Mvc;

    [ViewModuleFilter]
    public class HomeController : Controller
    {
        /// <summary>
		/// Private Response Model
		/// </summary>
		private ResponseModel _response = new ResponseModel();

        /// <summary>
        /// Model containing connection details
        /// </summary>
        private ConnectionModel _connectionModel = new ConnectionModel();

        /// <summary>
        /// Private datatable
        /// </summary>
        private DataTable data = new DataTable();

        //[AuthorizeCookie]
        //public ActionResult Index()
        //{
        //    try
        //    {
        //        string cookieName = ConfigurationManager.AppSettings["AppName"] + "_Token";
        //        var userCookie = Request.Cookies[GeneralModel.CookieName];

        //        if (userCookie == null || string.IsNullOrEmpty(userCookie.Value))
        //        {
        //            return RedirectToAction("Index", "Login");
        //        }

        //        this._connectionModel.Key = userCookie.Value;

        //        User user = new User();
        //        this._response = user.GetUserByCredentials("", "", DateTime.Now.ToString());

        //        dynamic userData = this._response.Data;
        //        ViewBag.UserName = userData.userName; // Or use userName, firstName, etc.
        //    }
        //    catch (Exception ex)
        //    {
        //        // log exception
        //        return RedirectToAction("Index", "Login");
        //    }

        //    return View(); // Render Home/Index.cshtml
        //}
        [AuthorizeCookie]
        public ActionResult Index()
        {
            try
            {
                string cookieName = GeneralModel.CookieName;
                var userCookie = Request.Cookies[cookieName];

                if (userCookie == null || string.IsNullOrEmpty(userCookie.Value))
                {
                    return RedirectToAction("Index", "Login");
                }

                // 🔐 Decrypt and get user info
                OracleConnection encryption = new OracleConnection();
                string decrypted = encryption.Decrypt(userCookie.Value);
                ConnectionModel connection = JsonConvert.DeserializeObject<ConnectionModel>(decrypted);

                // 🎯 Use decrypted info
                ViewBag.UserName = connection.Username;
            }
            catch
            {
                return RedirectToAction("Index", "Login");
            }

            return View(); // Home/Index.cshtml
        }


        [AuthorizeCookie, HttpPost]
        public ActionResult AjaxRequest()
        {
            return Json(new { status = 1 });
        }
    }
}