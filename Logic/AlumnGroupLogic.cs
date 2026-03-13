using Data;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;

namespace Logic
{
    public class AlumnGroupLogic
    {
        AlumnGroupData objAlGru = new AlumnGroupData();

        public DataSet showAlumnGroup()
        {
            return objAlGru.showAlumnGroup();
        }

        public DataSet showAlumnGroupDDL()
        {
            return objAlGru.showAlumnGroupDDL();
        }

        public bool saveAlumnGroup(string _descripcion, string _estado, int _tbl_grupo_gru_id, int _tbl_alumno_alu_id)
        {
            return objAlGru.saveAlumnGroup(_descripcion, _estado, _tbl_grupo_gru_id, _tbl_alumno_alu_id);
        }

        public bool updateAlumnGroup(int alu_gru_idX, string _descripcionX, string _estadoX, int _tbl_grupo_gru_idX, int _tbl_alumno_alu_idX)

        {
            return objAlGru.updateAlumnGroup(alu_gru_idX, _descripcionX, _estadoX, _tbl_grupo_gru_idX, _tbl_alumno_alu_idX);

        }

        public bool deleteAlumnGroup(int _idAlumngroup)
        {
            return objAlGru.deleteAlumnGroup(_idAlumngroup);
        }








    }
}