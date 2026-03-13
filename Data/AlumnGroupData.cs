using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data.SqlTypes;
using System.Data;
using System.Linq;
using System.Web;

namespace Data
{
    public class AlumnGroupData
    {
        Persistence objPer = new Persistence();

        public DataSet showAlumnGroup()
        {
            MySqlDataAdapter objAdapter = new MySqlDataAdapter();
            DataSet objData = new DataSet();
            MySqlCommand objSelectCmd = new MySqlCommand();
            objSelectCmd.Connection = objPer.openConnection();
            objSelectCmd.CommandText = "proSelectAlumnGroup";
            objSelectCmd.CommandType = CommandType.StoredProcedure;
            objAdapter.SelectCommand = objSelectCmd;
            objAdapter.Fill(objData);
            objPer.closeConnection();
            return objData;
        }

        public DataSet showAlumnGroupDDL()
        {
            MySqlDataAdapter objAdapter = new MySqlDataAdapter();
            DataSet objData = new DataSet();
            MySqlCommand objSelectCmd = new MySqlCommand();
            objSelectCmd.Connection = objPer.openConnection();
            objSelectCmd.CommandText = "proSelectAlumnGroupALL";
            objSelectCmd.CommandType = CommandType.StoredProcedure;
            objAdapter.SelectCommand = objSelectCmd;
            objAdapter.Fill(objData);
            objPer.closeConnection();
            return objData;
        }

        public bool saveAlumnGroup(string _descripcion, string _estado, int _tbl_grupo_gru_id, int _tbl_alumno_alu_id)
        {
            bool executed = false;
            int row;
            MySqlCommand objSelectCmd = new MySqlCommand();
            objSelectCmd.Connection = objPer.openConnection();
            objSelectCmd.CommandText = "proInsertAlumnGroup"; //sp almacenado
            objSelectCmd.CommandType = CommandType.StoredProcedure;
            objSelectCmd.Parameters.Add("v_descripcion", MySqlDbType.VarString).Value = _descripcion;
            objSelectCmd.Parameters.Add("v_estado", MySqlDbType.VarString).Value = _estado;
            objSelectCmd.Parameters.Add("v_tbl_grupo_gru_id", MySqlDbType.Int32).Value = _tbl_grupo_gru_id;
            objSelectCmd.Parameters.Add("v_tbl_alumno_alu_id", MySqlDbType.Int32).Value = _tbl_alumno_alu_id;
            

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

        public bool updateAlumnGroup(int alu_gru_idX, string _descripcionX, string _estadoX, int _tbl_grupo_gru_idX, int _tbl_alumno_alu_idX)
        {
            bool executed = false;
            int row;

            MySqlCommand objSelectCmd = new MySqlCommand();
            objSelectCmd.Connection = objPer.openConnection();
            objSelectCmd.CommandText = "proUpdateAlumnGroup"; //sp
            objSelectCmd.CommandType = CommandType.StoredProcedure;
            objSelectCmd.Parameters.Add("v_id", MySqlDbType.Int32).Value = alu_gru_idX;
            objSelectCmd.Parameters.Add("v_descripcion", MySqlDbType.VarString).Value = _descripcionX;
            objSelectCmd.Parameters.Add("v_estado", MySqlDbType.VarString).Value = _estadoX;
            objSelectCmd.Parameters.Add("v_tbl_alumno_alu_id", MySqlDbType.Int32).Value = _tbl_alumno_alu_idX;
            objSelectCmd.Parameters.Add("v_tbl_grupo_gru_id", MySqlDbType.Int32).Value = _tbl_grupo_gru_idX;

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

        public bool deleteAlumnGroup(int _idAlumngroup)
        {
            bool executed = false;
            int row;

            MySqlCommand objSelectCmd = new MySqlCommand();
            objSelectCmd.Connection = objPer.openConnection();
            objSelectCmd.CommandText = "proDeleteAlumnGroup"; //sp
            objSelectCmd.CommandType = CommandType.StoredProcedure;
            objSelectCmd.Parameters.Add("v_id", MySqlDbType.Int32).Value = _idAlumngroup;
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