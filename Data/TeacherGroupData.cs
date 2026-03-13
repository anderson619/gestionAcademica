using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Runtime.Remoting;
using System.Web;

namespace Data
{
    public class TeacherGroupData
    {
        Persistence objPer = new Persistence();

        public DataSet showTeacherGroup()
        {
            MySqlDataAdapter objAdapter = new MySqlDataAdapter();
            DataSet objData = new DataSet();

            MySqlCommand objSelectCmd = new MySqlCommand();
            objSelectCmd.Connection = objPer.openConnection();
            objSelectCmd.CommandText = "proSelectTeacherGroup";
            objSelectCmd.CommandType = CommandType.StoredProcedure;
            objAdapter.SelectCommand = objSelectCmd;
            objAdapter.Fill(objData);
            objPer.closeConnection();
            return objData;

        }

        public bool saveTeacherGroup(DateTime fecha , string descripcion , int grupo_id , int profesor_id)
        {

            bool executed = false;
            int row;

            MySqlCommand objSelectCmd = new MySqlCommand();
            objSelectCmd.Connection = objPer.openConnection();
            objSelectCmd.CommandText = "proInsertTeacherGroup"; //sp almacenado
            objSelectCmd.CommandType = CommandType.StoredProcedure;
            objSelectCmd.Parameters.Add("v_fecha", MySqlDbType.DateTime).Value = fecha;
            objSelectCmd.Parameters.Add("v_descripcion", MySqlDbType.String).Value = descripcion;
            objSelectCmd.Parameters.Add("v_tbl_grupo_gru_id", MySqlDbType.Int32).Value = grupo_id;
            objSelectCmd.Parameters.Add("v_tbl_profesor_pro_id", MySqlDbType.Int32).Value = profesor_id;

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
            objPer.closeConnection();
            return executed;

        }

        public bool updateTeacherGroup(int v_id, DateTime fecha, string descripcion, int grupo_id,
                                                    int profesor_id)
        {
            bool executed = false;
            int row;

            MySqlCommand objSelectCmd = new MySqlCommand();
            objSelectCmd.Connection = objPer.openConnection();
            objSelectCmd.CommandText = "proUpdateTeacherGroup"; //sp
            objSelectCmd.CommandType = CommandType.StoredProcedure;
            objSelectCmd.Parameters.Add("v_id", MySqlDbType.Int32).Value = v_id;
            objSelectCmd.Parameters.Add("v_fecha", MySqlDbType.DateTime).Value = fecha;
            objSelectCmd.Parameters.Add("v_descripcion", MySqlDbType.String).Value = descripcion;
            objSelectCmd.Parameters.Add("v_tbl_grupo_gru_id", MySqlDbType.Int32).Value = grupo_id;
            objSelectCmd.Parameters.Add("v_tbl_profesor_pro_id", MySqlDbType.Int32).Value = profesor_id;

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
            objPer.closeConnection();
            return executed;
        }

        public bool deleteTeacherGroup(int v_id)
        {
            bool executed = false;
            int row;

            MySqlCommand objSelectCmd = new MySqlCommand();
            objSelectCmd.Connection = objPer.openConnection();
            objSelectCmd.CommandText = "proDeteleTeacherGroup"; //sp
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
            objPer.closeConnection();
            return executed;
        }
}
}