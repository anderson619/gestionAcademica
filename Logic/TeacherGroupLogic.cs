using System;
using Data;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data;

namespace Logic
{
    public class TeacherGroupLogic
    {
        TeacherGroupData objTg = new TeacherGroupData();

        public DataSet showTeacherGroup()
        {
            return objTg.showTeacherGroup();
        }

        public bool saveTeacherGroup(DateTime fecha, string descripcion, int grupo_id, int profesor_id)
        {
            return objTg.saveTeacherGroup(fecha , descripcion , grupo_id , profesor_id);
        }

        public bool updateTeacherGroup(int v_id, DateTime fecha, string descripcion, int grupo_id, int profesor_id)
        {
            return objTg.updateTeacherGroup(v_id , fecha , descripcion , grupo_id , profesor_id );
        }
        public bool deleteTeacherGroup(int v_id)
        {
            return objTg.deleteTeacherGroup (v_id);
        }
    }
}