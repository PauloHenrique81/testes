using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace CTVAMIL_2.Models
{
    public class ProviderAssignmentSearchKey
    {
       
        
        public Int64 SearchByProviderID { get; set; }
        public Int16 SearchByDoctorID { get; set; }
        public Int16 SearchByNurseID { get; set; }
        public Int16 SearchByRefMonthID { get; set; }


    }
}