using Data;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;

namespace Logic
{
    public class PersonLogic
    {
        PersonData objPer = new PersonData();

        public DataSet showPerson()
        {
            return objPer.showPerson();
        }

        public DataSet showPersonDDL()
        {
            return objPer.showPersonDDL();
        }

        public bool  savePerson(string per_nombres, string per_apellidos, string per_direccion, string per_telefono) {

            return objPer.savePerson(per_nombres, per_apellidos, per_direccion, per_telefono);

        }

        public bool updatePerson(int per_id, string per_nombres, string per_apellidos, string per_direccion, string per_telefono)
        {
            return objPer.updatePerson(per_id , per_nombres , per_apellidos , per_direccion , per_telefono);
        
        }

        public bool deletePerson(int per_id)
        {
            return objPer.deletePerson(per_id);
        }













    }
}