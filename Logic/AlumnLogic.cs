using Data;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;

namespace Logic
{
    public class AlumnLogic
    {
        AlumnData objStud = new AlumnData();

        public DataSet showStudent()
        {
            return objStud.showStudent();
        }

        public DataSet showStudentDDL()
        {
            return objStud.showStudentDDL();
        }

        public bool saveStudent(string _tituloAcademico, int _fkPersona)
        {
            return objStud.saveStudent(_tituloAcademico, _fkPersona);
        }

        public bool updateStudent(int v_id, string _alu_titulo_academico, int _tbl_persona_per_id)
        {
            return objStud.updateStudent(v_id, _alu_titulo_academico, _tbl_persona_per_id);
        }

        public bool deleteStudent(int _idStudent)
        {
            return objStud.deleteStudent(_idStudent);
        }
    }
}