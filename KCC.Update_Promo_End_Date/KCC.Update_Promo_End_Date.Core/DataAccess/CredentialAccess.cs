namespace KCC.Update_Promo_End_Date.Core.DataAccess
{
    using KCC.Update_Promo_End_Date.Core.Model;
    using Oracle.DataAccess.Client;
    using System.Data;

    /// <summary>
    /// Class Credential Access for Data Access Layer
    /// </summary>
    public class CredentialAccess : ConnectionModel
    {
        /// <summary>
        /// Dynamic Data Access that gets the specified user
        /// </summary>
        /// <param name="username">username of the user</param>
        /// <param name="password">password of the user</param>
        /// <returns>returns a data table containing the details of the specified user</returns>
        public DataTable GetUserByCredentials(string username, string password)
        {
            this.Cmd = new Core.OracleConnection().BaseInitialize();

            try
            {
                this.Cmd.ParamClear();
                this.Cmd.AddToParamCollection("I_USERNAME", ParameterDirection.Input, OracleDbType.Varchar2, username);
                this.Cmd.AddToParamCollection("I_PASSWORD", ParameterDirection.Input, OracleDbType.Varchar2, password);
                this.Cmd.AddToParamCollection("O_DATA", ParameterDirection.Output, OracleDbType.RefCursor);
                return this.Cmd.GetData(ConnectionModel.Schema + ".KCC_CUM_ALLOWED_ACCESS.LOGIN", CommandType.StoredProcedure);
            }
            catch
            {
                throw;
            }
        }

        /// <summary>
        /// Gets the Database Date
        /// </summary>
        /// <returns>Returns the Database Date</returns>
        public DataTable GetDatabaseDate()
        {
            this.Cmd = new Core.OracleConnection().BaseInitialize();

            try
            {
                this.Cmd.ParamClear();
                this.Cmd.AddToParamCollection("O_DATA", ParameterDirection.Output, OracleDbType.RefCursor);
                return this.Cmd.GetData(ConnectionModel.Schema + ".ACCUCOUNT_EXT_PKG.GET_DATABASE_DATE", CommandType.StoredProcedure);
            }
            catch
            {
                throw;
            }
        }

        /// <summary>
        /// Dynamic Data Access that gets all user allowed modules
        /// </summary>
        /// <param name="userId">ID of the user</param>
        /// <returns>returns a data table containing the details of all allowed modules of the user</returns>
        public DataTable GetUserModules(int userId)
        {
            this.Cmd = new Core.OracleConnection().BaseInitialize();

            try
            {
                this.Cmd.ParamClear();
                this.Cmd.AddToParamCollection("I_USER_ID", ParameterDirection.Input, OracleDbType.Int32, userId);
                this.Cmd.AddToParamCollection("O_DATA", ParameterDirection.Output, OracleDbType.RefCursor);
                return this.Cmd.GetData(ConnectionModel.Schema + ".USER_MANAGER_PKG.GET_USER_MODULES", CommandType.StoredProcedure);
            }
            catch
            {
                throw;
            }
        }
    }
}