namespace KCC.Update_Promo_End_Date.Core.DataAccess
{
    using KCC.Update_Promo_End_Date.Core.Model;
    using Oracle.ManagedDataAccess.Client;
    using System;
    using System.Data;

    /// <summary>
    /// Class Hierarchy Identifier Access for Data Access Layer
    /// </summary>
    public class HierarchyIdentifierAccess : ConnectionModel
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="HierarchyIdentifierAccess"/> class
        /// </summary>
        /// <param name="credits">Connection Model Details[Key]</param>
        public HierarchyIdentifierAccess(ConnectionModel credits)
        {
            this.Cmd = new Core.OracleConnection(credits).Cmd;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="HierarchyIdentifierAccess"/> class
        /// </summary>
        public HierarchyIdentifierAccess()
        {
            return;
        }

        /// <summary>
        /// Adds new hierarchy identifier
        /// </summary>
        /// <param name="hierarchyIdentifierDesc">description for the new hierarchy identifier</param>
        /// <returns>returns the details of the hierarchy identifier added</returns>
        public DataTable AddHierarchyIdentifier(string hierarchyIdentifierDesc)
        {
            try
            {
                this.Cmd.ParamClear();
                this.Cmd.AddToParamCollection("I_DESCRIPTION", ParameterDirection.Input, OracleDbType.Varchar2, hierarchyIdentifierDesc);
                this.Cmd.AddToParamCollection("O_DATA", ParameterDirection.Output, OracleDbType.RefCursor);
                return this.Cmd.GetData(ConnectionModel.Schema + ".USER_MANAGER_PKG.ADD_HRCHY_IDENTIFIER", CommandType.StoredProcedure);
            }
            catch
            {
                throw;
            }
        }

        /// <summary>
        /// Updates the specified hierarchy identifier
        /// </summary>
        /// <param name="hierarchyIdentifierId">id of the selected hierarchy identifier</param>
        /// <param name="description">description of the hierarchy identifier</param>
        /// <returns>returns the details of the modified hierarchy identifier</returns>
        public DataTable ModifyHierarchyIdentifier(int hierarchyIdentifierId, string description)
        {
            try
            {
                this.Cmd.ParamClear();
                this.Cmd.AddToParamCollection("I_HRCHY_IDN_ID", ParameterDirection.Input, OracleDbType.Int32, hierarchyIdentifierId);
                this.Cmd.AddToParamCollection("I_DESCRIPTION", ParameterDirection.Input, OracleDbType.Varchar2, description);
                this.Cmd.AddToParamCollection("O_DATA", ParameterDirection.Output, OracleDbType.RefCursor);
                return this.Cmd.GetData(ConnectionModel.Schema + ".USER_MANAGER_PKG.MODIFY_HRCHY_IDENTIFIER", CommandType.StoredProcedure);
            }
            catch
            {
                throw;
            }
        }

        /// <summary>
        /// Removes the specified hierarchy identifier
        /// </summary>
        /// <param name="hierarchyIdentifierId">id of the hierarchy identifier</param>
        /// <returns>status 1 if successful and null if not</returns>
        public int RemoveHierarchyIdentifier(int hierarchyIdentifierId)
        {
            try
            {
                this.Cmd.ParamClear();
                this.Cmd.AddToParamCollection("I_HRCHY_IDN_ID", ParameterDirection.Input, OracleDbType.Int32, hierarchyIdentifierId);
                this.Cmd.AddToParamCollection("O_DATA", ParameterDirection.Output, OracleDbType.Int32);
                return Convert.ToInt32(this.Cmd.Execute(ConnectionModel.Schema + ".USER_MANAGER_PKG.REMOVE_HRCHY_IDENTIFIER", CommandType.StoredProcedure, "O_DATA"));
            }
            catch
            {
                throw;
            }
        }

        /// <summary>
        /// Dynamic Data Access that gets the specified hierarchy identifier
        /// </summary>
        /// <param name="hierarchyIdentifierId">id of the specified hierarchy identifier</param>
        /// <returns>returns a data table containing the details of the specified hierarchy identifier</returns>
        public DataTable GetHierarchyIdentifier(int hierarchyIdentifierId)
        {
            try
            {
                this.Cmd.ParamClear();
                this.Cmd.AddToParamCollection("I_HRCHY_IDN_ID", ParameterDirection.Input, OracleDbType.Int32, hierarchyIdentifierId);
                this.Cmd.AddToParamCollection("O_DATA", ParameterDirection.Output, OracleDbType.RefCursor);
                return this.Cmd.GetData(ConnectionModel.Schema + ".USER_MANAGER_PKG.GET_HRCHY_IDENTIFIER", CommandType.StoredProcedure);
            }
            catch
            {
                throw;
            }
        }

        /// <summary>
        /// Dynamic Data Access that gets the details of all hierarchy identifier
        /// </summary>
        /// <returns>returns a data table containing the details of all hierarchy identifier found on the database</returns>
        public DataTable GetAllHierarchyIdentifier()
        {
            try
            {
                this.Cmd.ParamClear();
                this.Cmd.AddToParamCollection("O_DATA", ParameterDirection.Output, OracleDbType.RefCursor);
                return this.Cmd.GetData(ConnectionModel.Schema + ".USER_MANAGER_PKG.GET_ALL_HRCHY_IDENTIFIER", CommandType.StoredProcedure);
            }
            catch
            {
                throw;
            }
        }
    }
}