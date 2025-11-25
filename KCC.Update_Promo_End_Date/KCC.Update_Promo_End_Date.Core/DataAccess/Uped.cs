namespace KCC.Update_Promo_End_Date.Core.DataAccess
{
    using KCC.Update_Promo_End_Date.Core.Model;
    using KCC.MIS.Core.ConHelper.ManagedOracle;
    using Oracle.ManagedDataAccess.Client;
    using System.Data;
    using System;
    using Oracle.ManagedDataAccess.Types;
    using System.Collections.Generic;
    using System.Text.RegularExpressions;
    using System.Linq;

    public class Uped
    {
        private CommandOracle _cmd;
        private Core.OracleConnection _connect;

        public Uped(ConnectionModel credits)
        {
            if (string.IsNullOrWhiteSpace(credits.Key))
            {
                this._connect = new Core.OracleConnection(credits.Username, credits.Password);
            }
            else
            {
                this._connect = new Core.OracleConnection(credits); // Encrypted path
            }

            this._cmd = this._connect.Cmd;
        }

        public Uped()
        {
            this._connect = new Core.OracleConnection(); // Default connection
            this._cmd = this._connect.Cmd;               // Initialize the command
        }


        public ResponseModel UpdatePromoEndDate(string promoDisplayId, DateTime newEndDate, string ticketNo, string promoId, string processedBy)
        {
            var response = new ResponseModel();
            try
            {
                //DEBUG:
                //Console.WriteLine($"UpdatePromoEndDate: PromoDisplayId={promoDisplayId}, NewEndDate={newEndDate}, TicketNo={ticketNo}, PromoId={promoId}, ProcessedBy={processedBy}");

                // Validate inputs
                if (string.IsNullOrWhiteSpace(promoDisplayId) || !Regex.IsMatch(promoDisplayId, @"^\d+$"))
                    throw new Exception($"Invalid PromoDisplayId: '{promoDisplayId ?? "null"}'");

                if (!string.IsNullOrWhiteSpace(promoId) && !Regex.IsMatch(promoId, @"^\d+$"))
                    throw new Exception($"Invalid PromoId: '{promoId}'");

                if (string.IsNullOrWhiteSpace(ticketNo))
                    throw new Exception("Ticket number cannot be empty.");

                if (newEndDate < DateTime.Today)
                    throw new Exception("New end date cannot be in the past.");

                string finalTicketNo = ticketNo.StartsWith("CRT-") ? ticketNo : $"CRT-{ticketNo}"; //WHAT THE FUCK?
                finalTicketNo = finalTicketNo.Length > 100 ? finalTicketNo.Substring(0, 100) : finalTicketNo;

                string safePromoId = promoId ?? "";
                safePromoId = safePromoId.Length > 50 ? safePromoId.Substring(0, 50) : safePromoId;

                string safeProcessedBy = processedBy ?? "";
                safeProcessedBy = safeProcessedBy.Length > 100 ? safeProcessedBy.Substring(0, 100) : safeProcessedBy;

                _cmd.ParamClear();
                _cmd.AddToParamCollection("I_PROMO_DISPLAY_ID", ParameterDirection.Input, OracleDbType.Varchar2, promoDisplayId);
                _cmd.AddToParamCollection("I_NEW_END_DATE", ParameterDirection.Input, OracleDbType.Date, newEndDate);
                _cmd.AddToParamCollection("I_TICKET_NO", ParameterDirection.Input, OracleDbType.Varchar2, finalTicketNo);
                _cmd.AddToParamCollection("I_PROMO_ID", ParameterDirection.Input, OracleDbType.Varchar2, safePromoId);
                _cmd.AddToParamCollection("I_PROCESSED_BY", ParameterDirection.Input, OracleDbType.Varchar2, safeProcessedBy);

                _cmd.Execute(ConnectionModel.Schema + ".KCC_GET_ORPM_UAT.update_end_date_promo_orpm", CommandType.StoredProcedure);

                response.Status = 1;
                response.Message = "Promo updated successfully.";
            }
            catch (OracleException oex)
            {
                response.Status = 2;
                response.Message = $"Oracle error ({oex.Number}): {oex.Message}";
                Console.WriteLine($"Oracle Error in UpdatePromoEndDate: {oex.Message}");
            }
            catch (Exception ex)
            {
                response.Status = 2;
                response.Message = $"Update failed: {ex.Message}";
                Console.WriteLine($"Error in UpdatePromoEndDate: {ex.Message}");
            }

            return response;
        }

        public ResponseModel UpdatePromoEndDatesBatch(ConnectionModel connection, List<UpedModel> updates)
        {
            var response = new ResponseModel();
            var errors = new List<string>();
            int successCount = 0;

            if (updates == null || updates.Count == 0)
            {
                response.Status = 2;
                response.Message = "No updates provided.";
                Console.WriteLine("UpdatePromoEndDatesBatch: No updates provided.");
                return response;
            }

            var firstTicket = updates.FirstOrDefault()?.TicketNo ?? "UNKNOWN";
            string finalTicketNo = firstTicket.StartsWith("CRT-") ? firstTicket : $"CRT-{firstTicket}";
            Console.WriteLine($"Batch Update Started: Ticket={finalTicketNo}, Updates={updates.Count}");

            foreach (var update in updates)
            {
                try
                {
                    if (string.IsNullOrWhiteSpace(update.PromoDisplayId) || !Regex.IsMatch(update.PromoDisplayId, @"^\d+$"))
                        throw new Exception($"Invalid PromoDisplayId: '{update.PromoDisplayId ?? "null"}'");

                    if (!string.IsNullOrWhiteSpace(update.PromoId) && !Regex.IsMatch(update.PromoId, @"^\d+$"))
                        throw new Exception($"Invalid PromoId: '{update.PromoId}'");

                    // Verify promo exists
                    var promoCheck = GetPromoById(update.PromoDisplayId);
                    if (promoCheck.Rows.Count == 0)
                        throw new Exception($"Promo {update.PromoDisplayId} not found in database.");

                    var updater = new Uped(connection);
                    var res = updater.UpdatePromoEndDate(
                        update.PromoDisplayId,
                        update.NewEndDate,
                        finalTicketNo,
                        update.PromoId,
                        update.ProcessedBy
                    );

                    if (res.Status != 1)
                    {
                        throw new Exception(res.Message ?? "Unknown error from UpdatePromoEndDate");
                    }

                    successCount++;
                    Console.WriteLine($"Promo {update.PromoDisplayId} updated successfully.");
                }
                catch (Exception ex)
                {
                    errors.Add($"Promo {update.PromoDisplayId} failed: {ex.Message} (Ticket: {finalTicketNo}, ProcessedBy: {update.ProcessedBy})");
                    Console.WriteLine($"Error for Promo {update.PromoDisplayId}: {ex.Message}");
                }
            }

            if (successCount > 0)
            {
                response.Status = 1;
                response.Message = "Promos updated successfully.";

                //------------- REMOVE THIS COMMENT AFTER TRIAL & ERROR IN THE SYSTEM

                //var emailResponse = TriggerAutoEmail(finalTicketNo);
                //Console.WriteLine($"Email Response: Status={emailResponse.Status}, Message={emailResponse.Message}");
                //if (emailResponse.Status != 1)
                //{
                //    response.Message += $" Warning: Email notification failed: {emailResponse.Message}";
                //}
                //if (errors.Count > 0)
                //{
                //    response.Message += $" Errors: {string.Join(" | ", errors)}";
                //}
            }
            else
            {
                response.Status = 2;
                response.Message = $"All promos failed. Errors: {string.Join(" | ", errors)}";
            }

            Console.WriteLine($"Batch Update Completed: Success={successCount}, Errors={errors.Count}");
            return response;
        }

        //public ResponseModel TriggerAutoEmail()
        //{
        //    var response = new ResponseModel();
        //    try
        //    {
        //        this._cmd = new Core.OracleConnection().BaseInitialize(); // fresh command
        //        _cmd.ParamClear();

        //        var successParam = new OracleParameter("o_success", OracleDbType.Int32)
        //        {
        //            Direction = ParameterDirection.Output
        //        };

        //        var errorParam = new OracleParameter("error_message", OracleDbType.Varchar2, 4000)
        //        {
        //            Direction = ParameterDirection.Output
        //        };

        //        _cmd.Cmd.Parameters.Add(successParam);
        //        _cmd.Cmd.Parameters.Add(errorParam);

        //        string procedureName = "KCC_GET_ORPM_UAT.RPM_PROMO_UPDATE_END_DATE_AE";
        //        Console.WriteLine("Calling stored procedure: " + procedureName);

        //        _cmd.Execute(procedureName, CommandType.StoredProcedure);

        //        int success = ((Oracle.ManagedDataAccess.Types.OracleDecimal)successParam.Value).ToInt32();
        //        string errorMsg = errorParam.Value?.ToString();

        //        response.Status = success == 1 ? 1 : 2;
        //        response.Message = success == 1 ? "Auto email sent." : errorMsg;
        //    }
        //    catch (OracleException oex)
        //    {
        //        response.Status = 2;
        //        response.Message = $"Oracle error ({oex.Number}): {oex.Message}";
        //        Console.WriteLine(response.Message);
        //    }
        //    catch (Exception ex)
        //    {
        //        response.Status = 2;
        //        response.Message = $"TriggerAutoEmail failed: {ex.Message}";
        //        Console.WriteLine(response.Message);
        //    }

        //    return response;
        //}

        public ResponseModel TriggerAutoEmail(string ticketNo)
        {
            var response = new ResponseModel();
            try
            {
                this._cmd = new Core.OracleConnection().BaseInitialize();
                _cmd.ParamClear();

                string finalTicketNo = ticketNo.StartsWith("CRT-") ? ticketNo : $"CRT-{ticketNo}";
                _cmd.ParamClear();

                _cmd.Cmd.Parameters.Add(new OracleParameter("i_ticket_no", OracleDbType.Varchar2)
                {
                    Direction = ParameterDirection.Input,
                    Value = finalTicketNo
                });

                var successParam = new OracleParameter("o_success", OracleDbType.Decimal)
                {
                    Direction = ParameterDirection.Output
                };
                _cmd.Cmd.Parameters.Add(successParam);

                var errorParam = new OracleParameter("error_message", OracleDbType.Clob)
                {
                    Direction = ParameterDirection.Output
                };
                _cmd.Cmd.Parameters.Add(errorParam);

                _cmd.Execute(ConnectionModel.Schema + ".KCC_GET_ORPM_UAT.RPM_PROMO_UPDATE_END_DATE_AE", CommandType.StoredProcedure);

                int success = 0;
                if (successParam.Value != null && successParam.Value != DBNull.Value)
                {
                    if (successParam.Value is OracleDecimal od)
                        success = od.ToInt32();
                    else if (decimal.TryParse(successParam.Value.ToString(), out decimal d))
                        success = Convert.ToInt32(d);
                }

                string errorMsg = string.Empty;
                if (errorParam.Value != null && errorParam.Value != DBNull.Value)
                {
                    OracleClob clob = errorParam.Value as OracleClob;
                    if (clob != null && !clob.IsNull)
                    {
                        errorMsg = clob.Value;
                    }
                    else
                    {
                        errorMsg = errorParam.Value.ToString();
                    }
                }

                Console.WriteLine($"TriggerAutoEmail: ticketNo={finalTicketNo}, success={success}, errorMsg={errorMsg}");

                response.Status = success == 1 ? 1 : 2;
                response.Message = success == 1 ? "Auto email sent." :
                    (!string.IsNullOrWhiteSpace(errorMsg) ? errorMsg : "Unknown error sending email.");
            }
            catch (OracleException oex)
            {
                response.Status = 2;
                response.Message = $"Oracle error ({oex.Number}): {oex.Message}";
                Console.WriteLine($"TriggerAutoEmail Oracle Error: {response.Message}");
            }
            catch (Exception ex)
            {
                response.Status = 2;
                response.Message = $"TriggerAutoEmail failed: {ex.Message}";
                Console.WriteLine($"TriggerAutoEmail Error: {response.Message}");
            }

            return response;
        }

        //public DataTable ReadPromos()
        //{
        //    try
        //    {
        //        this._cmd = new Core.OracleConnection().BaseInitialize();
        //        this._cmd.ParamClear();
        //        this._cmd.AddToParamCollection("O_DATA", ParameterDirection.Output, OracleDbType.RefCursor);

        //        return this._cmd.GetData(ConnectionModel.Schema + ".KCC_GET_ORPM_UAT.get_promo_by_id", CommandType.StoredProcedure);
        //    }
        //    catch
        //    {
        //        throw;
        //    }
        //}

        public DataTable GetPromoById(string promoDisplayId)
        {
            try
            {
                this._cmd = new Core.OracleConnection().BaseInitialize();
                this._cmd.ParamClear();
                this._cmd.AddToParamCollection("I_PROMO_DISPLAY_ID", ParameterDirection.Input, OracleDbType.Varchar2, promoDisplayId);
                this._cmd.AddToParamCollection("O_DATA", ParameterDirection.Output, OracleDbType.RefCursor);

                return this._cmd.GetData(ConnectionModel.Schema + ".KCC_GET_ORPM_UAT.get_promo_by_id", CommandType.StoredProcedure);
            }
            catch
            {
                throw;
            }
        }

        public DataTable GetUPED()
        {
            try
            {
                this._cmd = new Core.OracleConnection().BaseInitialize();
                this._cmd.ParamClear();
                this._cmd.AddToParamCollection("O_DATA", ParameterDirection.Output, OracleDbType.RefCursor);

                return this._cmd.GetData(ConnectionModel.Schema + ".KCC_GET_ORPM_UAT.get_uped", CommandType.StoredProcedure);
            }
            catch
            {
                throw;
            }
        }
        
    }
}
