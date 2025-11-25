namespace KCC.Update_Promo_End_Date.Core.DataAccess
{
    using KCC.Update_Promo_End_Date.Core.Model;
    using Oracle.ManagedDataAccess.Client;
    using System;
    using System.Data;

    /// <summary>
    /// Class Data Identifier Access for Data Access Layer
    /// </summary>
    public class DataIdentifierAccess : ConnectionModel
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="DataIdentifierAccess"/> class
        /// </summary>
        /// <param name="credits">Connection Model Details[Key]</param>
        public DataIdentifierAccess(ConnectionModel credits)
        {
            this.Cmd = new Core.OracleConnection(credits).Cmd;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="DataIdentifierAccess"/> class
        /// </summary>
        public DataIdentifierAccess()
        {
            return;
        }

        /// <summary>
        /// Adds new data identifier
        /// </summary>
        /// <param name="dataIdentifierDesc">description for the new data identifier</param>
        /// <returns>returns the details of the data identifier added</returns>
        public DataTable AddDataIdentifier(string dataIdentifierDesc)
        {
            try
            {
                this.Cmd.ParamClear();
                this.Cmd.AddToParamCollection("I_DESCRIPTION", ParameterDirection.Input, OracleDbType.Varchar2, dataIdentifierDesc);
                this.Cmd.AddToParamCollection("O_DATA", ParameterDirection.Output, OracleDbType.RefCursor);
                return this.Cmd.GetData(ConnectionModel.Schema + ".USER_MANAGER_PKG.ADD_DATA_IDENTIFIER", CommandType.StoredProcedure);
            }
            catch
            {
                throw;
            }
        }

        /// <summary>
        /// Updates the specified data identifier
        /// </summary>
        /// <param name="dataIdentifierId">id of the selected data identifier</param>
        /// <param name="description">description of the data identifier</param>
        /// <returns>returns the details of the modified data identifier</returns>
        public DataTable ModifyDataIdentifier(int dataIdentifierId, string description)
        {
            try
            {
                this.Cmd.ParamClear();
                this.Cmd.AddToParamCollection("I_DATA_IDN_ID", ParameterDirection.Input, OracleDbType.Int32, dataIdentifierId);
                this.Cmd.AddToParamCollection("I_DESCRIPTION", ParameterDirection.Input, OracleDbType.Varchar2, description);
                this.Cmd.AddToParamCollection("O_DATA", ParameterDirection.Output, OracleDbType.RefCursor);
                return this.Cmd.GetData(ConnectionModel.Schema + ".USER_MANAGER_PKG.MODIFY_DATA_IDENTIFIER", CommandType.StoredProcedure);
            }
            catch
            {
                throw;
            }
        }

        /// <summary>
        /// Removes the specified data identifier
        /// </summary>
        /// <param name="dataIdentifierId">id of the data identifier</param>
        /// <returns>status 1 if successful and null if not</returns>
        public int RemoveDataIdentifier(int dataIdentifierId)
        {
            try
            {
                this.Cmd.ParamClear();
                this.Cmd.AddToParamCollection("I_DATA_IDN_ID", ParameterDirection.Input, OracleDbType.Int32, dataIdentifierId);
                this.Cmd.AddToParamCollection("O_DATA", ParameterDirection.Output, OracleDbType.Int32);
                return Convert.ToInt32(this.Cmd.Execute(ConnectionModel.Schema + ".USER_MANAGER_PKG.REMOVE_DATA_IDENTIFIER", CommandType.StoredProcedure, "O_DATA").ToString());
            }
            catch
            {
                throw;
            }
        }

        /// <summary>
        /// Dynamic Data Access that gets the specified data identifier
        /// </summary>
        /// <param name="dataIdentifierId">id of the specified data identifier</param>
        /// <returns>returns a data table containing the details of the specified data identifier</returns>
        public DataTable GetDataIdentifier(int dataIdentifierId)
        {
            try
            {
                this.Cmd.ParamClear();
                this.Cmd.AddToParamCollection("I_DATA_IDN_ID", ParameterDirection.Input, OracleDbType.Int32, dataIdentifierId);
                this.Cmd.AddToParamCollection("O_DATA", ParameterDirection.Output, OracleDbType.RefCursor);
                return this.Cmd.GetData(ConnectionModel.Schema + ".USER_MANAGER_PKG.GET_DATA_IDENTIFIER", CommandType.StoredProcedure);
            }
            catch
            {
                throw;
            }
        }

        /// <summary>
        /// Dynamic Data Access that gets the details of all data identifier
        /// </summary>
        /// <returns>returns a data table containing the details of all data identifier found on the database</returns>
        public DataTable GetAllDataIdentifier()
        {
            try
            {
                this.Cmd.ParamClear();
                this.Cmd.AddToParamCollection("O_DATA", ParameterDirection.Output, OracleDbType.RefCursor);
                return this.Cmd.GetData(ConnectionModel.Schema + ".USER_MANAGER_PKG.GET_ALL_DATA_IDENTIFIER", CommandType.StoredProcedure);
            }
            catch
            {
                throw;
            }
        }
    }
}