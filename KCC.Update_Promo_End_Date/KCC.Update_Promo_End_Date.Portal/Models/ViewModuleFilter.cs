namespace KCC.Update_Promo_End_Date.Portal.Models
{
    using Core.BusinessLogic;
    using Core.Model;
    using System.Configuration;
    using System.Data;
    using System.Web.Mvc;

    /// <summary>
    /// View Module Filter
    /// </summary>
    public class ViewModuleFilter : ActionFilterAttribute
    {
        /// <summary>
        /// Declaration of Connection Model Credential
        /// </summary>
        private ConnectionModel _credits = new ConnectionModel();

        /// <summary>
        /// Information Details Model for Private Response
        /// </summary>
        private ResponseModel _response = new ResponseModel();

        /// <summary>
        /// On Result Executing
        /// </summary>
        /// <param name="filterContext">Result Executing Context</param>
        public override void OnResultExecuting(ResultExecutingContext filterContext)
        {
            ObjectConversion convert = new ObjectConversion();
            UserAccess userAccess = new UserAccess();

            if (filterContext.HttpContext.Request.Cookies[GeneralModel.CookieName] != null)
            {
                string requestKey = filterContext.HttpContext.Request.Cookies[GeneralModel.CookieName].Value;

                this._credits.Key = requestKey;
                this._response = userAccess.GetUserModules(this._credits);

                filterContext.Controller.ViewBag.Username = this._credits.Username;

                if (this._response?.Data != null)
                {
                    DataTable modules = convert.ConvertObject(this._response.Data);
                    filterContext.Controller.ViewBag.ModuleList = modules;

                    // Removed MODULE_PAGE match
                    string controller = filterContext.RouteData.Values["controller"].ToString();
                    string action = filterContext.RouteData.Values["action"].ToString();

                    // Set ViewBag.Title manually or default
                    filterContext.Controller.ViewBag.Title = $"{controller} - {action}";
                }
                else
                {
                    filterContext.Controller.ViewBag.ModuleList = null;
                }
            }
        }

    }
}