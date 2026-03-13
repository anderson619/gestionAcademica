using Data;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;

namespace Logic
{
    public class TeacherLogic
    {
        TeacherData objTea = new TeacherData(); 

        public DataSet showTeacher()
        {
            return objTea.showTeacher();
        }

        public DataSet showTeacherDDL()
        { 
            return objTea.showTeacherDDL();
        }
        public bool saveTeacher(String pro_especialidad, int fk_persona_id)
        {
            return objTea.saveTeacher(pro_especialidad , fk_persona_id);
        }

        public bool updateTeacher(int v_id, string pro_especialidad, int fk_persona_id)
        {
            return objTea.updateTeacher(v_id , pro_especialidad , fk_persona_id);
        }

        public bool deleteTeacher(int v_id)
        {
            return objTea.deleteTeacher(v_id);
        }
    }
}