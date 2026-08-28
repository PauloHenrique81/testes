using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace CTVAMIL_2.Models
{
    public class frmProviderUpload
    {
        
         public string ProviderUploadMsg { get; set; }
        public string hdnProviderUploadMsg { get; set; }
        public string MissingUserDetailIDs { get; set; }
        public string DuplicateDoctorNurseIDs { get; set; }
       // public DateTime ReferenceMonth { get; set; }
        public Int16 SelectReferenceMonthID { get; set; }

        public DateTime SelectedReferenceMonth { get; set; }
    }
}