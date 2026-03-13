using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;

namespace Data
{
    public class SubjectData
    {
       
        Persistence objSub = new Persistence();

        public DataSet showSubject()
        {
            MySqlDataAdapter objAdapter = new MySqlDataAdapter();
            DataSet objData = new DataSet();
            MySqlCommand objSelectCmd = new MySqlCommand();
            objSelectCmd.Connection = objSub.openConnection();
            objSelectCmd.CommandText = "proSelectSubject";
            objSelectCmd.CommandType = CommandType.StoredProcedure;
            objAdapter.SelectCommand = objSelectCmd;
            objAdapter.Fill(objData);
            objSub.closeConnection();
            return objData;
        }

        public DataSet showSubjectDDL()
        {
            MySqlDataAdapter objAdapter = new MySqlDataAdapter();
            DataSet objData = new DataSet();

            MySqlCommand objSelectCmd = new MySqlCommand();
            objSelectCmd.Connection = objSub.openConnection();
            objSelectCmd.CommandText = "proSelectSubjectDDL";
            objSelectCmd.CommandType = CommandType.StoredProcedure;
            objAdapter.SelectCommand = objSelectCmd;
            objAdapter.Fill(objData);
            objSub.closeConnection();
            return objData;

        }

        public bool saveSubject(string _asi_codigo, string _asi_nombre, int _asi_num_creditos, int _fkgroup)
        {
            bool executed = false;
            int row;
            MySqlCommand objSelectCmd = new MySqlCommand();
            objSelectCmd.Connection = objSub.openConnection();
            objSelectCmd.CommandText = "proInsertSubject"; //sp almacenado
            objSelectCmd.CommandType = CommandType.StoredProcedure;
            objSelectCmd.Parameters.Add("v_codigo", MySqlDbType.VarString).Value = _asi_codigo;
            objSelectCmd.Parameters.Add("v_nombre", MySqlDbType.VarString).Value = _asi_nombre;
            objSelectCmd.Parameters.Add("v_num_creditos", MySqlDbType.Int32).Value = _asi_num_creditos;
            objSelectCmd.Parameters.Add("v_tbl_grupo_gru_id", MySqlDbType.VarString).Value = _fkgroup;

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
            objSub.closeConnection();
            return executed;
        }

        public bool updateSubject(int asi_id, string _asi_codigo, string _asi_nombre, int _asi_num_creditos, int _fkgroup)
        {
            bool executed = false;
            int row;

            MySqlCommand objSelectCmd = new MySqlCommand();
            objSelectCmd.Connection = objSub.openConnection();
            objSelectCmd.CommandText = "proUpdateSubject"; //sp
            objSelectCmd.CommandType = CommandType.StoredProcedure;
            objSelectCmd.Parameters.Add("v_id", MySqlDbType.Int32).Value = asi_id;
            objSelectCmd.Parameters.Add("v_codigo", MySqlDbType.VarString).Value = _asi_codigo;
            objSelectCmd.Parameters.Add("v_nombre", MySqlDbType.VarString).Value = _asi_nombre;
            objSelectCmd.Parameters.Add("v_num_creditos", MySqlDbType.Int32).Value = _asi_num_creditos;
            objSelectCmd.Parameters.Add("v_tbl_grupo_gru_id", MySqlDbType.VarString).Value = _fkgroup;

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

            objSub.closeConnection();
            return executed;
        }

        public bool deleteSubject(int _idSubject)
        {
            bool executed = false;
            int row;

            MySqlCommand objSelectCmd = new MySqlCommand();
            objSelectCmd.Connection = objSub.openConnection();
            objSelectCmd.CommandText = "proDeleteSubject"; //sp
            objSelectCmd.CommandType = CommandType.StoredProcedure;
            objSelectCmd.Parameters.Add("asi_id", MySqlDbType.Int32).Value = _idSubject;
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
            objSub.closeConnection();
            return executed;
        }
    }
}