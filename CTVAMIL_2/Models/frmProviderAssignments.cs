using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace CTVAMIL_2.Models
{
    public class frmProviderAssignments
    {
        public int SelectNurseID { get; set; }
        public int SelectDoctorID { get; set; }

        public string txtSearchProvider { get; set; }
        public string hdntxtSearchProvider { get; set; }

        public int SelectReferenceMonthID { get; set; }

        public int ClaimRuleObjectId { get; set; }

    }
}