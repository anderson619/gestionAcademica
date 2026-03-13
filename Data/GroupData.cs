using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Runtime.Remoting;
using System.Web;

namespace Data
{
    public class GroupData
    {

        Persistence objGro = new Persistence();

        public DataSet showGroup()
        {
            MySqlDataAdapter objAdapter = new MySqlDataAdapter();
            DataSet objData = new DataSet();

            MySqlCommand objSelectCmd = new MySqlCommand();
            objSelectCmd.Connection = objGro.openConnection();
            objSelectCmd.CommandText = "proSelectGroup";
            objSelectCmd.CommandType = CommandType.StoredProcedure;
            objAdapter.SelectCommand = objSelectCmd;
            objAdapter.Fill(objData);
            objGro.closeConnection();
            return objData;
        }
        public DataSet showGroupDDL()
        {

            MySqlDataAdapter objAdapter = new MySqlDataAdapter();
            DataSet objData = new DataSet();

            MySqlCommand objSelectCmd = new MySqlCommand();
            objSelectCmd.Connection = objGro.openConnection();
            objSelectCmd.CommandText = "proSelectGroupDDL";
            objSelectCmd.CommandType = CommandType.StoredProcedure;
            objAdapter.SelectCommand = objSelectCmd;
            objAdapter.Fill(objData);
            objGro.closeConnection();
            return objData;
        }

        public bool saveGroup(string gru_nombre, int gru_cupo)
                                           
        {

            bool executed = false;
            int row;

            MySqlCommand objSelectCmd = new MySqlCommand();
            objSelectCmd.Connection = objGro.openConnection();
            objSelectCmd.CommandText = "proInsertGroup"; //sp almacenado
            objSelectCmd.CommandType = CommandType.StoredProcedure;
            objSelectCmd.Parameters.Add("v_nombre", MySqlDbType.String).Value = gru_nombre;
            objSelectCmd.Parameters.Add("v_cupo", MySqlDbType.Int32).Value = gru_cupo;
            

            try
            {
                row = objSelectCmd.ExecuteNonQuery();
                if (row == 1)
                {
                    executed = true;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error " + ex.ToString());
            }
            objGro.closeConnection();
            return executed;

        }

        public bool updateGroup(int v_id, string gru_nombre, int gru_cupo)
        {
            bool executed = false;
            int row;

            MySqlCommand objSelectCmd = new MySqlCommand();
            objSelectCmd.Connection = objGro.openConnection();
            objSelectCmd.CommandText = "proUpdateGroup"; //sp
            objSelectCmd.CommandType = CommandType.StoredProcedure;
            objSelectCmd.Parameters.Add("v_id", MySqlDbType.Int32).Value = v_id;
            objSelectCmd.Parameters.Add("v_nombre", MySqlDbType.String).Value = gru_nombre;
            objSelectCmd.Parameters.Add("v_cupo", MySqlDbType.Int32).Value = gru_cupo;

            try
            {
                row = objSelectCmd.ExecuteNonQuery();
                if (row == 1)
                {
                    executed = true;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error " + ex.ToString());
            }
            objGro.closeConnection();
            return executed;
        }

        public bool deleteGroup(int v_id)
        {
            bool executed = false;
            int row;

            MySqlCommand objSelectCmd = new MySqlCommand();
            objSelectCmd.Connection = objGro.openConnection();
            objSelectCmd.CommandText = "proDeleteGroup"; //sp
            objSelectCmd.CommandType = CommandType.StoredProcedure;
            objSelectCmd.Parameters.Add("v_id", MySqlDbType.Int32).Value = v_id;

            try
            {
                row = objSelectCmd.ExecuteNonQuery();
                if (row == 1)
                {
                    executed = true;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error " + ex.ToString());
            }
            objGro.closeConnection();
            return executed;
        }


    }
}