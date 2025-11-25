namespace KCC.Update_Promo_End_Date.Portal.Controllers
{
    using Enyim.Caching;
    using Enyim.Caching.Memcached;
    using KCC.Update_Promo_End_Date.Portal.Models;
    using KCC.Update_Promo_End_Date.Core.BusinessLogic;
    using KCC.Update_Promo_End_Date.Core.Model;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Web;
    using System.Web.Configuration;
    using System.Data;
    using System.Web.Mvc;
    using Newtonsoft.Json;
    using KCC.Update_Promo_End_Date.Core;
    using System.Text.RegularExpressions;
    using System.Threading.Tasks;

    [ViewModuleFilter]
    public class UPEDController : Controller
    {
        private KCC.Update_Promo_End_Date.Core.BusinessLogic.Uped _uped = new Core.BusinessLogic.Uped();
        // GET: UPED
        [AuthorizeCookie]
        public ActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public ActionResult ValidResults(List<string> ids)
        {
            var connection = GetConnection();
            var model = new List<UpedModel>();

            foreach (var id in ids)
            {
                var response = _uped.ReadPromoById(connection, id);
                if (response.Status == 1)
                {
                    var dt = JsonConvert.DeserializeObject<DataTable>(response.Data.ToString());
                    if (dt.Rows.Count > 0)
                    {
                        var row = dt.Rows[0];
                        model.Add(new UpedModel
                        {
                            PromoDisplayId = row["PROMO_DISPLAY_ID"]?.ToString(),
                            PromoId = row["PROMO_ID"]?.ToString(),
                            Description = row["DESCRIPTION"]?.ToString(),
                            StartDate = Convert.ToDateTime(row["START_DATE"]),
                            NewEndDate = Convert.ToDateTime(row["END_DATE"]),
                        });
                    }
                }
            }

            return View("ValidResults", model);
        }

        [HttpPost]
        [ValidateInput(false)]
        public ActionResult RenderPromoCards(List<string> ids)
        {
            var connection = GetConnection();
            var model = new List<UpedModel>();

            foreach (var id in ids)
            {
                var response = _uped.ReadPromoById(connection, id);
                if (response.Status == 1)
                {
                    var dt = JsonConvert.DeserializeObject<DataTable>(response.Data.ToString());
                    if (dt.Rows.Count > 0)
                    {
                        var row = dt.Rows[0];
                        model.Add(new UpedModel
                        {
                            PromoDisplayId = row["PROMO_DISPLAY_ID"]?.ToString(),
                            PromoId = row["PROMO_ID"]?.ToString(),
                            Description = row["DESCRIPTION"]?.ToString(),
                            StartDate = Convert.ToDateTime(row["START_DATE"]),
                            NewEndDate = Convert.ToDateTime(row["END_DATE"])
                        });
                    }
                }
            }

            return PartialView("_PromoCards", model); // This partial must exist
        }

        private ConnectionModel GetConnection()
        {
            ConnectionModel.Host = WebConfigurationManager.AppSettings["IPAddress"];
            ConnectionModel.Port = WebConfigurationManager.AppSettings["Port"];
            ConnectionModel.Catalog = WebConfigurationManager.AppSettings["Catalog"];
            ConnectionModel.Schema = WebConfigurationManager.AppSettings["SchemaName"];

            if (string.IsNullOrWhiteSpace(ConnectionModel.Schema))
            {
                throw new Exception("SchemaName in Web.config is null or empty at runtime.");
            }

            return new ConnectionModel
            {
                Username = WebConfigurationManager.AppSettings["Username"],
                Password = WebConfigurationManager.AppSettings["Password"]
            };
        }

        [HttpPost]
        public JsonResult UpdateEndDate(UpedModel update)
        {
            try
            {
                var connection = GetConnection();
                var processedBy = User.Identity?.Name ?? "UnknownUser";
                update.ProcessedBy = processedBy;

                string promoDisplayId = update.PromoDisplayId != null ? update.PromoDisplayId.ToString() : null;
                Console.WriteLine($"[2025-07-25 12:38 PM PST] Single Update: PromoDisplayId={promoDisplayId}, TicketNo={update.TicketNo}, NewEndDate={update.NewEndDate}");

                // Validate PromoDisplayId
                if (string.IsNullOrWhiteSpace(promoDisplayId) || !Regex.IsMatch(promoDisplayId, @"^\d+$"))
                {
                    return Json(new { status = 2, message = $"Invalid PromoDisplayId: '{promoDisplayId ?? "null"}'" });
                }

                // Verify promo exists
                var promoCheck = _uped.ReadPromoById(connection, promoDisplayId); // ✅ This line is now safe
                if (promoCheck.Status != 1 || JsonConvert.DeserializeObject<DataTable>(promoCheck.Data as string).Rows.Count == 0)
                {
                    return Json(new { status = 2, message = $"Promo {promoDisplayId} not found in database." });
                }

                // Safe string casts
                string ticketNo = update.TicketNo?.ToString();
                string promoId = update.PromoId?.ToString();
                string processedBySafe = update.ProcessedBy?.ToString();

                var result = _uped.UpdatePromoEndDate(
                    connection,
                    promoDisplayId,
                    update.NewEndDate,
                    ticketNo,
                    promoId,
                    processedBySafe
                );

                if (result.Status == 1)
                {
                    var dataAccess = new KCC.Update_Promo_End_Date.Core.DataAccess.Uped(connection);
                    var emailResponse = dataAccess.TriggerAutoEmail(ticketNo);
                    if (emailResponse.Status != 1)
                    {
                        result.Message += $" Warning: Email notification failed: {emailResponse.Message}";
                    }
                }

                return Json(result);
            }
            catch (Exception ex)
            {
                return Json(new { status = 2, message = $"Single update failed: {ex.Message}" });
            }
        }

        [HttpPost]
        public JsonResult UpdateEndDatesBatch(List<UpedModel> updates)
        {
            var connection = GetConnection();
            var processedBy = User.Identity?.Name ?? "UnknownUser";

            // Ensure each update carries the processedBy info
            //updates.ForEach(u => u.ProcessedBy = processedBy);

            Console.WriteLine($"Batch Update: Updates={updates.Count}");

            var result = _uped.UpdatePromoEndDatesBatch(connection, updates);
            return Json(result);
        }

        [HttpPost]
        public ActionResult GetPromoById(PromoRequest model)
        {
            var connection = GetConnection();
            DataTable dt = null;

            if (!string.IsNullOrWhiteSpace(model.DisplayId))
            {
                var response = _uped.ReadPromoById(connection, model.DisplayId);
                if (response.Status == 1)
                    dt = JsonConvert.DeserializeObject<DataTable>(response.Data.ToString());
            }

            if ((dt == null || dt.Rows.Count == 0) && !string.IsNullOrWhiteSpace(model.PromoId))
            {
                var response = _uped.ReadPromoById(connection, model.PromoId);
                if (response.Status == 1)
                    dt = JsonConvert.DeserializeObject<DataTable>(response.Data.ToString());
            }

            if (dt == null || dt.Rows.Count == 0)
                return Content("<p class='text-danger'>Promo not found</p>");

            var promos = new List<UpedModel>();

            foreach (DataRow row in dt.Rows)
            {
                promos.Add(new UpedModel
                {
                    PromoDisplayId = row["PROMO_DISPLAY_ID"]?.ToString(),
                    PromoId = row["PROMO_ID"]?.ToString(),
                    Description = row["DESCRIPTION"]?.ToString(),
                    StartDate = Convert.ToDateTime(row["START_DATE"]),
                    NewEndDate = Convert.ToDateTime(row["END_DATE"]),
                    TicketNo = row.Table.Columns.Contains("TICKET_NO") ? row["TICKET_NO"]?.ToString() : null
                });
            }

            return PartialView("_PromoCards", promos);
        }

        public class PromoRequest
        {
            public string PromoId { get; set; }
            public string DisplayId { get; set; }
        }


        public class PromoActionModel
        {
            public int PromoDisplayId { get; set; }
        }

        [HttpGet]
        public JsonResult GetPromoById(string promoDisplayId)
        {
            try
            {
                var connection = GetConnection();
                var response = _uped.ReadPromoById(connection, promoDisplayId);

                if (response.Status == 1)
                {
                    var dt = JsonConvert.DeserializeObject<DataTable>(response.Data.ToString());
                    if (dt.Rows.Count > 0)
                    {
                        var row = dt.Rows[0];
                        return Json(new
                        {
                            status = 1,
                            data = new
                            {
                                PromoDisplayId = row["PROMO_DISPLAY_ID"]?.ToString(),
                                PromoId = row["PROMO_ID"]?.ToString(),
                                //Name = row["NAME"]?.ToString(),
                                Description = row["DESCRIPTION"]?.ToString(),
                                StartDate = Convert.ToDateTime(row["START_DATE"]).ToString("yyyy-MM-dd"),
                                EndDate = Convert.ToDateTime(row["END_DATE"]).ToString("yyyy-MM-dd"),
                                //IsActive = Convert.ToDateTime(row["END_DATE"]) >= DateTime.Today
                            }
                        }, JsonRequestBehavior.AllowGet);
                    }
                }
                return Json(new { status = 0, message = response.Message ?? "Promo not found" }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { status = 0, message = "Error fetching promo", error = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpPost]
        public JsonResult GetMultiplePromos(List<string> promoDisplayIds)
        {
            try
            {
                var connection = GetConnection();
                var promos = new List<object>();

                foreach (var id in promoDisplayIds)
                {
                    var response = _uped.ReadPromoById(connection, id);
                    if (response.Status == 1)
                    {
                        var dt = JsonConvert.DeserializeObject<DataTable>(response.Data.ToString());
                        if (dt.Rows.Count > 0)
                        {
                            var row = dt.Rows[0];
                            promos.Add(new
                            {
                                PromoDisplayId = row["PROMO_DISPLAY_ID"]?.ToString(),
                                PromoId = row["PROMO_ID"]?.ToString(),
                                Description = row["DESCRIPTION"]?.ToString(),
                                StartDate = Convert.ToDateTime(row["START_DATE"]).ToString("yyyy-MM-dd"),
                                EndDate = Convert.ToDateTime(row["END_DATE"]).ToString("yyyy-MM-dd"),
                            });
                        }
                    }
                }

                return Json(new { status = 1, data = promos });
            }
            catch (Exception ex)
            {
                return Json(new { status = 0, message = "Error fetching promos", error = ex.Message });
            }
        }

        [HttpPost]
        public JsonResult GetUPED()
        {
            try
            {
                var connection = GetConnection();
                var response = _uped.GetUPED(connection);

                if (response.Status == 1)
                {
                    var dt = JsonConvert.DeserializeObject<DataTable>(response.Data.ToString());

                    var recentItems = dt.AsEnumerable()
                        .Select(row => new {
                            TICKET_NO = row["TICKET_NO"]?.ToString(),
                            PROMO_DISPLAY_ID = row["PROMO_DISPLAY_ID"]?.ToString(),
                            PROMO_ID = row["PROMO_ID"]?.ToString(),
                            PROCESSED_DATE = row["PROCESSED_DATE"]?.ToString(),
                            PROCESSED_BY = row["PROCESSED_BY"]?.ToString(),
                            PREV_END_DATE = row["PREV_END_DATE"]?.ToString(),
                            NEW_END_DATE = row["NEW_END_DATE"]?.ToString()
                        })
                        /*.Take(10)*/ // or any count you want
                        .ToList();

                    return Json(new
                    {
                        status = 1,
                        recentItems = recentItems,
                        totalCount = dt.Rows.Count
                    });
                }

                return Json(new { status = 0, message = "No records found" });
            }
            catch (Exception ex)
            {
                return Json(new { status = 0, message = "Error", error = ex.Message });
            }
        }

        [HttpPost]
        public JsonResult Ping()
        {
            try
            {
                var connection = GetConnection();
                var response = _uped.GetUPED(connection);

                if (response.Status == 1)
                {
                    var dt = JsonConvert.DeserializeObject<DataTable>(response.Data.ToString());

                    var recentItems = dt.AsEnumerable()
                        .Select(row => new {
                            TICKET_NO = row["TICKET_NO"]?.ToString(),
                            PROMO_DISPLAY_ID = row["PROMO_DISPLAY_ID"]?.ToString(),
                            PROMO_ID = row["PROMO_ID"]?.ToString(),
                            PROCESSED_DATE = row["PROCESSED_DATE"]?.ToString(),
                            PROCESSED_BY = row["PROCESSED_BY"]?.ToString(),
                            PREV_END_DATE = row["PREV_END_DATE"]?.ToString(),
                            NEW_END_DATE = row["NEW_END_DATE"]?.ToString()
                        })
                        /*.Take(10)*/ // or any count you want
                        .ToList();

                    return Json(new
                    {
                        status = 1,
                        recentItems = recentItems,
                        totalCount = dt.Rows.Count
                    });
                }

                return Json(new { status = 0, message = "No records found" });
            }
            catch (Exception ex)
            {
                return Json(new { status = 0, message = "Error", error = ex.Message });
            }
        }

        //[HttpGet]
        //public async Task<JsonResult> ValidateTicket(string ticketNo)
        //{
        //    try
        //    {
        //        if (string.IsNullOrWhiteSpace(ticketNo))
        //        {
        //            return Json(new { valid = false, message = "Ticket number is required" }, JsonRequestBehavior.AllowGet);
        //        }

        //        if (!Regex.IsMatch(ticketNo, @"^\d{4,10}$"))
        //        {
        //            return Json(new { valid = false, message = "Invalid ticket number format" }, JsonRequestBehavior.AllowGet);
        //        }

        //        var connection = GetConnection();
        //        var upedService = new KCC.Update_Promo_End_Date.Core.BusinessLogic.Uped();

        //        var response = await upedService.ValidateTicketNo(connection, ticketNo);

        //        if (response.Status == 1)
        //        {
        //            return Json(new { valid = true, message = "Ticket is valid" }, JsonRequestBehavior.AllowGet);
        //        }
        //        else
        //        {
        //            return Json(new { valid = false, message = response.Message ?? "Ticket not found or closed" }, JsonRequestBehavior.AllowGet);
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        return Json(new { valid = false, message = $"Error validating ticket: {ex.Message}" }, JsonRequestBehavior.AllowGet);
        //    }
        //}
        [HttpGet]
        public async Task<JsonResult> ValidateTicket(string ticketNo)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(ticketNo))
                {
                    return Json(new { valid = false, message = "Ticket number is required" }, JsonRequestBehavior.AllowGet);
                }

                if (!Regex.IsMatch(ticketNo, @"^\d{4,10}$"))
                {
                    return Json(new { valid = false, message = "Invalid ticket number format" }, JsonRequestBehavior.AllowGet);
                }

                var connection = GetConnection();
                var upedService = new KCC.Update_Promo_End_Date.Core.BusinessLogic.Uped();

                var response = await upedService.ValidateTicketNo(connection, ticketNo);

                return Json(new
                {
                    valid = response.Status == 1,
                    message = response.Message // ← Let user see full status message (e.g., "Ticket is in active status: Waiting for Support")
                }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { valid = false, message = $"Error validating ticket: {ex.Message}" }, JsonRequestBehavior.AllowGet);
            }
        }
    }
}