using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Model
{
    public class User
    {
        private string correo;
        private string rol;
        private string contrasena;
        private string salt;
        private string estado;


        public string Correo { get => correo; set => correo = value; }
        public string Rol { get => rol; set => rol = value; }

        public string Contrasena { get => contrasena; set => contrasena = value; }

        public string Salt { get => salt; set => salt = value; }

        public string Estado { get => estado; set => estado = value; }


        public User(string correo, string rol, string contrasena, string salt, string estado)
        {
            this.correo = correo;
            this.rol = rol;
            this.contrasena = contrasena;
            this.salt = salt;
            this.estado = estado;
        }

        public User()
        {

        }
    }
}