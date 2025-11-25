namespace KCC.Update_Promo_End_Date.Core.DataAccess
{
    using KCC.Update_Promo_End_Date.Core.Model;
    using Oracle.ManagedDataAccess.Client;
    using System;
    using System.Data;

    /// <summary>
    /// Class Data Hierarchy Access for Data Access Layer
    /// </summary>
    public class DataHierarchyAccess : ConnectionModel
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="DataHierarchyAccess"/> class
        /// </summary>
        /// <param name="credits">Connection Model Details[Key]</param>
        public DataHierarchyAccess(ConnectionModel credits)
        {
            this.Cmd = new Core.OracleConnection(credits).Cmd;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="DataHierarchyAccess"/> class
        /// </summary>
        public DataHierarchyAccess()
        {
            return;
        }

        /// <summary>
        /// Adds new data hierarchy
        /// </summary>
        /// <param name="dataHierarchyModel">Model object for data hierarchy</param>
        /// <returns>returns the details of the data hierarchy added</returns>
        public DataTable AddDataHierarchy(DataHierarchyModel dataHierarchyModel)
        {
            try
            {
                this.Cmd.ParamClear();
                this.Cmd.AddToParamCollection("I_REFERENCE_ID", ParameterDirection.Input, OracleDbType.Int32, dataHierarchyModel.ReferenceId);
                this.Cmd.AddToParamCollection("I_PARENT_ID", ParameterDirection.Input, OracleDbType.Int32, dataHierarchyModel.ParentId);
                this.Cmd.AddToParamCollection("I_DATA_IDN_ID", ParameterDirection.Input, OracleDbType.Int32, dataHierarchyModel.DataIdentifierId);
                this.Cmd.AddToParamCollection("O_DATA", ParameterDirection.Output, OracleDbType.RefCursor);
                return this.Cmd.GetData(ConnectionModel.Schema + ".USER_MANAGER_PKG.ADD_DATA_HIERARCHY", CommandType.StoredProcedure);
            }
            catch
            {
                throw;
            }
        }

        /// <summary>
        /// Updates the specified data hierarchy
        /// </summary>
        /// <param name="dataHierarchyModel">Model object for data hierarchy</param>
        /// <returns>returns the details of the modified data hierarchy</returns>
        public DataTable ModifyDataHierarchy(DataHierarchyModel dataHierarchyModel)
        {
            try
            {
                this.Cmd.ParamClear();
                this.Cmd.AddToParamCollection("I_DATA_HRCHY_ID", ParameterDirection.Input, OracleDbType.Int32, dataHierarchyModel.Id);
                this.Cmd.AddToParamCollection("I_REFERENCE_ID", ParameterDirection.Input, OracleDbType.Int32, dataHierarchyModel.ReferenceId);
                this.Cmd.AddToParamCollection("I_PARENT_ID", ParameterDirection.Input, OracleDbType.Int32, dataHierarchyModel.ParentId);
                this.Cmd.AddToParamCollection("I_DATA_IDN_ID", ParameterDirection.Input, OracleDbType.Int32, dataHierarchyModel.DataIdentifierId);
                this.Cmd.AddToParamCollection("O_DATA", ParameterDirection.Output, OracleDbType.RefCursor);
                return this.Cmd.GetData(ConnectionModel.Schema + ".USER_MANAGER_PKG.MODIFY_DATA_HIERARCHY", CommandType.StoredProcedure);
            }
            catch
            {
                throw;
            }
        }

        /// <summary>
        /// Removes the specified data hierarchy
        /// </summary>
        /// <param name="dataHierarchyId">id of the data hierarchy</param>
        /// <returns>status 1 if successful and null if not</returns>
        public int RemoveDataHierarchy(int dataHierarchyId)
        {
            try
            {
                this.Cmd.ParamClear();
                this.Cmd.AddToParamCollection("I_DATA_HRCHY_ID", ParameterDirection.Input, OracleDbType.Int32, dataHierarchyId);
                this.Cmd.AddToParamCollection("O_DATA", ParameterDirection.Output, OracleDbType.Int32);
                return Convert.ToInt32(this.Cmd.Execute(ConnectionModel.Schema + ".USER_MANAGER_PKG.REMOVE_DATA_HIERARCHY", CommandType.StoredProcedure, "O_DATA"));
            }
            catch
            {
                throw;
            }
        }

        /// <summary>
        /// Dynamic Data Access that gets the specified data hierarchy
        /// </summary>
        /// <param name="dataHierarchyId">id of the specified data hierarchy</param>
        /// <returns>returns a data table containing the details of the specified data hierarchy</returns>
        public DataTable GetDataHierarchy(int? dataHierarchyId)
        {
            try
            {
                this.Cmd.ParamClear();
                this.Cmd.AddToParamCollection("I_DATA_HRCHY_ID", ParameterDirection.Input, OracleDbType.Int32, dataHierarchyId);
                this.Cmd.AddToParamCollection("O_DATA", ParameterDirection.Output, OracleDbType.RefCursor);
                return this.Cmd.GetData(ConnectionModel.Schema + ".USER_MANAGER_PKG.GET_DATA_HIERARCHY", CommandType.StoredProcedure);
            }
            catch
            {
                throw;
            }
        }

        /// <summary>
        /// Dynamic Data Access that gets the details of all data hierarchy
        /// </summary>
        /// <returns>returns a data table containing the details of all data hierarchy found on the database</returns>
        public DataTable GetAllDataHierarchy()
        {
            try
            {
                this.Cmd.ParamClear();
                this.Cmd.AddToParamCollection("O_DATA", ParameterDirection.Output, OracleDbType.RefCursor);
                return this.Cmd.GetData(ConnectionModel.Schema + ".USER_MANAGER_PKG.GET_ALL_DATA_HIERARCHY", CommandType.StoredProcedure);
            }
            catch
            {
                throw;
            }
        }
    }
}