using MySql.Data.MySqlClient;
using System;
using Model;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Runtime.Remoting;
using System.Web;

namespace Data
{
    public class UserData
    {
        Persistence objPer = new Persistence();

        public DataSet showUser()
        {
            MySqlDataAdapter objAdapter = new MySqlDataAdapter();
            DataSet objData = new DataSet();
            MySqlCommand objSelectCmd = new MySqlCommand();
            objSelectCmd.Connection = objPer.openConnection();
            objSelectCmd.CommandText = "proSelectUsers";
            objSelectCmd.CommandType = CommandType.StoredProcedure;
            objAdapter.SelectCommand = objSelectCmd;
            objAdapter.Fill(objData);
            objPer.closeConnection();
            return objData;
        }

      

        public bool saveUser(string use_correo , string user_rol , string user_contrasena  , string user_sal ,string user_estado  , int fkpersona )
        {
            bool executed = false;
            int row;
            MySqlCommand objSelectCmd = new MySqlCommand();
            objSelectCmd.Connection = objPer.openConnection();
            objSelectCmd.CommandText = "proInsertUsers"; //sp almacenado
            objSelectCmd.CommandType = CommandType.StoredProcedure;
            objSelectCmd.Parameters.Add("v_correo", MySqlDbType.VarString).Value = use_correo;
            objSelectCmd.Parameters.Add("v_rol", MySqlDbType.VarString).Value = user_rol;
            objSelectCmd.Parameters.Add("v_contrasena", MySqlDbType.VarString).Value = user_contrasena;
            objSelectCmd.Parameters.Add("v_sal", MySqlDbType.VarString).Value = user_sal;
            objSelectCmd.Parameters.Add("v_estado", MySqlDbType.VarString).Value = user_estado;
            objSelectCmd.Parameters.Add("v_tbl_persona_per_id", MySqlDbType.Int32).Value = fkpersona;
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

        public bool updateUser(int usu_id , string use_correo, string user_rol, string user_contrasena, string user_sal, string user_estado, int fkpersona)
        {
            bool executed = false;
            int row;
            MySqlCommand objSelectCmd = new MySqlCommand();
            objSelectCmd.Connection = objPer.openConnection();
            objSelectCmd.CommandText = "proUpdateUsers"; //sp almacenado
            objSelectCmd.CommandType = CommandType.StoredProcedure;
            objSelectCmd.Parameters.Add("v_id", MySqlDbType.Int32).Value = usu_id;
            objSelectCmd.Parameters.Add("v_correo", MySqlDbType.VarString).Value = use_correo;
            objSelectCmd.Parameters.Add("v_rol", MySqlDbType.VarString).Value = user_rol;
            objSelectCmd.Parameters.Add("v_contrasena", MySqlDbType.VarString).Value = user_contrasena;
            objSelectCmd.Parameters.Add("v_sal", MySqlDbType.VarString).Value = user_sal;
            objSelectCmd.Parameters.Add("v_estado", MySqlDbType.VarString).Value = user_estado;
            objSelectCmd.Parameters.Add("v_tbl_persona_per_id", MySqlDbType.Int32).Value = fkpersona;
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

        public bool deleteUser(int v_id)
        {
            bool executed = false;
            int row;

            MySqlCommand objSelectCmd = new MySqlCommand();
            objSelectCmd.Connection = objPer.openConnection();
            objSelectCmd.CommandText = "proDeteleUsers"; //sp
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

        public User showUserMail(string mail)
        {
            User objUser = null;
                
        
            MySqlCommand objSelectCmd = new MySqlCommand();
            objSelectCmd.Connection = objPer.openConnection();
            objSelectCmd.CommandText = "proSelectUserMail"; //sp almacenado
            objSelectCmd.CommandType = CommandType.StoredProcedure;
            objSelectCmd.Parameters.Add("v_mail", MySqlDbType.VarString).Value = mail;
            MySqlDataReader reader = objSelectCmd.ExecuteReader();

            if (!reader.HasRows)
            {
                return objUser;
            }
            else
            {
                while (reader.Read())
                {
                    objUser = new User( reader["usu_correo"].ToString() , 
                        reader["usu_rol"].ToString() , 
                        reader["usu_contrasena"].ToString() ,
                        reader["usu_salt"].ToString() ,
                        reader["usu_estado"].ToString()
                        );
                }
            }

            objPer.closeConnection();
            return objUser;





        }



    }
}