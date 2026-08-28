using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace CTVAMIL_2.Models
{
    public class frmReferenceMonthDetail
    {

        public int DoctorNurseUpdateIndicator { get; set; }

        public DateTime ReferenceMonth { get; set; }
        public DateTime StartDate { get; set; }

        public DateTime EndDate { get; set; }
        
        public int ReferenceID { get; set; }

        public int hdnReferenceID { get; set; }

        public Int16 SelectActiveInd { get; set; }
        

        // public string hdnProviderIDSet { get; set; }
    }
}