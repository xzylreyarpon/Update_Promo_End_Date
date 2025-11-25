namespace KCC.Update_Promo_End_Date.Core.DataAccess
{
    using KCC.Update_Promo_End_Date.Core.Model;
    using Oracle.ManagedDataAccess.Client;
    using System;
    using System.Data;

    /// <summary>
    /// Class Data Access for Data Access Layer
    /// </summary>
    public class DataAccess : ConnectionModel
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="DataAccess"/> class
        /// </summary>
        /// <param name="credits">Connection Model Details[Key]</param>
        public DataAccess(ConnectionModel credits)
        {
            this.Cmd = new Core.OracleConnection(credits).Cmd;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="DataAccess"/> class
        /// </summary>
        public DataAccess()
        {
            return;
        }

        /// <summary>
        /// Adds new data access
        /// </summary>
        /// <param name="dataAccessModel">Model object for data access</param>
        /// <returns>returns the details of the data access added</returns>
        public DataTable AddDataAccess(DataAccessModel dataAccessModel)
        {
            try
            {
                this.Cmd.ParamClear();
                this.Cmd.AddToParamCollection("I_USER_ACCESS_ID", ParameterDirection.Input, OracleDbType.Int32, dataAccessModel.UserAccessId);
                this.Cmd.AddToParamCollection("I_DATA_HRCHY_ID", ParameterDirection.Input, OracleDbType.Int32, dataAccessModel.DataHierarchyId);
                this.Cmd.AddToParamCollection("I_MODULE_ID", ParameterDirection.Input, OracleDbType.Int32, dataAccessModel.ModuleId);
                this.Cmd.AddToParamCollection("O_DATA", ParameterDirection.Output, OracleDbType.RefCursor);
                return this.Cmd.GetData(ConnectionModel.Schema + ".USER_MANAGER_PKG.ADD_DATA_ACCESS", CommandType.StoredProcedure);
            }
            catch
            {
                throw;
            }
        }

        /// <summary>
        /// Updates the specified data access
        /// </summary>
        /// <param name="dataAccessModel">Model object for data access</param>
        /// <returns>returns the details of the modified data access</returns>
        public DataTable ModifyDataAccess(DataAccessModel dataAccessModel)
        {
            try
            {
                this.Cmd.ParamClear();
                this.Cmd.AddToParamCollection("I_DATA_ACCESS_ID", ParameterDirection.Input, OracleDbType.Int32, dataAccessModel.Id);
                this.Cmd.AddToParamCollection("I_USER_ACCESS_ID", ParameterDirection.Input, OracleDbType.Int32, dataAccessModel.UserAccessId);
                this.Cmd.AddToParamCollection("I_DATA_HRCHY_ID", ParameterDirection.Input, OracleDbType.Int32, dataAccessModel.DataHierarchyId);
                this.Cmd.AddToParamCollection("I_MODULE_ID", ParameterDirection.Input, OracleDbType.Int32, dataAccessModel.ModuleId);
                this.Cmd.AddToParamCollection("O_DATA", ParameterDirection.Output, OracleDbType.RefCursor);
                return this.Cmd.GetData(ConnectionModel.Schema + ".USER_MANAGER_PKG.MODIFY_DATA_ACCESS", CommandType.StoredProcedure);
            }
            catch
            {
                throw;
            }
        }

        /// <summary>
        /// Removes the specified data access
        /// </summary>
        /// <param name="dataAccessId">id of the data access</param>
        /// <returns>status 1 if successful and null if not</returns>
        public int RemoveDataAccess(int? dataAccessId)
        {
            try
            {
                this.Cmd.ParamClear();
                this.Cmd.AddToParamCollection("I_DATA_ACCESS_ID", ParameterDirection.Input, OracleDbType.Int32, dataAccessId);
                this.Cmd.AddToParamCollection("O_DATA", ParameterDirection.Output, OracleDbType.Int32);
                return Convert.ToInt32(this.Cmd.Execute(ConnectionModel.Schema + ".USER_MANAGER_PKG.REMOVE_DATA_ACCESS", CommandType.StoredProcedure, "O_DATA").ToString());
            }
            catch
            {
                throw;
            }
        }

        /// <summary>
        /// Dynamic Data Access that gets the specified data access
        /// </summary>
        /// <param name="dataAccessId">id of the specified data access</param>
        /// <returns>returns a data table containing the details of the specified data access</returns>
        public DataTable GetDataAccess(int? dataAccessId)
        {
            try
            {
                this.Cmd.ParamClear();
                this.Cmd.AddToParamCollection("I_DATA_ACCESS_ID", ParameterDirection.Input, OracleDbType.Int32, dataAccessId);
                this.Cmd.AddToParamCollection("O_DATA", ParameterDirection.Output, OracleDbType.RefCursor);
                return this.Cmd.GetData(ConnectionModel.Schema + ".USER_MANAGER_PKG.GET_DATA_ACCESS", CommandType.StoredProcedure);
            }
            catch
            {
                throw;
            }
        }

        /// <summary>
        /// Dynamic Data Access that gets the details of all data access
        /// </summary>
        /// <returns>returns a data table containing the details of all data access found on the database</returns>
        public DataTable GetAllDataAccess()
        {
            try
            {
                this.Cmd.ParamClear();
                this.Cmd.AddToParamCollection("O_DATA", ParameterDirection.Output, OracleDbType.RefCursor);
                return this.Cmd.GetData(ConnectionModel.Schema + ".USER_MANAGER_PKG.GET_ALL_DATA_ACCESS", CommandType.StoredProcedure);
            }
            catch
            {
                throw;
            }
        }
    }
}