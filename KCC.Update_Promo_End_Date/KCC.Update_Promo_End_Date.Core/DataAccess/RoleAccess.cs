namespace KCC.Update_Promo_End_Date.Core.DataAccess
{
    using KCC.Update_Promo_End_Date.Core.Model;
    using KCC.MIS.Core.ConHelper.ManagedOracle;
    using Oracle.ManagedDataAccess.Client;
    using System;
    using System.Data;

    /// <summary>
    /// Class User Role Access for Data Access Layer
    /// </summary>
    public class RoleAccess : ConnectionModel
    {
        /// <summary>
        /// Instance of the Command Oracle
        /// </summary>
        private CommandOracle _cmd;

        /// <summary>
        /// Instance of the Oracle Connection Class
        /// </summary>
        private Core.OracleConnection _connect;

        /// <summary>
        /// Initializes a new instance of the <see cref="ActionAccess"/> class
        /// </summary>
        /// <param name="credits">Connection Model Details[Key]</param>
        public RoleAccess(ConnectionModel credits)
        {
            this._connect = new Core.OracleConnection(credits);
            this._cmd = this._connect.Cmd;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="RoleAccess"/> class
        /// </summary>
        public RoleAccess()
        {
            return;
        }

        /// <summary>
        /// Adds new user role
        /// </summary>
        /// <param name="roleModel">Model object for role</param>
        /// <returns>returns the details of the added user role</returns>
        public DataTable AddUserRole(RoleModel roleModel)
        {
            try
            {
                this._cmd.ParamClear();
                this._cmd.AddToParamCollection("I_ROLE_DESC", ParameterDirection.Input, OracleDbType.Varchar2, roleModel.Description);
                this._cmd.AddToParamCollection("I_ROLE_NAME", ParameterDirection.Input, OracleDbType.Varchar2, roleModel.Name);
                this._cmd.AddToParamCollection("I_USER_ID", ParameterDirection.Input, OracleDbType.Int32, this._connect.UserId);
                this._cmd.AddToParamCollection("I_IS_ACTIVE", ParameterDirection.Input, OracleDbType.Int32, roleModel.IsActive);
                this._cmd.AddToParamCollection("O_DATA", ParameterDirection.Output, OracleDbType.RefCursor);
                return this._cmd.GetData(ConnectionModel.Schema + ".USER_MANAGER_PKG.ADD_ROLE", CommandType.StoredProcedure);
            }
            catch
            {
                throw;
            }
        }

        /// <summary>
        /// Updates the specified user role
        /// </summary>
        /// <param name="roleModel">Model object for role</param>
        /// <returns>returns the details of the modified user role</returns>
        public DataTable ModifyUserRole(RoleModel roleModel)
        {
            try
            {
                this._cmd.ParamClear();
                this._cmd.AddToParamCollection("I_ROLE_ID", ParameterDirection.Input, OracleDbType.Int32, roleModel.Id);
                this._cmd.AddToParamCollection("I_ROLE_NAME", ParameterDirection.Input, OracleDbType.Varchar2, roleModel.Name);
                this._cmd.AddToParamCollection("I_ROLE_DESC", ParameterDirection.Input, OracleDbType.Varchar2, roleModel.Description);
                this._cmd.AddToParamCollection("I_USER_ID", ParameterDirection.Input, OracleDbType.Int32, this._connect.UserId);
                this._cmd.AddToParamCollection("I_IS_ACTIVE", ParameterDirection.Input, OracleDbType.Int32, roleModel.IsActive);
                this._cmd.AddToParamCollection("O_DATA", ParameterDirection.Output, OracleDbType.RefCursor);
                return this._cmd.GetData(ConnectionModel.Schema + ".USER_MANAGER_PKG.MODIFY_ROLE", CommandType.StoredProcedure);
            }
            catch
            {
                throw;
            }
        }

        /// <summary>
        /// Removes the specified role
        /// </summary>
        /// <param name="userRoleId">id of the selected role</param>
        /// <returns>status 1 if successful and null if not</returns>
        public int RemoveUserRole(int userRoleId)
        {
            try
            {
                this._cmd.ParamClear();
                this._cmd.AddToParamCollection("I_ROLE_ID", ParameterDirection.Input, OracleDbType.Int32, userRoleId);
                this._cmd.AddToParamCollection("O_DATA", ParameterDirection.Output, OracleDbType.Int32);
                return Convert.ToInt32(this._cmd.Execute(ConnectionModel.Schema + ".USER_MANAGER_PKG.REMOVE_ROLE", CommandType.StoredProcedure, "O_DATA").ToString());
            }
            catch
            {
                throw;
            }
        }

        /// <summary>
        /// Dynamic Data Access that gets the specified role
        /// </summary>
        /// <param name="userRoleId">id of the specified role</param>
        /// <returns>returns a data table containing the details of the specified role</returns>
        public DataTable GetUserRole(int userRoleId)
        {
            try
            {
                this._cmd.ParamClear();
                this._cmd.AddToParamCollection("I_ROLE_ID", ParameterDirection.Input, OracleDbType.Int32, userRoleId);
                this._cmd.AddToParamCollection("O_DATA", ParameterDirection.Output, OracleDbType.RefCursor);
                return this._cmd.GetData(ConnectionModel.Schema + ".USER_MANAGER_PKG.GET_ROLE", CommandType.StoredProcedure);
            }
            catch
            {
                throw;
            }
        }

        /// <summary>
        /// Dynamic Data Access that gets the details of all user roles
        /// </summary>
        /// <returns>returns a data table containing the details of all user roles found on the database</returns>
        public DataTable GetAllUserRoles()
        {
            try
            {
                this._cmd.ParamClear();
                this._cmd.AddToParamCollection("O_DATA", ParameterDirection.Output, OracleDbType.RefCursor);
                return this._cmd.GetData(ConnectionModel.Schema + ".USER_MANAGER_PKG.GET_ALL_ROLE", CommandType.StoredProcedure);
            }
            catch
            {
                throw;
            }
        }
    }
}