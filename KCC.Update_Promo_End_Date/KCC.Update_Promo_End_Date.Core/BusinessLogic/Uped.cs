namespace KCC.Update_Promo_End_Date.Core.BusinessLogic
{
    using KCC.Update_Promo_End_Date.Core.DataAccess;
    using KCC.Update_Promo_End_Date.Core.Model;
    using Newtonsoft.Json;
    using System;
    using System.Data;
    using System.Collections.Generic;
    using System.Linq;
    using System.Text;
    using System.Threading.Tasks;
    using DataAccessUPED = KCC.Update_Promo_End_Date.Core.DataAccess.Uped;
    using System.Net.Http;
    using System.Net.Http.Headers;

    public class Uped
    {
        public Uped() { }

        //public ResponseModel ReadPromos()
        //{
        //    var response = new ResponseModel();
        //    try
        //    {
        //        var dataAccess = new DataAccessUPED();  // no credentials needed for read
        //        var result = dataAccess.ReadPromos();   // method below

        //        response.Status = 1;
        //        response.Data = JsonConvert.SerializeObject(result);
        //        //response.Message = "Promos loaded successfully";
        //    }
        //    catch (Exception ex)
        //    {
        //        response.Status = 2;
        //        response.Message = "Error: " + ex.Message;
        //    }

        //    return response;
        //}

        public ResponseModel ReadPromoById(ConnectionModel credits, string promoDisplayId)
        {
            var response = new ResponseModel();
            try
            {
                var dataAccess = new DataAccessUPED(credits);
                var result = dataAccess.GetPromoById(promoDisplayId);

                response.Status = 1;
                response.Data = JsonConvert.SerializeObject(result);
            }
            catch (Exception ex)
            {
                response.Status = 2;
                response.Message = $"Error fetching promo {promoDisplayId}: {ex.Message}";
                Console.WriteLine($"Error in ReadPromoById: PromoDisplayId={promoDisplayId}, Error={ex.Message}");
            }
            return response;
        }

        public ResponseModel UpdatePromoEndDate(ConnectionModel credits, string promoDisplayId, DateTime newEndDate, string ticketNo, string promoId, string processedBy)
        {
            var response = new ResponseModel();
            try
            {
                var dataAccess = new DataAccessUPED(credits);
                response = dataAccess.UpdatePromoEndDate(promoDisplayId, newEndDate, ticketNo, promoId, processedBy);
            }
            catch (Exception ex)
            {
                response.Status = 2;
                response.Message = $"Update failed for promo {promoDisplayId}: {ex.Message}";
                Console.WriteLine($"Error in UpdatePromoEndDate: PromoDisplayId={promoDisplayId}, Error={ex.Message}");
            }

            return response;
        }

        public ResponseModel UpdatePromoEndDatesBatch(ConnectionModel credits, List<UpedModel> updates)
        {
            var response = new ResponseModel();
            try
            {
                var dataAccess = new DataAccessUPED(credits);
                response = dataAccess.UpdatePromoEndDatesBatch(credits, updates);
            }
            catch (Exception ex)
            {
                response.Status = 2;
                response.Message = $"Batch update failed: {ex.Message}";
                Console.WriteLine($"Error in UpdatePromoEndDatesBatch: {ex.Message}");
            }

            return response;
        }

        public ResponseModel GetUPED(ConnectionModel credits)
        {
            var response = new ResponseModel();
            try
            {
                var dataAccess = new DataAccessUPED(credits);
                var result = dataAccess.GetUPED();

                response.Status = 1;
                response.Data = JsonConvert.SerializeObject(result);
            }
            catch (Exception ex)
            {
                response.Status = 2;
                response.Message = $"Error fetching UPED: {ex.Message}";
                Console.WriteLine($"Error in GetUPED: {ex.Message}");
            }

            return response;
        }

        public async Task<ResponseModel> ValidateTicketNo(ConnectionModel connection, string ticketNo)
        {
            try
            {
                var jiraUrl = $"http://jira-apps.kccmalls.com:8080/rest/api/2/issue/CRT-{ticketNo}";
                using (var client = new HttpClient())
                {
                    var jiraUsername = @System.Configuration.ConfigurationManager.AppSettings["JiraUsername"];
                    var jiraPassword = @System.Configuration.ConfigurationManager.AppSettings["JiraPassword"];
                    var credentials = Convert.ToBase64String(Encoding.ASCII.GetBytes($"{jiraUsername}:{jiraPassword}"));
                    client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Basic", credentials);
                    client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

                    //DEBUG:


                    Console.WriteLine($"Sending request to {jiraUrl} with Authorization: Basic {credentials}");
                    var response = await client.GetAsync(jiraUrl);
                    Console.WriteLine($"Response Status: {response.StatusCode}");

                    if (response.IsSuccessStatusCode)
                    {
                        var content = await response.Content.ReadAsStringAsync();
                        Console.WriteLine($"Response Content: {content}");
                        try
                        {
                            var issue = JsonConvert.DeserializeObject<dynamic>(content);
                            //string status = issue?.fields?.status?.statusCategory?.name;
                            //if (status != null && status != "Closed" && status != "Done")
                            //{
                            //    return new ResponseModel { Status = 1, Message = "Ticket is valid" };
                            //}
                            //return new ResponseModel { Status = 0, Message = "Ticket is closed" };
                            string statusName = issue?.fields?.status?.name?.ToString();

                            var activeStatuses = new[]
                            {
                                "Waiting for support",
                                "Waiting for customer",
                                "Escalated",
                                "In progress",
                                "Pending"
                            };
                            
                            if (!string.IsNullOrWhiteSpace(statusName))
                            {
                                if (activeStatuses.Contains(statusName, StringComparer.OrdinalIgnoreCase))
                                {
                                    return new ResponseModel { Status = 1, Message = $"Ticket is in active status: {statusName}" };
                                }
                                else
                                {
                                    return new ResponseModel { Status = 0, Message = $"Ticket is in inactive status: {statusName}" };
                                }
                            }
                           
                        }
                        catch (JsonException ex)
                        {
                            return new ResponseModel { Status = 0, Message = "Invalid JIRA response format" };
                        }
                    }
                    return new ResponseModel { Status = 0, Message = $"Ticket not found (HTTP {response.StatusCode})" };
                }
            }
            catch (Exception ex)
            {
                return new ResponseModel { Status = 0, Message = $"Validation failed: {ex.Message}" };
            }
        }
    }
}
