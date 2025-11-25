namespace KCC.Update_Promo_End_Date.Core.DataAccess
{
    using KCC.Update_Promo_End_Date.Core.Model;
    using KCC.MIS.Core.ConHelper.ManagedOracle;
    using Oracle.ManagedDataAccess.Client;
    using System;
    using System.Data;

    /// <summary>
    /// Class Action for Data Access Layer
    /// </summary>
    public class ActionAccess : ConnectionModel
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
        public ActionAccess(ConnectionModel credits)
        {
            this._connect = new Core.OracleConnection(credits);
            this._cmd = this._connect.Cmd;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ActionAccess"/> class
        /// </summary>
        public ActionAccess()
        {
            return;
        }

        /// <summary>
        /// Gets the details of all Actions
        /// </summary>
        /// <returns>Returns data containing the details of all actions found on the database</returns>
        public DataTable GetAllActions()
        {
            try
            {
                this._cmd.ParamClear();
                this._cmd.AddToParamCollection("O_DATA", ParameterDirection.Output, OracleDbType.RefCursor);
                return this._cmd.GetData(ConnectionModel.Schema + ".USER_MANAGER_PKG.GET_ALL_ACTION", CommandType.StoredProcedure);
            }
            catch
            {
                throw;
            }
        }

        /// <summary>
        /// Gets the details of the selected Action
        /// </summary>
        /// <param name="actionId">ID of the selected Action</param>
        /// <returns>Returns the details of the specified action</returns>
        public DataTable GetAction(int? actionId)
        {
            try
            {
                this._cmd.ParamClear();
                this._cmd.AddToParamCollection("I_ACTION_ID", ParameterDirection.Input, OracleDbType.Int32, actionId);
                this._cmd.AddToParamCollection("O_DATA", ParameterDirection.Output, OracleDbType.RefCursor);
                return this._cmd.GetData(ConnectionModel.Schema + ".USER_MANAGER_PKG.GET_ACTION", CommandType.StoredProcedure);
            }
            catch
            {
                throw;
            }
        }

        /// <summary>
        /// Adds new action
        /// </summary>
        /// <param name="actionModel">Model object for action</param>
        /// <returns>returns the details of the action added</returns>
        public DataTable AddAction(ActionModel actionModel)
        {
            try
            {
                this._cmd.ParamClear();
                this._cmd.AddToParamCollection("I_ACTION_NAME", ParameterDirection.Input, OracleDbType.Varchar2, actionModel.Name);
                this._cmd.AddToParamCollection("I_DESCRIPTION", ParameterDirection.Input, OracleDbType.Varchar2, actionModel.Description);
                this._cmd.AddToParamCollection("I_USER_ID", ParameterDirection.Input, OracleDbType.Int32, this._connect.UserId);
                this._cmd.AddToParamCollection("O_DATA", ParameterDirection.Output, OracleDbType.RefCursor);
                return this._cmd.GetData(ConnectionModel.Schema + ".USER_MANAGER_PKG.ADD_ACTION", CommandType.StoredProcedure);
            }
            catch
            {
                throw;
            }
        }

        /// <summary>
        /// Updates the specified action
        /// </summary>
        /// <param name="actionModel">Model object for action</param>
        /// <returns>returns the details of the modified action</returns>
        public DataTable ModifyAction(ActionModel actionModel)
        {
            try
            {
                this._cmd.ParamClear();
                this._cmd.AddToParamCollection("I_ACTION_ID", ParameterDirection.Input, OracleDbType.Int32, actionModel.Id);
                this._cmd.AddToParamCollection("I_ACTION_NAME", ParameterDirection.Input, OracleDbType.Varchar2, actionModel.Name);
                this._cmd.AddToParamCollection("I_DESCRIPTION", ParameterDirection.Input, OracleDbType.Varchar2, actionModel.Description);
                this._cmd.AddToParamCollection("I_USER_ID", ParameterDirection.Input, OracleDbType.Int32, this._connect.UserId);
                this._cmd.AddToParamCollection("O_DATA", ParameterDirection.Output, OracleDbType.RefCursor);
                return this._cmd.GetData(ConnectionModel.Schema + ".USER_MANAGER_PKG.MODIFY_ACTION", CommandType.StoredProcedure);
            }
            catch
            {
                throw;
            }
        }

        /// <summary>
        /// Removes the specified action
        /// </summary>
        /// <param name="actionId">id of the action</param>
        /// <returns>status 1 if successful and null if not</returns>
        public int RemoveAction(int? actionId)
        {
            try
            {
                this._cmd.ParamClear();
                this._cmd.AddToParamCollection("I_ACTION_ID", ParameterDirection.Input, OracleDbType.Int32, actionId);
                this._cmd.AddToParamCollection("O_DATA", ParameterDirection.Output, OracleDbType.Int32);
                return Convert.ToInt32(this._cmd.Execute(ConnectionModel.Schema + ".USER_MANAGER_PKG.REMOVE_ACTION", CommandType.StoredProcedure, "O_DATA").ToString());
            }
            catch
            {
                throw;
            }
        }
    }
}