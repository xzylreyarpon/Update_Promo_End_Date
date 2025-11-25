namespace KCC.Update_Promo_End_Date.Core.DataAccess
{
    using KCC.Update_Promo_End_Date.Core.Model;
    using KCC.MIS.Core.ConHelper.ManagedOracle;
    using Oracle.ManagedDataAccess.Client;
    using System.Data;

    /// <summary>
    /// Class User Access for Data Access Layer
    /// </summary>
    public class UserAccess : ConnectionModel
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
        /// Initializes a new instance of the <see cref="UserAccess"/> class
        /// </summary>
        /// <param name="credits">Connection Model Details[Key]</param>
        public UserAccess(ConnectionModel credits)
        {
            this._connect = new Core.OracleConnection(credits);
            this._cmd = this._connect.Cmd;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="UserAccess"/> class
        /// </summary>
        public UserAccess()
        {
            return;
        }

        /// <summary>
        /// Adds new user
        /// </summary>
        /// <param name="userModel">Model object for user</param>
        /// <returns>returns the details of the added user</returns>
        public DataTable AddUser(UserModel userModel)
        {
            try
            {
                this._cmd.ParamClear();
                this._cmd.AddToParamCollection("I_USERNAME", ParameterDirection.Input, OracleDbType.Varchar2, userModel.UserName);
                this._cmd.AddToParamCollection("I_PASSWORD", ParameterDirection.Input, OracleDbType.Varchar2, userModel.Password);
                this._cmd.AddToParamCollection("I_FIRST_NAME", ParameterDirection.Input, OracleDbType.Varchar2, userModel.FirstName);
                this._cmd.AddToParamCollection("I_MIDDLE_NAME", ParameterDirection.Input, OracleDbType.Varchar2, userModel.MiddleName);
                this._cmd.AddToParamCollection("I_LAST_NAME", ParameterDirection.Input, OracleDbType.Varchar2, userModel.LastName);
                this._cmd.AddToParamCollection("I_IS_ACTIVE", ParameterDirection.Input, OracleDbType.Int32, userModel.IsActive);
                this._cmd.AddToParamCollection("I_CREATED_BY", ParameterDirection.Input, OracleDbType.Int32, this._connect.UserId);
                this._cmd.AddToParamCollection("I_EMPLOYEE_ID", ParameterDirection.Input, OracleDbType.Int32, userModel.EmployeeId);
                this._cmd.AddToParamCollection("O_DATA", ParameterDirection.Output, OracleDbType.RefCursor);
                return this._cmd.GetData(ConnectionModel.Schema + ".USER_MANAGER_PKG.ADD_USER", CommandType.StoredProcedure);
            }
            catch
            {
                throw;
            }
        }

        /// <summary>
        /// Updates the specified user
        /// </summary>
        /// <param name="userModel">Model object for user</param>
        /// <returns>returns the details of the updated user</returns>
        public DataTable ModifyUser(UserModel userModel)
        {
            try
            {
                this._cmd.ParamClear();
                this._cmd.AddToParamCollection("I_USER_ID", ParameterDirection.Input, OracleDbType.Int32, userModel.userId);
                this._cmd.AddToParamCollection("I_USERNAME", ParameterDirection.Input, OracleDbType.Varchar2, userModel.UserName);
                this._cmd.AddToParamCollection("I_PASSWORD", ParameterDirection.Input, OracleDbType.Varchar2, userModel.Password);
                this._cmd.AddToParamCollection("I_FIRST_NAME", ParameterDirection.Input, OracleDbType.Varchar2, userModel.FirstName);
                this._cmd.AddToParamCollection("I_MIDDLE_NAME", ParameterDirection.Input, OracleDbType.Varchar2, userModel.MiddleName);
                this._cmd.AddToParamCollection("I_LAST_NAME", ParameterDirection.Input, OracleDbType.Varchar2, userModel.LastName);
                this._cmd.AddToParamCollection("I_IS_ACTIVE", ParameterDirection.Input, OracleDbType.Int32, userModel.IsActive);
                this._cmd.AddToParamCollection("I_UPDATED_BY", ParameterDirection.Input, OracleDbType.Int32, this._connect.UserId);
                this._cmd.AddToParamCollection("I_EMPLOYEE_ID", ParameterDirection.Input, OracleDbType.Int32, userModel.EmployeeId);
                this._cmd.AddToParamCollection("O_DATA", ParameterDirection.Output, OracleDbType.RefCursor);
                return this._cmd.GetData(ConnectionModel.Schema + ".USER_MANAGER_PKG.MODIFY_USER", CommandType.StoredProcedure);
            }
            catch
            {
                throw;
            }
        }

        /// <summary>
        /// Updates the specified user's password
        /// </summary>
        /// <param name="userId">ID of the User</param>
        /// <param name="password">new password of the user</param>
        /// <param name="oldPassword">old password of the user</param>
        /// <returns>returns the details of the updated user</returns>
        public DataTable ModifyUserPassword(string password, string oldPassword)
        {
            try
            {
                this._cmd.ParamClear();
                this._cmd.AddToParamCollection("I_OLD_PASSWORD", ParameterDirection.Input, OracleDbType.Varchar2, oldPassword);
                this._cmd.AddToParamCollection("I_PASSWORD", ParameterDirection.Input, OracleDbType.Varchar2, password);
                this._cmd.AddToParamCollection("I_USER_ID", ParameterDirection.Input, OracleDbType.Int32, this._connect.UserId);
                this._cmd.AddToParamCollection("I_UPDATED_BY", ParameterDirection.Input, OracleDbType.Int32, this._connect.UserId);
                this._cmd.AddToParamCollection("O_DATA", ParameterDirection.Output, OracleDbType.RefCursor);
                return this._cmd.GetData(ConnectionModel.Schema + ".USER_MANAGER_PKG.MODIFY_USER_PASSWORD", CommandType.StoredProcedure);
            }
            catch
            {
                throw;
            }
        }

        /// <summary>
        /// Dynamic Data Access that gets the specified user
        /// </summary>
        /// <param name="userId">id of the specified user</param>
        /// <returns>returns a data table containing the details of the specified user</returns>
        public DataTable GetUser(int userId)
        {
            try
            {
                this._cmd.ParamClear();
                this._cmd.AddToParamCollection("I_USER_ID", ParameterDirection.Input, OracleDbType.Int32, userId);
                this._cmd.AddToParamCollection("O_DATA", ParameterDirection.Output, OracleDbType.RefCursor);
                return this._cmd.GetData(ConnectionModel.Schema + ".USER_MANAGER_PKG.GET_USER", CommandType.StoredProcedure);
            }
            catch
            {
                throw;
            }
        }

        /// <summary>
        /// Dynamic Data Access that gets all user details
        /// </summary>
        /// <returns>returns a data table containing the details of all users found on the database</returns>
        public DataTable GetAllUser()
        {
            try
            {
                this._cmd.ParamClear();
                this._cmd.AddToParamCollection("O_DATA", ParameterDirection.Output, OracleDbType.RefCursor);
                return this._cmd.GetData(ConnectionModel.Schema + ".USER_MANAGER_PKG.GET_ALL_USER", CommandType.StoredProcedure);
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
        public DataTable GetUserModules(int userId, int orgId)
        {
            try
            {
                this._cmd.ParamClear();
                this._cmd.AddToParamCollection("I_USER_ID", ParameterDirection.Input, OracleDbType.Int32, userId);
                this._cmd.AddToParamCollection("I_ORG_ID", ParameterDirection.Input, OracleDbType.Int32, orgId);
                this._cmd.AddToParamCollection("O_DATA", ParameterDirection.Output, OracleDbType.RefCursor);
                return this._cmd.GetData(ConnectionModel.Schema + ".USER_MANAGER_PKG.GET_USER_MODULES", CommandType.StoredProcedure);
            }
            catch
            {
                throw;
            }
        }

        /// <summary>
        /// Gets list of users under specified role
        /// </summary>
        /// <param name="role">role name</param>
        /// <returns>List of users under specified role</returns>
        public DataTable GetUsersByRole(string role)
        {
            try
            {
                this._cmd.ParamClear();
                this._cmd.AddToParamCollection("I_ROLE", ParameterDirection.Input, OracleDbType.Varchar2, role);
                this._cmd.AddToParamCollection("O_DATA", ParameterDirection.Output, OracleDbType.RefCursor);
                return this._cmd.GetData(ConnectionModel.Schema + ".USER_MANAGER_PKG.GET_USERS_BY_ROLE", CommandType.StoredProcedure);
            }
            catch
            {
                throw;
            }
        }

        public DataTable GetAllowedPermissionsByAppCode(string username, string appCode)
        {
            this._cmd.ParamClear();
            this._cmd.AddToParamCollection("i_username", ParameterDirection.Input, OracleDbType.Varchar2, username);
            this._cmd.AddToParamCollection("i_app_code", ParameterDirection.Input, OracleDbType.Varchar2, appCode);
            this._cmd.AddToParamCollection("o_data", ParameterDirection.Output, OracleDbType.RefCursor);
            return this._cmd.GetData("kcc_cum_allowed_access.get_allow_perm_by_app_code", CommandType.StoredProcedure);
        }

        public DataTable GetAllowedLocations(string username, string appCode)
        {
            this._cmd.ParamClear();
            this._cmd.AddToParamCollection("i_username", ParameterDirection.Input, OracleDbType.Varchar2, username);
            this._cmd.AddToParamCollection("i_app_code", ParameterDirection.Input, OracleDbType.Varchar2, appCode);
            this._cmd.AddToParamCollection("o_data", ParameterDirection.Output, OracleDbType.RefCursor);
            return this._cmd.GetData("kcc_cum_allowed_access.get_allow_loc", CommandType.StoredProcedure);
        }
    }
}