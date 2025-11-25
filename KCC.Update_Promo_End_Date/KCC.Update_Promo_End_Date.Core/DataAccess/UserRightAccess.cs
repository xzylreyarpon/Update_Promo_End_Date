namespace KCC.Update_Promo_End_Date.Core.DataAccess
{
    using KCC.Update_Promo_End_Date.Core.Model;
    using KCC.MIS.Core.ConHelper.ManagedOracle;
    using Oracle.ManagedDataAccess.Client;
    using System;
    using System.Data;

    /// <summary>
    /// Class User Access Rights for Data Access Layer
    /// </summary>
    public class UserRightAccess : ConnectionModel
    {
        /// <summary>
        /// Command Oracle Instance
        /// </summary>
        private CommandOracle _cmd;

        /// <summary>
        /// oracle connectiion Instance
        /// </summary>
        private Core.OracleConnection _connect;

        /// <summary>
        /// Initializes a new instance of the <see cref="UserRightAccess"/> class
        /// </summary>
        /// <param name="credits">Connection Model Details[Key]</param>
        public UserRightAccess(ConnectionModel credits)
        {
            this._connect = new Core.OracleConnection(credits);
            this._cmd = this._connect.Cmd;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="UserRightAccess"/> class
        /// </summary>
        public UserRightAccess()
        {
            return;
        }

        /// <summary>
        /// Adds new user access
        /// </summary>
        /// <param name="modelUserAccess">Id of the creator</param>
        /// <returns>returns the details of the added user access</returns>
        public DataTable AddUserAccess(UserAccessModel modelUserAccess)
        {
            try
            {
                this._cmd.ParamClear();
                this._cmd.AddToParamCollection("I_USER_ID", ParameterDirection.Input, OracleDbType.Int32, modelUserAccess.UserId);
                this._cmd.AddToParamCollection("I_ROLE_ID", ParameterDirection.Input, OracleDbType.Int32, modelUserAccess.RoleId);
                this._cmd.AddToParamCollection("I_ORG_HRCHY_ID", ParameterDirection.Input, OracleDbType.Int32, modelUserAccess.OrgId);
                this._cmd.AddToParamCollection("I_CREATED_BY", ParameterDirection.Input, OracleDbType.Int32, this._connect.UserId);
                this._cmd.AddToParamCollection("O_DATA", ParameterDirection.Output, OracleDbType.RefCursor);
                return this._cmd.GetData(ConnectionModel.Schema + ".USER_MANAGER_PKG.ADD_USER_ACCESS", CommandType.StoredProcedure);
            }
            catch
            {
                throw;
            }
        }

        /// <summary>
        /// Updates the specified user access
        /// </summary>
        /// <param name="modelUserAccess">User Access Model</param>
        /// <returns>returns the details of the added user access</returns>
        public DataTable ModifyUserAccess(UserAccessModel modelUserAccess)
        {
            try
            {
                this._cmd.ParamClear();
                this._cmd.AddToParamCollection("I_USER_ACCESS_ID", ParameterDirection.Input, OracleDbType.Int32, modelUserAccess.UserAccessId);
                this._cmd.AddToParamCollection("I_USER_ID", ParameterDirection.Input, OracleDbType.Int32, modelUserAccess.UserId);
                this._cmd.AddToParamCollection("I_ROLE_ID", ParameterDirection.Input, OracleDbType.Int32, modelUserAccess.RoleId);
                this._cmd.AddToParamCollection("I_ORG_HRCHY_ID", ParameterDirection.Input, OracleDbType.Int32, modelUserAccess.OrgId);
                this._cmd.AddToParamCollection("I_UPDATED_BY", ParameterDirection.Input, OracleDbType.Int32, this._connect.UserId);
                this._cmd.AddToParamCollection("O_DATA", ParameterDirection.Output, OracleDbType.RefCursor);
                return this._cmd.GetData(ConnectionModel.Schema + ".USER_MANAGER_PKG.MODIFY_USER_ACCESS", CommandType.StoredProcedure);
            }
            catch
            {
                throw;
            }
        }

        /// <summary>
        /// Removes the specified user access
        /// </summary>
        /// <param name="userAccessId">id of the selected user access</param>
        /// <returns>status 1 if successful and null if not</returns>
        public int RemoveUserAccess(int userAccessId)
        {
            try
            {
                this._cmd.ParamClear();
                this._cmd.AddToParamCollection("I_USER_ACCESS_ID", ParameterDirection.Input, OracleDbType.Int32, userAccessId);
                this._cmd.AddToParamCollection("O_DATA", ParameterDirection.Output, OracleDbType.Int32);
                return Convert.ToInt32(this._cmd.Execute(ConnectionModel.Schema + ".USER_MANAGER_PKG.REMOVE_USER_ACCESS", CommandType.StoredProcedure, "O_DATA").ToString());
            }
            catch
            {
                throw;
            }
        }

        /// <summary>
        /// Dynamic Data Access that gets all user access
        /// </summary>
        /// <returns>returns a data table containing the details of all user access found on the database</returns>
        public DataTable GetAllUserAccess()
        {
            try
            {
                this._cmd.ParamClear();
                this._cmd.AddToParamCollection("O_DATA", ParameterDirection.Output, OracleDbType.RefCursor);
                return this._cmd.GetData(ConnectionModel.Schema + ".USER_MANAGER_PKG.GET_ALL_USER_ACCESS", CommandType.StoredProcedure);
            }
            catch
            {
                throw;
            }
        }

        /// <summary>
        /// Dynamic Data Access that gets the specified user access
        /// </summary>
        /// <param name="userAccessId">id of the specified user access</param>
        /// <returns>returns a data table containing the details of the specified user access</returns>
        public DataTable GetUserAccess(int userAccessId)
        {
            try
            {
                this._cmd.ParamClear();
                this._cmd.AddToParamCollection("I_USER_ACCESS_ID", ParameterDirection.Input, OracleDbType.Int32, userAccessId);
                this._cmd.AddToParamCollection("O_DATA", ParameterDirection.Output, OracleDbType.RefCursor);
                return this._cmd.GetData(ConnectionModel.Schema + ".USER_MANAGER_PKG.GET_USER_ACCESS", CommandType.StoredProcedure);
            }
            catch
            {
                throw;
            }
        }

        /// <summary>
        /// Gets Lists of Organization Access
        /// </summary>
        /// <returns>Lists of Organization Access</returns>
        public DataTable GetOrganizationAccess()
        {
            try
            {
                this._cmd.ParamClear();
                this._cmd.AddToParamCollection("I_USER_ID", ParameterDirection.Input, OracleDbType.Int32, this._connect.UserId);
                this._cmd.AddToParamCollection("O_DATA", ParameterDirection.Output, OracleDbType.RefCursor);
                return this._cmd.GetData(ConnectionModel.Schema + ".USER_MANAGER_PKG.GET_ORG_ACCESS", CommandType.StoredProcedure);
            }
            catch
            {
                throw;
            }
        }

        /// <summary>
        /// Dynamic Data Access that gets all user allowed modules
        /// </summary>
        /// <returns>returns a data table containing the details of all allowed modules of the user</returns>
        public DataTable GetUserModules()
        {
            try
            {
                this._cmd.ParamClear();
                this._cmd.AddToParamCollection("I_USER_ID", ParameterDirection.Input, OracleDbType.Int32, this._connect.UserId);
                this._cmd.AddToParamCollection("I_ORG_ID", ParameterDirection.Input, OracleDbType.Int32, this._connect.OrganizationId);
                this._cmd.AddToParamCollection("O_DATA", ParameterDirection.Output, OracleDbType.RefCursor);
                return this._cmd.GetData(ConnectionModel.Schema + ".USER_MANAGER_PKG.GET_USER_MODULES", CommandType.StoredProcedure);
            }
            catch
            {
                throw;
            }
        }
    }
}