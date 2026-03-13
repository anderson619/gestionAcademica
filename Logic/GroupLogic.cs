using System;
using Data;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data;
using System.Runtime.InteropServices.WindowsRuntime;

namespace Logic
{
    public class GroupLogic
    {
        GroupData objGro = new GroupData(); 

        public DataSet showGroup()
        {
            return objGro.showGroup();
        }

        public DataSet showGroupDDL()
        {
            return objGro.showGroupDDL();
        }

        public bool saveGroup(string gru_nombre, int gru_cupo)
        {
            return objGro.saveGroup(gru_nombre, gru_cupo);
        }

        public bool updateGroup(int v_id , string gru_nombre, int gru_cupo)
        {
            return objGro.updateGroup(v_id, gru_nombre, gru_cupo);

        }

        public bool deleteGroup(int v_id)
        {
            return objGro.deleteGroup(v_id);
        }
    }
}