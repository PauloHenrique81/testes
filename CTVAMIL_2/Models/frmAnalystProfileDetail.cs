using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;

namespace CTVAMIL_2.Models
{
    public class frmAnalystProfileDetail
    {
        public int Prof_callingUserID { get; set; }
        public int Prof_UserDetailID { get; set; }
        public string Prof_ManagerID { get; set; }
        public string Prof_ManagerName { get; set; }
        [Required(ErrorMessage = "Primeiro nome é obrigatório. ")]
        public string Prof_FirstName { get; set; }

        [Required(ErrorMessage = "Último nome é obrigatório. ")]
        public string Prof_LastName { get; set; }

        [Required( ErrorMessage = "Login do Usuário é obrigatório e deve ser único.")]        
        public string Prof_LoginName { get; set; }
      
        public int Prof_DeptID { get; set; }
        public string Prof_DeptName { get; set; }
        public int Prof_TeamID { get; set; }
        public string Prof_TeamName { get; set; }
        public int Prof_RoleID { get; set; }
        public bool Prof_IsActive { get; set; }
        public string Prof_AddBy { get; set; }
        public string Prof_AddDate { get; set; }
        public string Prof_ChangeBy { get; set; }
        public string Prof_ChangeDate { get; set; }

        [Required(ErrorMessage = "Superior Imediato é obrigatório.")]
        public int SelectManagerID { get; set; }        
      
        public Int16 SelectProfileStatusID { get; set; }

        public int Prof_StatusID { get; set; }

        public Int16 SelectReviewerRoleID { get; set; }

        public Int16 SelectReviewerTypeID { get; set; }
        public Int16 SelectTeamID { get; set; }
         
              
        public bool IsNurse { get; set; }

        public bool IsDoctor { get; set; }
         

        public bool IsReviewer { get; set; }        

        public bool IsSupervisor { get; set; }
        public bool IsProviderAssigner { get; set; }

        public bool IsCoordinator { get; set; }
        
        public int SelectNurseTitleID { get; set; }
        
        public string Prof_NurseTitleID { get; set; }

        public bool IsActiveInactive { get; set; }
        public string ReturnMsg { get; set; }
        public string hdnReturnMsg { get; set; }
    }
}