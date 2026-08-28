using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace CTVAMIL_2.Models
{
    public class Index
    {
        //KPI Cards
        public int TotalActiveClaims { get; set; }
        public int TotalActiveAssigned { get; set; }
        public int TotalActiveUnassigned { get; set; }
        public int ActiveAssignedToUser { get; set; }
        public string DollarsActiveClaimsAssignedToUserFMT { get; set; }
        public decimal? DollarsActiveClaimsAssignedToUser { get; set; }
        public string DollarsTotalActiveClaimsFMT { get; set; }
        public decimal? DollarsTotalActiveClaims { get; set; }
        public string DollarsTotalActiveAssignedClaimsFMT { get; set; }
        public decimal? DollarsTotalActiveAssignedClaims { get; set; }
        public string DollarsTotalActiveUnassignedClaimsFMT { get; set; }
        public decimal? DollarsTotalActiveUnassignedClaims { get; set; }
        public int TotalClaimsWithStatus { get; set; }
        public int TotalActiveClaimsRuleHit { get; set; }
        public int TotalActiveClaimsRuleHitUser { get; set; }
        public string TotalDollarsActiveClaimsAssignedFMT { get; set; }
        public decimal? TotalDollarsActiveClaimsAssigned { get; set; }

        public string TotalActiveClaimsFMT { get; set; }
        public string TotalActiveAssignedFMT { get; set; }
        public string TotalActiveUnassignedFMT { get; set; }
        public string ActiveAssignedToUserFMT { get; set; }
        public string TotalClaimsWithStatusFMT { get; set; }
        
                                        



        ////uspKpiClaimCountByRule
        //public int ClaimCount { get; set; }
        //public string Abbreviation { get; set; }

        ////uspKpiClaimDollarsByRule
        //public string DollarAmount { get; set; }
        //public string Abbreviation { get; set; }

        //Claim Review fields
        public Int64 ClaimHeaderID { get; set; }
        public Int64? ClaimNumber { get; set; }
        public string Status { get; set; }
        public string DueDate { get; set; }
        public string DueDateFormatted { get; set; }
        public string DueDateStatusColor { get; set; }
        public string DueDateWithColor { get; set; }
        public string AssignedToID { get; set; }
        public string AssignedToName { get; set; }
        public Int64? ProviderID { get; set; }
        public string ProviderName { get; set; }
        public Int64? Batch { get; set; }
        public string BeneficiaryID { get; set; }
        public string BeneficiaryName { get; set; }
        public string Rule { get; set; }
        public decimal? QuantityBilled { get; set; }
        public decimal? QuantityApproved { get; set; }
        public decimal? BilledAmount { get; set; }
        public decimal? ApprovedAmount { get; set; }
        public decimal? ValCalculado { get; set; }
        public Int64? DenialID { get; set; }
        public string Comments { get; set; }

        public int ClaimDenialCode { get; set; }
        public string ReferralMonth { get; set; }
        public string Identifier { get; set; }
        public string ClaimType { get; set; }
        public string Treatment { get; set; }
        public string HasAttachment { get; set; }
        public Int64? InformedProcedureCode { get; set; }
        public string InformedProcedureName { get; set; }
        public Int64? SisAmilProcedureCode { get; set; }
        public string SisAmilProcedureName { get; set; }

        public string Position { get; set; }

        public string ItemRealizationDate { get; set; }

        public int? JustificationCode { get; set; }
        public string PositionTitle { get; set; }
        public string RuleAbbreviation { get; set; }
        public string RuleName { get; set; }

        public Int64? AccountNumber { get; set; }
        public string Senha { get; set; }
        public string UpdatedDate { get; set; }
        public string Savings { get; set; }

        public Int64 CaseNumber { get; set; }
        public string SituacaoContaCode { get; set; }
        public string SituacaoContaDescription { get; set; }
        public string SituacaoDisplay { get; set; }


    }
}