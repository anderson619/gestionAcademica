using System;
using Data;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data;

namespace Logic
{
    public class SubjectLogic
    {
        SubjectData objSubj = new SubjectData();


        public DataSet showSubject()
        {
            return objSubj.showSubject();
        }

        public DataSet showSubjectDDL()
        {
            return objSubj.showSubjectDDL();
        }
        public bool saveSubject(string _asi_codigo, string _asi_nombre, int _asi_num_creditos, int _fkgroup)
        {
            return objSubj.saveSubject(_asi_codigo, _asi_nombre, _asi_num_creditos, _fkgroup);
        }

        public bool updateSubject(int asi_id, string _sub_codigo, string _sub_nombre, int _sub_num_creditos, int _tbl_grupo_gru_id)
        {
            return objSubj.updateSubject(asi_id, _sub_codigo, _sub_nombre, _sub_num_creditos, _tbl_grupo_gru_id);
        }

        public bool deleteSubject(int _idSubject)
        {
            return objSubj.deleteSubject(_idSubject);
        }

















    }
}