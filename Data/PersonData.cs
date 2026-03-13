using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlTypes;
using System.Linq;
using System.Web;

namespace Data
{
    public class PersonData
    {
        Persistence objPer = new Persistence();

        public DataSet showPerson()
        {
            MySqlDataAdapter objAdapter = new MySqlDataAdapter();
            DataSet objData = new DataSet();
            MySqlCommand objSelectCmd = new MySqlCommand();
            objSelectCmd.Connection = objPer.openConnection();
            objSelectCmd.CommandText = "proSelectPerson";
            objSelectCmd.CommandType = CommandType.StoredProcedure;
            objAdapter.SelectCommand = objSelectCmd;
            objAdapter.Fill(objData);
            objPer.closeConnection();
            return objData;
        }

        public DataSet showPersonDDL()
        {
            MySqlDataAdapter objAdapter = new MySqlDataAdapter();
            DataSet objData = new DataSet();
            MySqlCommand objSelectCmd = new MySqlCommand();
            objSelectCmd.Connection = objPer.openConnection();
            objSelectCmd.CommandText = "proSelectPersonDDL";
            objSelectCmd.CommandType = CommandType.StoredProcedure;
            objAdapter.SelectCommand = objSelectCmd;
            objAdapter.Fill(objData);
            objPer.closeConnection();
            return objData;
        }


        public bool savePerson(string per_nombres, string per_apellidos, string per_direccion, string per_telefono)
        {
            bool executed = false;
            int row;
            MySqlCommand objSelectCmd = new MySqlCommand();
            objSelectCmd.Connection = objPer.openConnection();
            objSelectCmd.CommandText = "proInsertPerson"; //sp almacenado
            objSelectCmd.CommandType = CommandType.StoredProcedure;
            objSelectCmd.Parameters.Add("v_nombres", MySqlDbType.VarString).Value = per_nombres;
            objSelectCmd.Parameters.Add("v_apellidos", MySqlDbType.VarString).Value = per_apellidos;
            objSelectCmd.Parameters.Add("v_direccion", MySqlDbType.VarString).Value = per_direccion;
            objSelectCmd.Parameters.Add("v_telefono", MySqlDbType.VarString).Value = per_telefono;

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
                Console.WriteLine("Error" + ex.ToString());
            }
            objPer.closeConnection();
            return executed;
        }

        public bool updatePerson(int per_id, string per_nombres , string per_apellidos, string per_direccion, string per_telefono)
        {
            bool executed = false;
            int row;

            MySqlCommand objSelectCmd = new MySqlCommand();
            objSelectCmd.Connection = objPer.openConnection();
            objSelectCmd.CommandText = "proUpdatePerson"; //sp
            objSelectCmd.CommandType = CommandType.StoredProcedure;
            objSelectCmd.Parameters.Add("v_id", MySqlDbType.Int32).Value = per_id;
            objSelectCmd.Parameters.Add("v_nombres", MySqlDbType.VarString).Value = per_nombres;
            objSelectCmd.Parameters.Add("v_apellidos", MySqlDbType.VarString).Value = per_apellidos;
            objSelectCmd.Parameters.Add("v_direccion", MySqlDbType.VarString).Value = per_direccion;
            objSelectCmd.Parameters.Add("v_telefono", MySqlDbType.VarString).Value = per_telefono;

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
                Console.WriteLine("Error" + ex.ToString());
            }

            objPer.closeConnection();
            return executed;
        }

        public bool deletePerson(int v_id)
        {
            bool executed = false;
            int row;

            MySqlCommand objSelectCmd = new MySqlCommand();
            objSelectCmd.Connection = objPer.openConnection();
            objSelectCmd.CommandText = "proDeletePerson "; //sp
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
                Console.WriteLine("Error" + ex.ToString());
            }
            objPer.closeConnection();
            return executed;
        }
    }
}