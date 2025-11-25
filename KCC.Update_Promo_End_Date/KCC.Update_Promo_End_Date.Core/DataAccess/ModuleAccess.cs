namespace KCC.Update_Promo_End_Date.Core.DataAccess
{
    using KCC.Update_Promo_End_Date.Core.Model;
    using KCC.MIS.Core.ConHelper.ManagedOracle;
    using Oracle.ManagedDataAccess.Client;
    using System;
    using System.Data;

    /// <summary>
    /// Class Module Access for Data Access Layer
    /// </summary>
    public class ModuleAccess : ConnectionModel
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
        /// Initializes a new instance of the <see cref="ModuleAccess"/> class
        /// </summary>
        /// <param name="credits">Connection Model Details[Key]</param>
        public ModuleAccess(ConnectionModel credits)
        {
            this._connect = new Core.OracleConnection(credits);
            this._cmd = this._connect.Cmd;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ModuleAccess"/> class
        /// </summary>
        public ModuleAccess()
        {
            return;
        }

        /// <summary>
        /// Adds new module
        /// </summary>
        /// <param name="moduleModel">Model object for module</param>
        /// <returns>returns the details of the action added</returns>
        public DataTable AddModule(ModuleModel moduleModel)
        {
            try
            {
                this._cmd.ParamClear();
                this._cmd.AddToParamCollection("I_MODULE_NAME", ParameterDirection.Input, OracleDbType.Varchar2, moduleModel.Name);
                this._cmd.AddToParamCollection("I_DESCRIPTION", ParameterDirection.Input, OracleDbType.Varchar2, moduleModel.Description);
                this._cmd.AddToParamCollection("I_USER_ID", ParameterDirection.Input, OracleDbType.Int32, this._connect.UserId);
                this._cmd.AddToParamCollection("I_PARENT_ID", ParameterDirection.Input, OracleDbType.Int32, moduleModel.ParentId);
                this._cmd.AddToParamCollection("I_MODULE_PAGE", ParameterDirection.Input, OracleDbType.Varchar2, moduleModel.ModulePage);
                this._cmd.AddToParamCollection("I_IS_ACTIVE", ParameterDirection.Input, OracleDbType.Int32, moduleModel.IsActive);
                this._cmd.AddToParamCollection("I_IS_SHOWN", ParameterDirection.Input, OracleDbType.Int32, moduleModel.IsShown);
                this._cmd.AddToParamCollection("I_SORT_NO", ParameterDirection.Input, OracleDbType.Int32, moduleModel.SortNo);
                this._cmd.AddToParamCollection("I_ICON", ParameterDirection.Input, OracleDbType.Varchar2, moduleModel.Icon);
                this._cmd.AddToParamCollection("O_DATA", ParameterDirection.Output, OracleDbType.RefCursor);
                return this._cmd.GetData(ConnectionModel.Schema + ".USER_MANAGER_PKG.ADD_MODULE", CommandType.StoredProcedure);
            }
            catch
            {
                throw;
            }
        }

        /// <summary>
        /// Updates the specified module
        /// </summary>
        /// <param name="moduleModel">Model object for module</param>
        /// <returns>returns the details of the modified module</returns>
        public DataTable ModifyModule(ModuleModel moduleModel)
        {
            try
            {
                this._cmd.ParamClear();
                this._cmd.AddToParamCollection("I_MODULE_ID", ParameterDirection.Input, OracleDbType.Int32, moduleModel.Id);
                this._cmd.AddToParamCollection("I_MODULE_NAME", ParameterDirection.Input, OracleDbType.Varchar2, moduleModel.Name);
                this._cmd.AddToParamCollection("I_DESCRIPTION", ParameterDirection.Input, OracleDbType.Varchar2, moduleModel.Description);
                this._cmd.AddToParamCollection("I_USER_ID", ParameterDirection.Input, OracleDbType.Int32, this._connect.UserId);
                this._cmd.AddToParamCollection("I_PARENT_ID", ParameterDirection.Input, OracleDbType.Int32, moduleModel.ParentId);
                this._cmd.AddToParamCollection("I_MODULE_PAGE", ParameterDirection.Input, OracleDbType.Varchar2, moduleModel.ModulePage);
                this._cmd.AddToParamCollection("I_IS_ACTIVE", ParameterDirection.Input, OracleDbType.Int32, moduleModel.IsActive);
                this._cmd.AddToParamCollection("I_IS_SHOWN", ParameterDirection.Input, OracleDbType.Int32, moduleModel.IsShown);
                this._cmd.AddToParamCollection("I_SORT_NO", ParameterDirection.Input, OracleDbType.Int32, moduleModel.SortNo);
                this._cmd.AddToParamCollection("I_ICON", ParameterDirection.Input, OracleDbType.Varchar2, moduleModel.Icon);
                this._cmd.AddToParamCollection("O_DATA", ParameterDirection.Output, OracleDbType.RefCursor);
                return this._cmd.GetData(ConnectionModel.Schema + ".USER_MANAGER_PKG.MODIFY_MODULE", CommandType.StoredProcedure);
            }
            catch
            {
                throw;
            }
        }

        /// <summary>
        /// Removes the specified module
        /// </summary>
        /// <param name="moduleId">id of the module</param>
        /// <returns>status 1 if successful and null if not</returns>
        public int RemoveModule(int moduleId)
        {
            try
            {
                this._cmd.ParamClear();
                this._cmd.AddToParamCollection("I_MODULE_ID", ParameterDirection.Input, OracleDbType.Int32, moduleId);
                this._cmd.AddToParamCollection("O_DATA", ParameterDirection.Output, OracleDbType.Int32);
                return Convert.ToInt32(this._cmd.Execute(ConnectionModel.Schema + ".USER_MANAGER_PKG.REMOVE_MODULE", CommandType.StoredProcedure, "O_DATA").ToString());
            }
            catch
            {
                throw;
            }
        }

        /// <summary>
        /// Dynamic Data Access that gets the specified module
        /// </summary>
        /// <param name="moduleId">id of the specified module</param>
        /// <returns>returns a data table containing the details of the specified module</returns>
        public DataTable GetModule(int moduleId)
        {
            try
            {
                this._cmd.ParamClear();
                this._cmd.AddToParamCollection("I_MODULE_ID", ParameterDirection.Input, OracleDbType.Int32, moduleId);
                this._cmd.AddToParamCollection("O_DATA", ParameterDirection.Output, OracleDbType.RefCursor);
                return this._cmd.GetData(ConnectionModel.Schema + ".USER_MANAGER_PKG.GET_MODULE", CommandType.StoredProcedure);
            }
            catch
            {
                throw;
            }
        }

        /// <summary>
        /// Dynamic Data Access that gets the details of all parent modules
        /// </summary>
        /// <returns>returns a data table containing the details of all parent modules found on the database</returns>
        public DataTable GetParentModules()
        {
            try
            {
                this._cmd.ParamClear();
                this._cmd.AddToParamCollection("O_DATA", ParameterDirection.Output, OracleDbType.RefCursor);
                return this._cmd.GetData(ConnectionModel.Schema + ".USER_MANAGER_PKG.GET_PARENT_MODULES", CommandType.StoredProcedure);
            }
            catch
            {
                throw;
            }
        }

        /// <summary>
        /// Dynamic Data Access that gets the details of all modules
        /// </summary>
        /// <returns>returns a data table containing the details of all modules found on the database</returns>
        public DataTable GetAllModules()
        {
            try
            {
                this._cmd.ParamClear();
                this._cmd.AddToParamCollection("O_DATA", ParameterDirection.Output, OracleDbType.RefCursor);
                return this._cmd.GetData(ConnectionModel.Schema + ".USER_MANAGER_PKG.GET_MODULES", CommandType.StoredProcedure);
            }
            catch
            {
                throw;
            }
        }
    }
}