namespace KCC.Update_Promo_End_Date.Core.DataAccess
{
    using KCC.Update_Promo_End_Date.Core.Model;
    using Oracle.ManagedDataAccess.Client;
    using System;
    using System.Data;

    /// <summary>
    /// Class Organization Hierarchy Access for Data Access Layer
    /// </summary>
    public class OrgHierarchyAccess : ConnectionModel
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="OrgHierarchyAccess"/> class
        /// </summary>
        /// <param name="credits">Connection Model Details[Key]</param>
        public OrgHierarchyAccess(ConnectionModel credits)
        {
            this.Cmd = new Core.OracleConnection(credits).Cmd;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="OrgHierarchyAccess"/> class
        /// </summary>
        public OrgHierarchyAccess()
        {
            return;
        }

        /// <summary>
        /// Adds new organization hierarchy
        /// </summary>
        /// <param name="orgHierarchyModel">Model object for organization hierarchy</param>
        /// <returns>returns the details of the organization hierarchy added</returns>
        public DataTable AddOrgHierarchy(OrgHierarchyModel orgHierarchyModel)
        {
            try
            {
                this.Cmd.ParamClear();
                this.Cmd.AddToParamCollection("I_PARENT_ID", ParameterDirection.Input, OracleDbType.Int32, orgHierarchyModel.ParentId);
                this.Cmd.AddToParamCollection("I_REFERENCE_ID", ParameterDirection.Input, OracleDbType.Int32, orgHierarchyModel.ReferenceId);
                this.Cmd.AddToParamCollection("I_HRCHY_IDN_ID", ParameterDirection.Input, OracleDbType.Int32, orgHierarchyModel.HierarchyIdentifierId);
                this.Cmd.AddToParamCollection("O_DATA", ParameterDirection.Output, OracleDbType.RefCursor);
                return this.Cmd.GetData(ConnectionModel.Schema + ".USER_MANAGER_PKG.ADD_ORG_HIERARCHY", CommandType.StoredProcedure);
            }
            catch
            {
                throw;
            }
        }

        /// <summary>
        /// Updates the specified organization hierarchy
        /// </summary>
        /// <param name="orgHierarchyModel">Model object for organization hierarchy</param>
        /// <returns>returns the details of the modified organization hierarchy</returns>
        public DataTable ModifyOrgHierarchy(OrgHierarchyModel orgHierarchyModel)
        {
            try
            {
                this.Cmd.ParamClear();
                this.Cmd.AddToParamCollection("I_ORG_HRCHY_ID", ParameterDirection.Input, OracleDbType.Int32, orgHierarchyModel.Id);
                this.Cmd.AddToParamCollection("I_PARENT_ID", ParameterDirection.Input, OracleDbType.Int32, orgHierarchyModel.ParentId);
                this.Cmd.AddToParamCollection("I_REFERENCE_ID", ParameterDirection.Input, OracleDbType.Int32, orgHierarchyModel.ReferenceId);
                this.Cmd.AddToParamCollection("I_HRCHY_IDN_ID", ParameterDirection.Input, OracleDbType.Int32, orgHierarchyModel.HierarchyIdentifierId);
                this.Cmd.AddToParamCollection("O_DATA", ParameterDirection.Output, OracleDbType.RefCursor);
                return this.Cmd.GetData(ConnectionModel.Schema + ".USER_MANAGER_PKG.MODIFY_ORG_HIERARCHY", CommandType.StoredProcedure);
            }
            catch
            {
                throw;
            }
        }

        /// <summary>
        /// Removes the specified organization hierarchy
        /// </summary>
        /// <param name="orgHierarchyId">id of the organization hierarchy</param>
        /// <returns>status 1 if successful and null if not</returns>
        public int RemoveOrgHierarchy(int orgHierarchyId)
        {
            try
            {
                this.Cmd.ParamClear();
                this.Cmd.AddToParamCollection("I_ORG_HRCHY_ID", ParameterDirection.Input, OracleDbType.Int32, orgHierarchyId);
                this.Cmd.AddToParamCollection("O_DATA", ParameterDirection.Output, OracleDbType.Int32);
                return Convert.ToInt32(this.Cmd.Execute(ConnectionModel.Schema + ".USER_MANAGER_PKG.REMOVE_ORG_HIERARCHY", CommandType.StoredProcedure, "O_DATA").ToString());
            }
            catch
            {
                throw;
            }
        }

        /// <summary>
        /// Dynamic Data Access that gets the specified organization hierarchy
        /// </summary>
        /// <param name="orgHierarchyId">id of the specified organization hierarchy</param>
        /// <returns>returns a data table containing the details of the specified organization hierarchy</returns>
        public DataTable GetOrgHierarchy(int orgHierarchyId)
        {
            try
            {
                this.Cmd.ParamClear();
                this.Cmd.AddToParamCollection("I_ORG_HRCHY_ID", ParameterDirection.Input, OracleDbType.Int32, orgHierarchyId);
                this.Cmd.AddToParamCollection("O_DATA", ParameterDirection.Output, OracleDbType.RefCursor);
                return this.Cmd.GetData(ConnectionModel.Schema + ".USER_MANAGER_PKG.GET_ORG_HIERARCHY", CommandType.StoredProcedure);
            }
            catch
            {
                throw;
            }
        }

        /// <summary>
        /// Dynamic Data Access that gets the details of all organization hierarchy
        /// </summary>
        /// <returns>returns a data table containing the details of all organization hierarchy found on the database</returns>
        public DataTable GetAllOrgHierarchy()
        {
            try
            {
                this.Cmd.ParamClear();
                this.Cmd.AddToParamCollection("O_DATA", ParameterDirection.Output, OracleDbType.RefCursor);
                return this.Cmd.GetData(ConnectionModel.Schema + ".USER_MANAGER_PKG.GET_ALL_ORG_HIERARCHY", CommandType.StoredProcedure);
            }
            catch
            {
                throw;
            }
        }
    }
}