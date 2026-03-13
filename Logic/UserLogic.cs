using Data;
using Model;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Runtime.InteropServices.WindowsRuntime;
using System.Web;

namespace Logic
{
    public class UserLogic
    {
        UserData objUser = new UserData();  

        public DataSet showUser()
        {
            return objUser.showUser();
        }

       

        public bool saveUser(string use_correo, string user_rol, string user_contrasena, string user_sal, string user_estado, int fkpersona)
        {
            return objUser.saveUser(use_correo , user_rol , user_contrasena , user_sal , user_estado ,  fkpersona);
        }

        public bool updateUser(int use_id , string use_correo, string user_rol, string user_contrasena, string user_sal, string user_estado, int fkpersona)
        {
            return objUser.updateUser(use_id , use_correo, user_rol, user_contrasena, user_sal, user_estado, fkpersona);
        }

        public bool deleteUser(int id)
        {
            return objUser.deleteUser(id);
        }

        public User showUserMail(string mail)
        {
            return objUser.showUserMail(mail);
        }

    }
}