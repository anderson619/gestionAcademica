using Data;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;

namespace Logic
{
    public class DepartmentLogic
    {
        DepartmentData objDep = new DepartmentData();

        public DataSet showDepartament()
        {
            return objDep.showDepartment();
        }

        public DataSet showDepartamentDDL()
        {
            return objDep.showDepartmentDDL();
        }

        public bool saveDepartment(string dep_nombre, int fkProfesor)
        {
            return objDep.saveDepartment(dep_nombre, fkProfesor);
        }

        public bool updateDepartment(int v_id, string dep_nombre, int fkProfesor)
        {
            return objDep.updateDepartment(v_id, dep_nombre, fkProfesor);
        }

        public bool deleteDepartment(int v_id)
        {
            return objDep.deleteDepartment(v_id);
        }
    }
}