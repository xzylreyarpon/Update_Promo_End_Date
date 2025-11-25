namespace KCC.Update_Promo_End_Date.Core.DataAccess
{
    using KCC.Update_Promo_End_Date.Core.Model;
    using Oracle.ManagedDataAccess.Client;
    using System;
    using System.Data;

    /// <summary>
    /// Class Module Action Access for Data Access Layer
    /// </summary>
    public class ModuleActionAccess : ConnectionModel
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="ModuleActionAccess"/> class
        /// </summary>
        /// <param name="credits">Connection Model Details[Key]</param>
        public ModuleActionAccess(ConnectionModel credits)
        {
            this.Cmd = new Core.OracleConnection(credits).Cmd;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ModuleActionAccess"/> class
        /// </summary>
        public ModuleActionAccess()
        {
            return;
        }

        /// <summary>
        /// Adds new module action
        /// </summary>
        /// <param name="moduleId">Id of the selected module</param>
        /// <param name="actionId">Id of the selected action</param>
        /// <param name="userId">Id of the creator</param>
        /// <returns>returns the details of the added module action</returns>
        public DataTable AddModuleAction(int moduleId, int actionId, int userId)
        {
            try
            {
                this.Cmd.ParamClear();
                this.Cmd.AddToParamCollection("I_MODULE_ID", ParameterDirection.Input, OracleDbType.Int32, moduleId);
                this.Cmd.AddToParamCollection("I_ACTION_ID", ParameterDirection.Input, OracleDbType.Int32, actionId);
                this.Cmd.AddToParamCollection("I_USER_ID", ParameterDirection.Input, OracleDbType.Int32, userId);
                this.Cmd.AddToParamCollection("O_DATA", ParameterDirection.Output, OracleDbType.RefCursor);
                return this.Cmd.GetData(ConnectionModel.Schema + ".USER_MANAGER_PKG.ADD_MODULE_ACTION", CommandType.StoredProcedure);
            }
            catch
            {
                throw;
            }
        }

        /// <summary>
        /// Updates the specified module action
        /// </summary>
        /// <param name="moduleActionId">id of the module action</param>
        /// <param name="moduleId">id of the selected module</param>
        /// <param name="actionId">id of the selected action</param>
        /// <returns>returns the details of the modified module action</returns>
        public DataTable ModifyModuleAction(int moduleActionId, int moduleId, int actionId)
        {
            try
            {
                this.Cmd.ParamClear();
                this.Cmd.AddToParamCollection("I_MODULE_ACTION_ID", ParameterDirection.Input, OracleDbType.Int32, moduleActionId);
                this.Cmd.AddToParamCollection("I_MODULE_ID", ParameterDirection.Input, OracleDbType.Int32, moduleId);
                this.Cmd.AddToParamCollection("I_ACTION_ID", ParameterDirection.Input, OracleDbType.Int32, actionId);
                this.Cmd.AddToParamCollection("O_DATA", ParameterDirection.Output, OracleDbType.RefCursor);
                return this.Cmd.GetData(ConnectionModel.Schema + ".USER_MANAGER_PKG.MODIFY_MODULE_ACTION", CommandType.StoredProcedure);
            }
            catch
            {
                throw;
            }
        }

        /// <summary>
        /// Removes the specified module action
        /// </summary>
        /// <param name="moduleActionId">id of the module action</param>
        /// <returns>status 1 if successful and null if not</returns>
        public int RemoveModuleAction(int moduleActionId)
        {
            try
            {
                this.Cmd.ParamClear();
                this.Cmd.AddToParamCollection("I_MODULE_ACTION_ID", ParameterDirection.Input, OracleDbType.Int32, moduleActionId);
                this.Cmd.AddToParamCollection("O_DATA", ParameterDirection.Output, OracleDbType.Int32);
                return Convert.ToInt32(this.Cmd.Execute(ConnectionModel.Schema + ".USER_MANAGER_PKG.REMOVE_MODULE_ACTION", CommandType.StoredProcedure, "O_DATA").ToString());
            }
            catch
            {
                throw;
            }
        }

        /// <summary>
        /// Dynamic Data Access that gets the specified module action
        /// </summary>
        /// <param name="moduleActionId">id of the specified module action</param>
        /// <returns>returns a data table containing the details of the specified module action</returns>
        public DataTable GetModuleAction(int moduleActionId)
        {
            try
            {
                this.Cmd.ParamClear();
                this.Cmd.AddToParamCollection("I_MODULE_ACTION_ID", ParameterDirection.Input, OracleDbType.Int32, moduleActionId);
                this.Cmd.AddToParamCollection("O_DATA", ParameterDirection.Output, OracleDbType.RefCursor);
                return this.Cmd.GetData(ConnectionModel.Schema + ".USER_MANAGER_PKG.GET_MODULE_ACTION", CommandType.StoredProcedure);
            }
            catch
            {
                throw;
            }
        }

        /// <summary>
        /// Dynamic Data Access that gets the details of all module actions
        /// </summary>
        /// <returns>returns a data table containing the details of all module actions found on the database</returns>
        public DataTable GetAllModuleActions()
        {
            try
            {
                this.Cmd.ParamClear();
                this.Cmd.AddToParamCollection("O_DATA", ParameterDirection.Output, OracleDbType.RefCursor);
                return this.Cmd.GetData(ConnectionModel.Schema + ".USER_MANAGER_PKG.GET_ALL_MODULE_ACTION", CommandType.StoredProcedure);
            }
            catch
            {
                throw;
            }
        }
    }
}