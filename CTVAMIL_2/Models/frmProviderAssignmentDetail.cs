using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace CTVAMIL_2.Models
{
    public class frmProviderAssignmentDetail
    {
       
        public int DoctorNurseUpdateIndicator { get; set; }

        public int SelectNurseID { get; set; }
        public int SelectDoctorID { get; set; }
        public string ProviderIDSet { get; set; }
        public int SelectReferenceMonthID { get; set; }

        public int hdnSelectReferenceMonthID { get; set; }

        public string ReturnMsg { get; set; }
        public string hdnReturnMsg { get; set; }
        //public bool IsUpdateNurse { get; set; }
        //public bool IsUpdateDoctor { get; set; }
        //public bool IsUpdateBoth { get; set; }
        public Int16 UpdateNurseDoctorBothBtnValue { get; set; }
    }
}