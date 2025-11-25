namespace KCC.Update_Promo_End_Date.Core.DataAccess
{
    using KCC.Update_Promo_End_Date.Core.Model;
    using KCC.MIS.Core.ConHelper.ManagedOracle;
    using Oracle.ManagedDataAccess.Client;
    using System;
    using System.Data;

    /// <summary>
    /// Class Role Right Access for Data Access Layer
    /// </summary>
    public class RoleRightAccess : ConnectionModel
    {
        /// <summary>
        /// Command Oracle Instance
        /// </summary>
        private CommandOracle _cmd;

        /// <summary>
        /// oracle Connection Instance
        /// </summary>
        private Core.OracleConnection _connect;

        /// <summary>
        /// Initializes a new instance of the <see cref="RoleRightAccess"/> class
        /// </summary>
        /// <param name="credits">Connection Model Details[Key]</param>
        public RoleRightAccess(ConnectionModel credits)
        {
            this._connect = new Core.OracleConnection(credits);
            this._cmd = this._connect.Cmd;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="RoleRightAccess"/> class
        /// </summary>
        public RoleRightAccess()
        {
            return;
        }

        /// <summary>
        /// Adds new module access
        /// </summary>
        /// <param name="moduleAccessModel">Model object for module access</param>
        /// <returns>returns the details of the added role access</returns>
        public DataTable AddModuleAccess(ModuleAccessModel moduleAccessModel)
        {
            try
            {
                this._cmd.ParamClear();
                this._cmd.AddToParamCollection("I_MODULE_ACTION_ID", ParameterDirection.Input, OracleDbType.Int32, moduleAccessModel.ModuleActionId);
                this._cmd.AddToParamCollection("I_USER_ROLE_ACCESS_ID", ParameterDirection.Input, OracleDbType.Int32, moduleAccessModel.UserRoleAccessId);
                this._cmd.AddToParamCollection("I_CREATED_BY", ParameterDirection.Input, OracleDbType.Int32, this._connect.UserId);
                this._cmd.AddToParamCollection("O_DATA", ParameterDirection.Output, OracleDbType.RefCursor);
                return this._cmd.GetData(ConnectionModel.Schema + ".USER_MANAGER_PKG.ADD_MODULE_ACCESS", CommandType.StoredProcedure);
            }
            catch
            {
                throw;
            }
        }

        /// <summary>
        /// Updates the specified module access
        /// </summary>
        /// <param name="modelModuleAccess">Model object for module access</param>
        /// <returns>returns the details of the modified role access</returns>
        public DataTable ModifyModuleAccess(ModuleAccessModel modelModuleAccess)
        {
            try
            {
                this._cmd.ParamClear();
                this._cmd.AddToParamCollection("I_MODULE_ACCESS_ID", ParameterDirection.Input, OracleDbType.Int32, modelModuleAccess.Id);
                this._cmd.AddToParamCollection("I_MODULE_ACTION_ID", ParameterDirection.Input, OracleDbType.Int32, modelModuleAccess.ModuleActionId);
                this._cmd.AddToParamCollection("I_USER_ACCESS_ID", ParameterDirection.Input, OracleDbType.Int32, modelModuleAccess.UserRoleAccessId);
                this._cmd.AddToParamCollection("I_UPDATED_BY", ParameterDirection.Input, OracleDbType.Int32, this._connect.UserId);
                this._cmd.AddToParamCollection("O_DATA", ParameterDirection.Output, OracleDbType.RefCursor);
                return this._cmd.GetData(ConnectionModel.Schema + ".USER_MANAGER_PKG.MODIFY_MODULE_ACCESS", CommandType.StoredProcedure);
            }
            catch
            {
                throw;
            }
        }

        /// <summary>
        /// Removes the specified module access
        /// </summary>
        /// <param name="moduleAccessId">id of the selected module access</param>
        /// <returns>status 1 if successful and null if not</returns>
        public int RemoveModuleAccess(int moduleAccessId)
        {
            try
            {
                this._cmd.ParamClear();
                this._cmd.AddToParamCollection("I_MODULE_ACCESS_ID", ParameterDirection.Input, OracleDbType.Int32, moduleAccessId);
                this._cmd.AddToParamCollection("O_DATA", ParameterDirection.Output, OracleDbType.Int32);
                return Convert.ToInt32(this._cmd.Execute(ConnectionModel.Schema + ".USER_MANAGER_PKG.REMOVE_MODULE_ACCESS", CommandType.StoredProcedure, "O_DATA").ToString());
            }
            catch
            {
                throw;
            }
        }

        /// <summary>
        /// Dynamic Data Access that gets the specified role access
        /// </summary>
        /// <param name="moduleAccessId">id of the specified module access</param>
        /// <returns>returns a data table containing the details of the specified role access</returns>
        public DataTable GetModuleAccess(int moduleAccessId)
        {
            try
            {
                this._cmd.ParamClear();
                this._cmd.AddToParamCollection("I_MODULE_ACCESS_ID", ParameterDirection.Input, OracleDbType.Int32, moduleAccessId);
                this._cmd.AddToParamCollection("O_DATA", ParameterDirection.Output, OracleDbType.RefCursor);
                return this._cmd.GetData(ConnectionModel.Schema + ".USER_MANAGER_PKG.GET_MODULE_ACCESS", CommandType.StoredProcedure);
            }
            catch
            {
                throw;
            }
        }

        /// <summary>
        /// Dynamic Data Access that gets the details of all role access
        /// </summary>
        /// <returns>returns a data table containing the details of all role access found on the database</returns>
        public DataTable GetAllModuleAccess()
        {
            try
            {
                this._cmd.ParamClear();
                this._cmd.AddToParamCollection("O_DATA", ParameterDirection.Output, OracleDbType.RefCursor);
                return this._cmd.GetData(ConnectionModel.Schema + ".USER_MANAGER_PKG.GET_ALL_MODULE_ACCESS", CommandType.StoredProcedure);
            }
            catch
            {
                throw;
            }
        }
    }
}