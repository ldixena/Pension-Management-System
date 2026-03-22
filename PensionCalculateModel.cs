using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;
using System.Web.Mvc;

namespace PensionCalculate.Models
{

    public class PpoProcessingModal
    {
        public int ProcessingID { get; set; }
        
        [Required(ErrorMessage="Ppo number is Required.")]
        [Display(Name = "PPO Number")]
        public String PPONumber { get; set; }

        [Required(ErrorMessage = "Name is Required.")]
        [Display(Name = "Name")]
        public string Name { get; set; }
        
        [Display(Name = "Remarks")]
        public string Remarks { get; set; }


        [Required(ErrorMessage = "Pensioner Type is Required.")]
        [Display(Name = "Pensioner Type")]
        public string PensionerType { get; set; }

        [Display(Name = "Received Date")]
        [Required(ErrorMessage = "Received is Required.")]
        public string ReceivedDate { get; set; }

        [Display(Name = "Diary No")]
        public string DiaryNo { get; set; }

        [Display(Name = "Is Payment")]
        public bool IsPayment { get; set; }

    }

    public class SavingDetail
    {
        public int SavingID { get; set; }

        [Required(ErrorMessage = "Select PPO Number is Required")]
        [Display(Name = "PPO Number")]
        public String PPOID { get; set; }
        
        [Display(Name = "80 c Saving")]
        public string Saving80C { get; set; }

        [Display(Name = "80 U Saving")]
        public string Saving80U { get; set; }

        [Display(Name = "Saving Other")]
        public string SavingOther { get; set; }
        
        [Display(Name = "Remarks")]
        public string remarks { get; set; }
        
        [Display(Name = "From Date")]
        public string FromDate { get; set; }

        [Display(Name = "To Date")]
        public string ToDate { get; set; }

    }

    public class BankCheckModel
    {
        public int BankCheckID { get; set; }

        [Required(ErrorMessage = "Bank Name is Required")]
        [Display(Name = "Bank Name")]
        public String BankName { get; set; }

        [Required(ErrorMessage = "Cheque Amount is Required")]
        [Display(Name = "Check Amount")]
        public string CheckAmount { get; set; }

        [Required(ErrorMessage = "Cheque Number is Required")]
        [Display(Name = "Cheque Number")]
        public string ChequeNo { get; set; }

        [Required(ErrorMessage = "Cheque Date is Required")]
        [Display(Name = "Cheque Date")]
        public string ChequeDate { get; set; }

        
        [Display(Name = "Bank Debit Date")]
        public string BankDebitDate { get; set; }

        [Required(ErrorMessage = "Pension Roll Date is Required")]
        [Display(Name = "Pension Roll Date")]
        public string PensionRollDate { get; set; }
      
        [Display(Name = "Remarks")]
        public string Remarks { get; set; }
        
        [Required(ErrorMessage = "Net Pension Amount is Required")]
        [Display(Name = "NET Amount")]
        public string NetPension { get; set; }

        [Required(ErrorMessage = "DCRG Amount is Required")]
        [Display(Name = "DCRG Amount")]
        public string DCRGAmount { get; set; }

        [Required(ErrorMessage = "Commutation Amount is Required")]
        [Display(Name = "Commutation Amount")]
        public string CommutationAmount { get; set; }


        [Required(ErrorMessage = "Total Amount is Required")]
        [Display(Name = "Total Amount")]
        public string TotalAmount { get; set; }

        [Required(ErrorMessage = "DCRG Date is Required")]
        [Display(Name = "DCRG Date")]
        public string DCRGDate { get; set; }





    }

    public class RelativeModel
    {
        [Key]
        public int RelativeID { get; set; }

        [Required(ErrorMessage = "Relative Name is Required")]
        [Display(Name = "Relative Name")]        
        public string RelativeName { get; set; }

        [Required(ErrorMessage = "Relation is Required")]
        [Display(Name = "Relation")]
        public string Relation { get; set; }
        
        public string RelationName { get; set; }

        [Required(ErrorMessage = "Share is Required")]
        [Display(Name = "Share")]
        public string Share { get; set; }
        
        [Display(Name = "PPO Number")]
        public string PPONUMBER { get; set; }
        
        [Display(Name = "Remarks")]
        public string Remarks { get; set; }

        [Required(ErrorMessage = "Bank Name is Required")]
        [Display(Name = "Bankname")]
        public string BankName { get; set; }

        [Required(ErrorMessage = "Account No is Required")]
        [Display(Name = "Account No")]
        public string AccountNo { get; set; }
        
        [Display(Name = "IFSC Code")]
        public string IFSCCodE { get; set; }

        [Required(ErrorMessage = "Pan No is Required")]
        [Display(Name = "Pan No")]
        public string PanNo { get; set; }

        [Required(ErrorMessage = "Birth Date is Required")]
        [Display(Name = "Birth Date")]
        public string Birthdate { get; set; }
        
        [Display(Name = "Net Last Pension Date")]
        public string NextPensionDate { get; set; }
        
        [Display(Name = "Is Married")]
        public string isMarried { get; set; }
        [Display(Name = "Status")]
        public string Status { get; set; }
    }

    public class UserModel
    {
        public int UserID { get; set; }

        [Required(ErrorMessage = "File No is Required")] 
        [Display(Name="PPO Number")]        
        public string PPONumber { get; set; }


        [Required(ErrorMessage="File No is Required")]
        [Display(Name="File Number")]        
        public string FileNo { get; set; }

        [Required(ErrorMessage="Name is Required")]
        [Display(Name="Name")]
        public string Name { get; set; }

        [Required(ErrorMessage="Father Name is Required")]
        [Display(Name="Father/Husband Name")]
        public string FatherName { get; set; }
        
        [Display(Name="Permanent Address")]
        public string Address { get; set; }

        [Required(ErrorMessage="Wife Name is Required")]
        [Display(Name = "Wife/Husband Name")]
        public string WifeName { get; set; }

        [Required(ErrorMessage = "Required is wife alive")]
        [Display(Name = "Is Wife/Husband Alive")]
        public bool IsWifeAlive { get;set; }

        [Required(ErrorMessage = "Required Relation")]
        [Display(Name = "Relation")]
        public int Relation { get; set; }

        [Display(Name="Provisional Pension")]
        public int ProvisionalPension { get; set; }

        [Display(Name = "LTC")]
        public string LTC { get; set; }

        //[Required(ErrorMessage = "Mobile No is Required")]
        [Display(Name="Mobile Number")]
        [StringLength(10, MinimumLength = 10, ErrorMessage = "MobileNo Number length Should be less than 10")]
        [RegularExpression(@"^[0-9]{0,15}$", ErrorMessage = "MobileNo Number should contain only numbers")]
        public string MobileNo { get; set; }

        [Display(Name="Alternate Number")]
        [StringLength(11, MinimumLength = 10, ErrorMessage = "Alternate Number length Should be less than 10")]
        [RegularExpression(@"^[0-9]{0,15}$", ErrorMessage = "Alternate Number should contain only numbers")]
        public string AlternateNo { get; set; }

        [Required]
        [Display(Name = "Designation")]        
        public string Designation { get; set; }

        [Required]
        [Display(Name="DDO Concern")]
        public string DDOConCern { get; set; }

        [Required(ErrorMessage="Date of Birth is Required")]
        [Display(Name="Date of Birth")]
        public string DOB { get; set; }

        [Required]
        [Display(Name = "Joining Date")]
        public string DOJ { get; set; }

        [Required(ErrorMessage = "Date of Retirement is Required")]
        [Display(Name = "Retirement Date")]
        public string DOR { get; set; }
        
        [Display(Name = "Expired Date")]
        public string DOE { get; set; }

        [Required(ErrorMessage="Bank Name")]
        [Display(Name="Bank Name")]
        public string BankName { get; set; }

       // [Required(ErrorMessage="IFSC Code is Required")]
        [Display(Name="Ifsc Code")]
        public string IFSCCode { get; set; }

        //[Required(ErrorMessage="Branch Code is Required")]
        [Display(Name="Branch Code")]
        public string BranchCode { get; set; }

        //[Required(ErrorMessage="Account No is Required")]
        [Display(Name="Account Number")]
        [RegularExpression(@"^[0-9]{0,30}$", ErrorMessage = "Account Number should contain only numbers")]
        public string AccountNo { get; set; }

        [Required(ErrorMessage="Pension On Class")]
        [Display(Name="Pension On Class")]
        public string POC { get; set; }

        //[Required(ErrorMessage="Pay Scale is Required")]
        [Display(Name="Pay Scale")]
        //[RegularExpression(@"^\d+.\d{0,2}$", ErrorMessage = "Last pay can't have more than 2 decimal places")]
        public string PaySalary { get; set; }

        [Required(ErrorMessage="Last Pay is Required")]
        [Display(Name="Last Pay")]
        [RegularExpression(@"^\d+.\d{0,2}$",ErrorMessage = "Last pay can't have more than 2 decimal places")]
       // [RegularExpression(@"^[0-9]{0,15}$", ErrorMessage = "Last Pay should contain only numbers")]
        public string LastPay { get; set; }

        //[Required(ErrorMessage="Personal Identification Mark")]
        [Display(Name="Identification mark")]
        public string PIM { get; set; }
        
        [Display(Name="Is Medical Allowence")]
        public bool IsMedicalAllowence { get; set; }
        [Display(Name = "Medical Allowence")]
        public string medicalallowence { get; set; }
        [Display(Name = "Is Cummuative Pension")]
        public bool IsCummuativePension { get; set; }
        [Display(Name = "Cummuative Pension")]
        public string CummatativePension { get; set; }

        [Required(ErrorMessage = "Class Type is Required")]
        [Display(Name="Class Type")]
        public string ClassType { get; set; }

        [Required(ErrorMessage="Qualifying Service is Required")]
        [Display(Name="Qualifying Service")]
        public String QualifingService { get; set; }
        
        [Display(Name="Basic Pension")]
        //[RegularExpression(@"^[0-9]{0,15}$", ErrorMessage = "Basic Pension should contain only numbers")]
        //[Range(1000, 1000000, ErrorMessage = "Basic Pension should be greator than 3500.")]
        public decimal BasicPension { get; set; }

        [Display(Name = "Revised Pension")]
        //[RegularExpression(@"^[0-9]{0,15}$", ErrorMessage = "Basic Pension should contain only numbers")]
        public decimal RevisedPension { get; set; }
        [Display(Name = "Family Pension Revised")]
        //[RegularExpression(@"^[0-9]{0,15}$", ErrorMessage = "Basic Pension should contain only numbers")]
        public decimal FamilyPensionRevised { get; set; }

        [Display(Name = "DCRG")]
        [Range(0, 2000000,ErrorMessage="Dcrg should be between 0 and 2000000")]
        public string DCRG { get; set; }

        [Display(Name = "Residuary")]
        public string Residuary { get; set; }

        [Display(Name="Half yearly")]
        public string Halfyearly { get; set; }

        [Display(Name = "Half yearly for Pension")]
        public string HalOfPension { get; set; }

        [Display(Name = "Half yearly for DCRG")]
        public string HalOfDCRG { get; set; }


        [Display(Name = "Email Id")]
        [RegularExpression(".+@.+\\..+", ErrorMessage = "Please Enter Correct Email Address")]
        public string EmailID { get; set; }

        [Display(Name = "DA")]
        public string ADA { get; set; }

        [Display(Name = "Commutaion Pension")]
        public string CommutaionPension { get; set; }

        [Display(Name = "Less Qualifying Service")]
        public string LessQualifyingService { get; set; }

        [Display(Name = "Add Qualifying Service")]
        public string AddQualifyingService { get; set; }

        [Required(ErrorMessage="Required Net Qualifying Service")]
        [Display(Name = "Net Qualifying Service")]
        public string NetQualifyingService { get; set; }

        [Display(Name="Arrear DCRG")]
        public string ArrearDCRG { get; set; }

        [Display(Name = "Pan No")]
        public string Panno { get; set; }
        
        [Display(Name = "Family Pension")]
        //[Range(1000, 1000000,ErrorMessage="Family Pension should be greator than 3500.")]
        public string FamilyPension { get; set; }

        [Display(Name = "Comm Cheque No")]
        public string CommutationPensionCheckNo { get; set; }

        [Display(Name = "Comm Cheque Date")]
        public string CommutationPensionCheckDate { get; set; }

        [Display(Name = "Restoration Date")]
        public string RestorationDate { get; set; }

        [Display(Name = "DCRG Cheque No")]
        public string DCRGCheckNo { get; set; }

        [Display(Name = "Is Allow")]
        public bool IsPensionAllow { get; set; }

        [Display(Name = "Retirement Type")]
        public string RetirementType { get; set; }

        [Display(Name = "Medical/Compulsory date")]
        public string RetirementTypedate { get; set; }

        [Display(Name = "Voluntary Date")]
        public string Voluntarydate { get; set; }

        [Display(Name = "DOIPPO")]
        public string DOIPPO { get; set; }

        [Display(Name = "Commutaion Date")]
        public string DOCommutaion { get; set; }

        [Display(Name="Remarks")]
        public string Remarks { get; set; }

        [Display(Name = "Is Department")]
        public bool IsDepartment { get; set; }

        [Display(Name = "Recovery")]
        public string Recovery { get; set; }

        [Display(Name = "With Held")]
        public string WithHeld { get; set; }

        [Display(Name = "Panel Rent")]
        public string PanelRent { get; set; }

        [Display(Name = "EPF Share")]
        public string EPFShare { get; set; }

        [Display(Name = "Shortage Amount")]
        public string ShortageAmount { get; set; }

        [Display(Name = "Other Amount")]
        public string OtherAmount { get; set; }

        [Display(Name = "Net")]
        public string Net { get; set; }

        [Display(Name = "Is Release With held")]
        public bool ReleaseWithHeld { get; set; }

        [Display(Name = "Is Automatically")]
        public bool IsCalclateAutomatically { get; set; }

        [Required(ErrorMessage = "Basic Pension End Date is Required")]
        [Display(Name = "Basic Pension End Date")]
        public string BasicPensionEnddate { get; set; }

        [Display(Name = "Pension with Effect Date")]
        public string EffectDate { get; set; }

        [Display(Name = "Is MFA")]
        public bool MFA { get; set; }

        [Display(Name = "Aadhar No")]
        public string AadharNo { get; set; }

        [Display(Name = "Memo No")]
        public string MemoNo { get; set; }

        [Display(Name = "Memo Date")]
        public string MemoDate { get; set; }

        [Display(Name = "Height")]
        public string Height { get; set; }

        [Display(Name = "As Daily Wages")]
        public string DailyBasis { get; set; }

        [Display(Name = "As Work Charges")]
        public string AsWorkCharges { get; set; }

        [Display(Name = "Is Revised")]
        public bool IsRevised { get; set; }


        [Display(Name = "Wife Pan No")]
        public String WifePanNo { get; set; }

        [Display(Name = "DOB Wife")]
        public String DobWife { get; set; }

        [Display(Name = "Avg Last Pay")]
        public String AvgLastPay { get; set; }

        public String Reminder { get; set; }

        public string CommutationRecovery { get; set; }
        public string NetCommutation { get; set; }

        public string BasicOne { get; set; }
        public string BasicTwo { get; set; }
        public string BasicThree { get; set; }
        public string FamilyOne { get; set; }
        public string FamilyTwo { get; set; }
        public string FamilyThree { get; set; }

        [Display(Name = "Last Increment Date")]
        public string LastIncrementDate { get; set; }
        [Display(Name = "ACP")]
        public string Increment1 { get; set; }
        [Display(Name = "Modified ACP")]
        public string Increment2 { get; set; }

        [Display(Name = "First Pension Date")]
        public string PensionStartDate { get; set; }

        [Display(Name = "Stop Permanently")]
        public bool IsStopPerManently { get; set; }

        [Display(Name = "PPO Status")]
        public Int32 PPOStatus { get; set; }

        [Display(Name = "Average Pay One")]
        public string AveragePayOne { get; set; }

        [Display(Name = "Average Pay Two")]
        public string AveragePayTwo { get; set; }

        [Display(Name = "Average Pay Three")]
        public string AveragePayThree { get; set; }

        [Display(Name = "Average Pay Four")]
        public string AveragePayFour { get; set; }        

        [Display(Name = "Average Month One")]
        public string AverageMonthOne { get; set; }

        [Display(Name = "Average Month Two")]
        public string AverageMonthTwo { get; set; }

        [Display(Name = "Average Month Three")]
        public string AverageMonthThree { get; set; }

        [Display(Name = "Average Month Four")]
        public string AverageMonthFour { get; set; }        
        public string LastPay1 { get; set; }        
        public string LastPaySP { get; set; }
        public string LastPayGP { get; set; }

        public string EmployeeType { get; set; }
        public string EmployeeTypeValue { get; set; }

        public string GradePay1 { get; set; }
        public string GradePay2 { get; set; }
        public string GradePay3 { get; set; }
        public string GradePay4 { get; set; }

        public string ACPL { get; set; }
        public string FPL { get; set; }

        public int FamilyEnhanceType { get; set; }

        public string ACP1 { get; set; }
        public string ACP2 { get; set; }
        public string ACP3 { get; set; }
        public string ModAcp1 { get; set; }
        public string ModAcp2 { get; set; }
        public string ModAcp3 { get; set; }
}
    public class RevisedCommutationModel
    {
        public int UserID { get; set; }

        public int CommutationRevisedId { get; set; }

        public string PPONumber { get; set; }

        [Display(Name = "Residuary")]
        public string Residuary { get; set; }

        [Required(ErrorMessage = "Date of Birth is Required")]
        [Display(Name = "Date of Birth")]
        public string DOB { get; set; }        

        [Required(ErrorMessage = "Date of Retirement is Required")]
        [Display(Name = "Retirement Date")]
        public string DOR { get; set; }        
        public string DOV { get; set; }       
                 
        [Display(Name = "Cummuative Pension")]
        public string CummatativePension { get; set; }        

        [Display(Name = "Basic Pension")]
        //[RegularExpression(@"^[0-9]{0,15}$", ErrorMessage = "Basic Pension should contain only numbers")]
        [Range(1000, 1000000, ErrorMessage = "Basic Pension should be greator than 3500.")]
        public decimal BasicPension { get; set; }        

        [Display(Name = "Commutaion Pension")]
        public string CommutaionPension { get; set; }


        [Display(Name = "Revised Commutation")]
        public string RevisedComutation { get; set; }


        [Display(Name = "Recovery Amt")]
        public string RevisedCommutationRecovery { get; set; }

        [Display(Name = "Final Commutation Amt")]
        public string FinalCommutation { get; set; }  

        [Display(Name = "Comm Cheque No")]
        public string CommutationPensionCheckNo { get; set; }

        [Display(Name = "Comm Cheque Date")]
        public string CommutationPensionCheckDate { get; set; }

        [Display(Name = "Restoration Date")]
        public string RestorationDate { get; set; }                

        [Display(Name = "Commutaion Date")]
        public string DOCommutaion { get; set; }

        [Display(Name = "Final Commutation Amount")]
        public string FinalCommutationAmt { get; set; }

        [Display(Name = "Remarks")]
        public string Remarks { get; set; }

        [Display(Name = "CommutationDiff")]
        public string CommutationDiff { get; set; }

        [Display(Name = "MonthlyCommutation")]
        public string MonthlyCommutation { get; set; }

        [Display(Name = "Revised Residuary")]
        public string ResiduaryRevised { get; set; }

        [Display(Name = "Already Paid")]
        public string NetCommutation { get; set; }

    }

    public class RevisedDCRGModel
    {
        public int UserID { get; set; }
        public int DCRGRevisedId { get; set; }
        public string PPONumber { get; set; }
        public string LastPay { get; set; }
        public string EPFRent { get; set; }        
        public string RevisedDCRGAmt { get; set; }
        public string DOJ { get; set; }
        public string DOR { get; set; }
        public string DOE { get; set; }
        public string ClassType { get; set; }

        [Display(Name = "DCRG")]
        [Range(0, 2000000, ErrorMessage = "Dcrg should be between 0 and 2000000")]
        public string DCRG { get; set; }        
        [Display(Name = "Half yearly")]
        public string Halfyearly { get; set; }
        [Display(Name = "Half yearly for Pension")]
        public string HalOfPension { get; set; }
        [Display(Name = "Half yearly for DCRG")]
        public string HalOfDCRG { get; set; }
        public string RecoveryAmountRelease { get; set; }
        [Display(Name = "Recovery")]
        public string Recovery { get; set; }
        [Display(Name = "With Held")]
        public string WithHeld { get; set; }

        public string WithheldAmountRelease { get; set; }

        [Display(Name = "Net")]
        public string Net { get; set; }
        public string EPFShare { get; set; }
        public string EPFAmountRelease { get; set; }
        public bool IsEpfShare { get; set; }
        public string PanelRent { get; set; }
        public string PanelAmountRelease { get; set; }
        public bool IsPanelRent { get; set; }
        public string ShorRent { get; set; }
        public string ShortAmountRelease { get; set; }
        public bool IsShortageAmt { get; set; }
        public string OtherAmt { get; set; }
        public string OtherAmountRelease { get; set; }
        public bool IsOtherAmt { get; set; }
        public string RevisedRecovery { get; set; }
        public bool IsRevisedRecovery { get; set; }
        public string FinalAmount { get; set; }
        public string ReleaseAmount { get; set; }
        public string Remarks { get; set; }
    }


    public class TAXMODEL
    {
        public int TaxID { get; set; }

        [Required(ErrorMessage="From Date is Required")]
        [Display(Name="From Date")]
        public String FromDate { get; set; }

        [Required(ErrorMessage = "To Date is Required")]
        [Display(Name = "To Date")]
        public String ToDate { get; set; }

        [Required(ErrorMessage = "From Age is Required")]
        [Display(Name = "From Age")]
        [StringLength(3, MinimumLength = 2, ErrorMessage = "Age should be greator then 30")]
        [RegularExpression(@"^[0-9]{0,15}$", ErrorMessage = "Account Number should contain only numbers")]        
        public string FromAge { get; set; }

        [Required(ErrorMessage = "To Age is Required")]
        [Display(Name = "To Age")]
        [StringLength(3, MinimumLength = 2, ErrorMessage = "Age should be less then 100")]
        [RegularExpression(@"^[0-9]{0,15}$", ErrorMessage = "Account Number should contain only numbers")]
        public string ToAge { get; set; }

        [Required(ErrorMessage = "Tax Amount From is Required")]
        [Display(Name = "From Amount")]        
        public string TaxAmount { get; set; }

        [Required(ErrorMessage = "Tax Amount To is Required")]
        [Display(Name = "To Amount")]
        public string TaxToAmount { get; set; }

        //[Required(ErrorMessage = "Saving Limit is Required")]
        //[Display(Name = "Saving Limit")]        
        //[RegularExpression(@"^[0-9]{0,15}$", ErrorMessage = "Last Pay should contain only numbers")]
        //public string SavingLimit { get; set; }

        [Required(ErrorMessage = "Tax is Required")]
        [Display(Name = "Tax")]
        [RegularExpression(@"^[0-9]{0,15}$", ErrorMessage = "Account Number should contain only numbers")]
        public string Tax { get; set; }

        [Required(ErrorMessage = "Please Select Status")]
        [Display(Name = "Status")]
        public string Status { get; set; }                      

    }

    public class OtherArrearModel
    {
        public int OtherArrearID { get; set; }

        [Required(ErrorMessage = "Select PPO Number is Required")]
        [Display(Name = "PPO Number")]
        public String PPONumber { get; set; }

        [Required(ErrorMessage = "Arrear Amount is Required")]
        [Display(Name = "Arrear Amount")]
        public String ArrearAmount { get; set; }


        [Display(Name = "Arrear Tax")]
        public String ArrearTax { get; set; }

        [Required(ErrorMessage = "Arrear Date is Required")]
        [Display(Name = "Arrear Date")]
        public string ArrearDate{ get; set; }
        
        [Required(ErrorMessage = "Please Select Status")]
        [Display(Name = "Status")]
        public string Status { get; set; }

    }

    public class OtherArrearTempModel
    {               
        public String PPONumber { get; set; }        
        public String ArrearAmount { get; set; }        
        public String ArrearTax { get; set; }                
        public string ArrearDate { get; set; }        
    }

    public class LTCModel
    {
        public int LTCID { get; set; }

        [Required(ErrorMessage = "Select PPO Number is Required")]
        [Display(Name = "PPO Number")]
        public String PPONumber { get; set; }       

        [Required(ErrorMessage = "LTC Period is Required")]
        [Display(Name = "LTC Period")]
        public string LTCPeriod { get; set; }

        [Required(ErrorMessage = "From Date is Required")]
        [Display(Name = "From Date")]
        public string FromDate { get; set; }

        [Required(ErrorMessage = "To Date is Required")]
        [Display(Name = "To Date")]
        public string ToDate { get; set; }

        [Required(ErrorMessage = "LTC Date is Required")]
        [Display(Name = "LTC Date")]
        public string LTCDate { get; set; }
        [RegularExpression(@"^\d+.\d{0,2}$", ErrorMessage = "Last pay can't have more than 2 decimal places")]
        [Display(Name = "LTC Tax")]
        public string LTCTax { get; set; }

        [Required(ErrorMessage = "Please Select Status")]
        [Display(Name = "Status")]
        public string Status { get; set; }

    }

    public class DAModel
    {
        public int DAID { get; set; }

        [Required(ErrorMessage = "DA Rate is Required")]
        [RegularExpression(@"^[0-9]{0,15}$", ErrorMessage = "Da Rate should contain only numbers")]
        [Display(Name = "DA Rate")]
        public String DA { get; set; }

        [Required(ErrorMessage = "Date is Required")]
        [Display(Name = "Date")]
        public string Date { get; set; }        
    }

    public class RevisedDAModel
    {
        public int DAID { get; set; }

        [Required(ErrorMessage = "DA Rate is Required")]
        [RegularExpression(@"^[0-9]{0,15}$", ErrorMessage = "Da Rate should contain only numbers")]
        [Display(Name = "DA Rate")]
        public String DA { get; set; }

        [Required(ErrorMessage = "Date is Required")]
        [Display(Name = "Date")]
        public string Date { get; set; }

        public int Active { get; set; }
    }

    public class PensionRollModel
    {
        //public int PensionID { get; set; } 
        public string Srno { get; set; } 
        [Display(Name = "PPO Number")]
        public String PPONumber { get; set; }
        public String Reminder { get; set; }        
        [Display(Name = "Name")]
        public String Name { get; set; }        
        [Display(Name = "Basic Pension")]
        public string BasicPension { get; set; }
        public string familyPension { get; set; }      
        [Display(Name = "ADA Amount")]
        public string ADAAmount { get; set; }        
        [Display(Name = "Medical Allowence")]
        public string MedicalAllowence { get; set; }        
        [Display(Name = "Tax Amount")]
        public string Taxamount { get; set; }
        [Display(Name = "Total")]
        public string Netpension { get; set; }
        [Display(Name = "LTC Amount")]
        public string LTCAmount { get; set; }        
        [Display(Name = "Recovery Amount")]
        public string RecoveryAmount { get; set; }
        [Display(Name = "Other Arrear")]
        public string OtherArrear { get; set; }
        [Display(Name = "DCRG Arrear")]
        public string DCRGArrear { get; set; }
        [Display(Name = "ADA Arrear")]
        public string ADAArrear { get; set; }
        [Display(Name = "NetPension")]
        public string TotalAmount { get; set; }        
        public string commutationAmount { get; set; }
        public string TotalCommutation { get; set; }
        public string DOR { get; set; }
        public string VoluntaryDate { get; set; }
        public string DOE { get; set; }
        public string Compulsorydate { get; set; }
        [Display(Name = "Paid Date")]
        public string PaidDate { get; set; }
        public string LastDa { get; set; }
        public string LastDadate { get; set; }
        public string Remarks { get; set; }
        public string BankName { get; set; }
        public string AccountNO { get; set; }
        public int BasicPensionStatus { get; set; }
        public string DCRG { get; set; }
        public string designation { get; set; }
        public string DCOconcern { get; set; }
        public string IFSCCode { get; set; }
        public string panNo { get; set; }
        public int Month { get; set; }
        public int year { get; set; }
        public int PensionStatus { get; set; } // Pension status indicate this is old pension or current month pension
        public string CurrentPPO { get; set; }
        public string Revised { get; set; }
        public string BasicPensionEndDate { get; set; }

        public string CommutationAlreadyPaid { get; set; }
        public string CommutationDiff { get; set; }
        public string CommutationRecovery { get; set; }
        public string Commutationnet { get; set; }
        public string CommutationRemarks { get; set; }

        // last month Pension rolle Column
        
        public String LastPPONumber { get; set; }
        public string LastName { get; set; }
        public string LastBP { get; set; }
        public string LastFP { get; set; }
        public string LastAda { get; set; }
        public string LastMedi { get; set; }
        public string LastAdaArrear { get; set; }
        public string LastOtherArrear { get; set; }
        public string LastTotal { get; set; }
        public string LastTax { get; set; }
        public string LastRecovery { get; set; }

        public string LastCommutation { get; set; }

        public string LastNetPension { get; set; }
        public string LastStatus { get; set; }

        public string LastRemarks { get; set; }

        public string LastCreateDate { get; set; }

        public string basicDiff { get; set; }

        public string FamilyDiff { get; set; }

        public string AdaAmountDiff { get; set; }
        public string MedicalDiff { get; set; }

        public string RecoveryDiff { get; set; }
        public string TaxAmountDiff { get; set; }

        public string CommutationDiff2 { get; set; }

        public int POC { get; set; }
        public string DOB { get; set; }

        public string WifePanNo { get; set; }
        public string WifeDOB { get; set; }

        
    }

    public class PensionRollModelNew
    {
        public int PensionID { get; set; } 
       
        [Display(Name = "PPO Number")]
        public String PPONumber { get; set; }

        [Display(Name = "Name")]
        public String Name { get; set; }



        [Display(Name = "Basic Pension")]
        public string BasicPension { get; set; }

        public string familyPension { get; set; }

        [Display(Name = "ADA Amount")]
        public string ADAAmount { get; set; }

        [Display(Name = "Medical Allowence")]
        public string MedicalAllowence { get; set; }

        [Display(Name = "Tax Amount")]
        public string Taxamount { get; set; }

        [Display(Name = "Total")]
        public string Netpension { get; set; }

        [Display(Name = "LTC Amount")]
        public string LTCAmount { get; set; }

        [Display(Name = "Recovery Amount")]
        public string RecoveryAmount { get; set; }

        [Display(Name = "Other Arrear")]
        public string OtherArrear { get; set; }

        [Display(Name = "DCRG Arrear")]
        public string DCRGArrear { get; set; }

        [Display(Name = "ADA Arrear")]
        public string ADAArrear { get; set; }

        [Display(Name = "NetPension")]
        public string TotalAmount { get; set; }

        public string commutationAmount { get; set; }
        public string TotalCommutation { get; set; }
        public string DOR { get; set; }
        public string VoluntaryDate { get; set; }
        public string DOE { get; set; }
        public string Compulsorydate { get; set; }

        [Display(Name = "Paid Date")]
        public string PaidDate { get; set; }

        public string LastDa { get; set; }
        public string LastDadate { get; set; }

        public string Remarks { get; set; }

        public string BankName { get; set; }
        public string AccountNO { get; set; }

        public int BasicPensionStatus { get; set; }

        public string DCRG { get; set; }

        public string designation { get; set; }
        public string DCOconcern { get; set; }

        public string IFSCCode { get; set; }
        public string panNo { get; set; }
        public int Month { get; set; }
        public int year { get; set; }

        public int PensionStatus { get; set; } // Pension status indicate this is old pension or current month pension

        public string CurrentPPO { get; set; }       
    }

    public class BankStatement
    {
        public string PPONumber { get; set; }
        public string PensionerName { get; set; }
        public string BasicPension { get; set; }
        public string DPay { get; set; }
        public string OtherAmount { get; set; }
        public string OldAge { get; set; }
        public string LTC { get; set; }
        public string AdaAmount { get; set; }
        public string MedicalAmount { get; set; }
        public string CommutateAmount { get; set; }
        public string RecorveryAmount { get; set; }
        public string ArrearAmount { get; set; }
        public string GrossAmount { get; set; }
        public string TaxAmount { get; set; }
        public string NetAmount { get; set; }
        public string BankName { get; set; }
        public string AccountNo { get; set; }
        public string Narration { get; set; }
        public string OtherScheme { get; set; }  
    }

    public class PensionRollValidate
    {
        [Display(Name = "Pension Type")]
        public string InsertType { get; set; }

        [Display(Name = "Bank Name")]
        public string BankName { get; set; }

        [Required(ErrorMessage="Please Enter date.")]
        [Display(Name="Date")]
        public string date { get; set; }
    }

    public class PensionRollValidateNew
    {        
        [Display(Name = "Bank Name")]
        public string BankName { get; set; }

        [Required(ErrorMessage = "Please Enter Start Date")]
        [Display(Name = "Date")]
        public string Startdate { get; set; }

        [Required(ErrorMessage = "Please Enter End Date")]
        [Display(Name = "End Date")]
        public string Enddate { get; set; }
    }

    public class RecoveryModel
    {
        public int RecoveryID { get; set; }

        [Required(ErrorMessage="Please Select PPO Number")]
        [Display(Name = "PPO Number")]
        public string PPONumber { get; set; }

        [Required(ErrorMessage = "Please Enter Recovery Amount")]
        [Display(Name = "Recovery Amount")]
        public string RecoveryAmount { get; set; }
        
        [Display(Name = "Installment Amount")]
        public string InstallMentAmount { get; set; }

        [Display(Name = "Balance Amount")]
        public string BalanceAmount { get; set; }

        [Display(Name = "Installment Type")]
        public string InstallmentType { get; set; }

        [Display(Name = "Recovery Type")]
        public string RecoveryType { get; set; }


        [Required(ErrorMessage = "Please Enter Recovery Date")]
        [Display(Name = "Recovery Date")]
        public String Recoverydate { get; set; }

        [Required(ErrorMessage = "Please Select Status")]
        [Display(Name = "Recovery Status")]
        public string RecoveryStatus { get; set; }

        [Display(Name="Remarks")]
        public string Remarks { get; set; }

        [Display(Name="Recovery Mode")]
        public string RecoveryMode {get;set;}

        [Display(Name = "Customised Recovery")]
        public string CustomiseRegularRecovery { get; set; }

        [Display(Name = "Last Month Recovery")]
        public string LastMonthRecovery { get; set; }


    }

    public class DocumentModel
    {
        public int DocumentID { get; set; }

        [Required(ErrorMessage = "Please Select PPO Number")]
        [Display(Name = "PPO Number")]
        public string PPONumber { get; set; }

         [Required(ErrorMessage = "Document Type is Required")]
        [Display(Name = "Document Type")]
        public string DocumentType { get; set; }

        [Required(ErrorMessage="Document Name is Required")]
        [Display(Name = "Document Name")]
        public string DocumentName { get; set; }

        public string Imagename { get; set; }
        public string ThumbnailImage { get; set; }

        public string FinancialYear { get; set; }

    }


    public class RevisedModel
    {
        public int RevisedID { get; set; }

        [Required(ErrorMessage = "Please Select PPO Number")]
        [Display(Name = "PPO Number")]
        public string PPONumber { get; set; }

        [Required(ErrorMessage = "Salary Revised Type is Required")]
        [Display(Name = "Salary Revised Type")]
        public string RevisedType { get; set; }

        [Required(ErrorMessage = "Document Name is Required")]
        [Display(Name = "Document Name")]
        public string DocumentName { get; set; }

        public string Imagename { get; set; }
        public string ThumbnailImage { get; set; }
        [Display(Name = "New Value")]
        [Required(ErrorMessage = "Current Value is Required")]
        public string AmountRevised { get; set; }
        [Display(Name = "Current Value")]
        [Required(ErrorMessage = "New Value is Required")]
        public string RevisedAmount { get; set; }

        [Required(ErrorMessage = "Revised date is Required")]
        public string RevisedDate { get; set; }
        public string Remarks { get; set; }

        public bool IsUpdate { get; set; }

    }

    public class BankMatchStatement
    {                                                                                                                                     

        public string PPONumber { get; set; }
        public string Name { get; set; }
        public string WifeName { get; set; }
        public string BasicPension { get; set; }
        public string LTCAmount { get; set; }
        public string ADAAMount { get; set; }
        public string MEDICalAmount { get; set; }
        public string AdaArrear { get; set; }
        public string NetPension { get; set; }
        public string TotalAmount { get; set; }
        public string TaxAmount { get; set; }
        public string DCRGArrear { get; set; }
        public string BankName { get; set; }
        public string AccountNo { get; set; } 

        public string BankPPONumber { get; set; }
        public string PensionerName { get; set; }
        public string BankbasicPension { get; set; }
        public string BankLtcamount { get; set; }
        public string BankAdaAmount { get; set; }
        public string bankmedicalAmount { get; set; }
        public string bankcommuteamount { get; set; }  

        public string bankRecoveryAmount { get; set; }
        public string BankArrearAmount { get; set; }
        public string BankgrossAmount { get; set; }
        public string bankTaxAmount { get; set; }
        public string Banknetamount { get; set; }
        public string BankNameNew { get; set; }
        public string BankAccountNo { get; set; }  
    }

    public class AllUserDetailWithBank
    {
        public string PPONumber { get; set; }
        public string FileNo { get; set; }
        public string Name { get; set; }
        public string WifeName { get; set; }
        public string NetPension { get; set; }
        public string FamilyPension { get; set; }
        public string DA { get; set; }
        public string MedicalAllowence { get; set; }
        
        public string CommutationMonthly { get; set; }
        public string DOB { get; set; }
        public string DOR { get; set; }
        public string Bankname { get; set; }
        public string AccountNo { get; set; }                
        public string BankPPOID { get; set; }
        public string PensionerName { get; set; }        
        public string BankPension { get; set; }
        public string DPAY { get; set; }
        public string OtherAmount { get; set; }
        public string OLDAge { get; set; }
        public string LTC { get; set; }
        public string AdaAmount { get; set; }
        public string MedicalAmount { get; set; }
        public string CommutateAmount { get; set; }
        public string RecorveryAmount { get; set; }
        public string ArrearAmount { get; set; }
        public string GrossAmount { get; set; }
        public string Tax { get; set; }
        public string Netamount { get; set; }
        public string BankNameT { get; set; }
        public string BankAccountNo { get; set; }

        public string Narration { get; set; }
        public string BasicPensionstartdate { get; set; }
        public string BasicPensionEnddate { get; set; }
        
        
        
        
        

        
        
        
        

        public int recordStatus { get; set; }
        public string DOE { get; set; }
        public string POC { get; set; }
    }

    public class RegisterModel
    {
        public int UserId { get; set; }

        [Required]
        [Display(Name = "User name")]
        public string UserName { get; set; }

        [Required]
        [StringLength(100, ErrorMessage = "The {0} must be at least {2} characters long.", MinimumLength = 6)]
        [DataType(DataType.Password)]
        [Display(Name = "Password")]
        public string Password { get; set; }

        [DataType(DataType.Password)]
        [Display(Name = "Confirm password")]
        [System.ComponentModel.DataAnnotations.Compare("Password", ErrorMessage = "The password and confirmation password do not match.")]
        public string ConfirmPassword { get; set; }

        [Required(ErrorMessage = "Name is Required")]
        [Display(Name = "Name")]
        public string Name { get; set; }

        [Display(Name = "Address")]
        public string Address { get; set; }

        [Display(Name = "City")]
        public string City { get; set; }

        [Display(Name = "Pin Code")]
        [RegularExpression(@"^[0-9]{0,15}$", ErrorMessage = "Pin Number should contain only numbers")]
        public string PinCode { get; set; }

        [Display(Name = "Mobile No")]
        [StringLength(10, MinimumLength = 10, ErrorMessage = "MobileNo Number length Should be less than 10")]
        [RegularExpression(@"^[0-9]{0,15}$", ErrorMessage = "MobileNo Number should contain only numbers")]
        public string MobileNo { get; set; }

        [Display(Name = "Email ID")]
        public string EmailID { get; set; }

        [Display(Name = "Father Name")]
        public string FatherName { get; set; }

        [Display(Name = "Relative Contact No")]
        [StringLength(10, MinimumLength = 10, ErrorMessage = "MobileNo Number length Should be less than 10")]
        [RegularExpression(@"^[0-9]{0,15}$", ErrorMessage = "MobileNo Number should contain only numbers")]
        public string RelativeContactNo { get; set; }

        [Display(Name = "Salary")]
        public string Salary { get; set; }

        [Display(Name = "Joining Date")]
        public string DoJ { get; set; }

        [Display(Name = "Date of Leave")]
        public string DOL { get; set; }

        [Display(Name = "Gender")]
        public string Gender { get; set; }

        [Display(Name = "Highest Qualification")]
        public string HighestQualification { get; set; }


        [Display(Name = "Active/InActive")]
        public int Status { get; set; }

        [Display(Name = "Role")]
        public int Role { get; set; }
    }

    public class AbstractReport
    {
        public string PPO { get; set; }
        public string PensionCount { get; set; }
        public string DCRG { get; set; }
        public string Commutation { get; set; }
        public string Total { get; set; }
    }

    public class BankPensionReport
    {
        public string PPO { get; set; }
        public string Name { get; set; }
        public string Designation { get; set; }
        public string NetPension { get; set; }
        public string BankName { get; set; }
        public string AccountNo { get; set; }
        public string BasicPension { get; set; }
        public string IFSCCode { get; set; }
    }

    public class ExceptionAmountReport
    {
        public string PPO { get; set; }
        public string Name { get; set; }
        public string OldMedicalAmount { get; set; }
        public string CurrentMedicalAmount { get; set; }
        public string OldBasicPension { get; set; }
        public string CurrentBasicPension { get; set; }
        public string OldTaxAmount { get; set; }
        public string CurrentTaxAmount { get; set; }
        public string AccountNo { get; set; }
        public string BankName { get; set; }
      
    }

    public class PPOValidate
    {
        [Required(ErrorMessage="PPO numer is Required")]
        [Display(Name = "PPO Number")]
        public string PPO { get; set; }        
    }

    public class CustomisedPension
    {
        [Required(ErrorMessage = "PPO numer is Required")]
        [Display(Name = "PPO Number")]
        public string PPO { get; set; }

        [Required(ErrorMessage = "Days is Required")]
        [Display(Name = "Days")]
        public int days { get; set; }

        [Display(Name = "Bank Name")]
        public string BankName { get; set; }
    }

    public class RecoveryPercentModel
    {
        public int RecoveryPerId { get; set; }

        [Required(ErrorMessage = "Please Select PPO Number")]
        [Display(Name = "PPO Number")]
        public string PPONumber { get; set; }

        [Required(ErrorMessage = "Please Enter Recovery Amount")]
        [Display(Name = "Recovery Percent")]
        public string RecoveryPercent { get; set; }

        [Required(ErrorMessage = "Please Enter From Date")]
        [Display(Name = "From Date")]
        public string FromDate { get; set; }

        [Required(ErrorMessage = "Please Enter To Date")]
        [Display(Name = "To Date")]
        public string ToDate { get; set; }              

        [Display(Name = "Remarks")]
        public string Remarks { get; set; }

    }

    public class CertificateModel
    {
        public int PensionID { get; set; }

        [Required(ErrorMessage = "Please Select PPO Number")]
        [Display(Name = "PPO Number")]
        public string PPONumber { get; set; }

        [Required(ErrorMessage = "Please Enter Start Date")]
        [Display(Name = "Start Date")]
        public string ToDate { get; set; }
        
        [Display(Name = "End Date")]
        public string EndDate { get; set; }

        [Display(Name = "Valid Upto Date")]
        public string ValidDate { get; set; }

        [Display(Name = "Remarks")]
        public string Remarks { get; set; }

        [Display(Name = "Status")]
        public int Status { get; set; }

    }
    public class ReconcileModel
    {
        public int ReconcileID { get; set; }

        [Required(ErrorMessage = "Please Select PPO Number")]
        [Display(Name = "PPO Number")]
        public string PPONumber { get; set; }
        
        [Display(Name = "Net Pension")]
        public string NetPension { get; set; }

        [Display(Name = "Name")]
        public string Name { get; set; }

        [Display(Name = "Acc. No")]
        public string AccNo { get; set; }

        [Display(Name = "Ch No")]
        public string ChNo { get; set; }

        [Display(Name = "ChequeDate")]
        public string ChequeDate { get; set; }

        [Display(Name = "Created Date")]
        public string CreatedDate { get; set; }

    }

    public class UPdateUserInfo
    {
        [Display(Name = "DCRG Status")]
        public string DCRGSTATUS { get; set; }

        [Display(Name = "Commutation Status")]
        public string CommutationStatus { get; set; }

        [Display(Name = "Basic Pension Status")]
        public string BasicPensionStatus { get; set; }

        [Display(Name = "Retire but not PPO Issue date")]
        public string RetireButNotPPOIssueDate { get; set; }

        [Display(Name = "Issue Date PPO")]
        public string DOIPPO { get; set; }

        [Display(Name = "PPO Number")]
        public string PPONumber { get; set; }

        [Display(Name = "Last Da")]
        public string lastDa { get; set; }

        [Display(Name = "Last Da Date")]
        public string LastDaDate { get; set; }

        [Display(Name = "Basic Pension End Date")]
        public string BasicPensionEndDate { get; set; }
        
        [Display(Name = "Is Bank PPO")]
        public bool IsBankPPO { get; set; }
    }

    public class DCRGAmountS
    {        
        public int DCRGID { get; set; }
        public string Name { get; set; }        
        public string PPONumber { get; set; }        
        public string DCRGAmount { get; set; }        
        public string CommutationAmount { get; set; }        
        public string AlreadyPaid { get; set; }
        public string WithHeld { get; set; }        
        public string Recovery { get; set; }
        public string RevisedRecovery { get; set; }
        public string EPFRent { get; set; }
        public string PanelRent { get; set; }

        public string ShortageAmount { get; set; }
        public string OtherAmount { get; set; }
        public string NetAmountdCRG { get; set; }
        public string PaidDate { get; set; }
        public string Remarks { get; set; }
        public string Account { get; set; }
        public string BankName { get; set; }
        public string PPOBeforedate { get; set; }
        
    }

    public class MarksCard
    {
        public int RollNo { get; set; }
        public string Subject { get; set; }
        public int FullMarks { get; set; }
        public int Obtained { get; set; }
    }

    public class ArrearDetail
    {
        [Display(Name = "PPO Number")]
        public string PPONumber { get; set; }

        [Display(Name = "Basic Pension")]
        public string BasicPension { get; set; }

        [Display(Name = "Start Date")]
        public string StartDate { get; set; }

        [Display(Name = "End Date")]
        public string EndDate { get; set; }

        [Display(Name = "DA")]
        public string Da { get; set; }

        [Display(Name = "Next Month Pension No")]
        public string NetMonth { get; set; }        

        [Display(Name = "Last Taken Tax")]
        public string LastTakenTax { get; set; }

        [Display(Name = "Current Month Tax")]
        public string CurrentMonthTax { get; set; }

        [Display(Name = "Arrear Amount")]
        public string ArrearAmount { get; set; }

        [Display(Name = "Arrear Amount Tax")]
        public string ArrearAmountTax { get; set; }
    }

    public class AdditionalIncomeModel
    {
        public int AdditionalId { get; set; }

        [Required(ErrorMessage = "PPONumber is Required")]
        [Display(Name = "PPONumber")]
        public String PPONumber { get; set; }

        [Display(Name = "Department Income")]
        public string DepartmentIncome { get; set; }

        [Display(Name = "Is Taxable Department")]
        public bool IsTaxableDepartment { get; set; }

        [Display(Name = "Additional Income")]
        public string AdditionalIncome { get; set; }


        [Display(Name = "Is Taxable Income")]
        public bool IsTaxableIncome { get; set; }

        [Required(ErrorMessage = "Tax Type is Required")]
        [Display(Name = "Tax Type")]
        public string TaxType { get; set; }

        [Display(Name = "Tax Amount/Rate")]
        public string TaxRate { get; set; }
        [Display(Name = "Rate %")]
        public string Rate { get; set; }

           [Required(ErrorMessage = "Tax Start Date Required !!")]
        [Display(Name = "Tax Start Date")]
        public string TaxStartDate { get; set; }

        [Required(ErrorMessage = "Tax End Date Required !!")]
        [Display(Name = "Tax End Date")]
        public string TaxEndDate { get; set; }

        [Display(Name = "Financial Year")]
        public string FinancialYear { get; set; }

        [Display(Name = "Remarks")]
        public string Remarks { get; set; }

    }

    public class ReconcileReport
    {
        public string CreatedDate { get; set; }
        public string PPONumber { get; set; }
        public string BasicPension { get; set; }
        public string AdaAmount { get; set; }
        public string MedicalAmount { get; set; }

        public string AdaArrear { get; set; }

        public String OtherArrear { get; set; }

        public string NetPension { get; set; }
        public string TaxAmount { get; set; }

        public string RecoveryAmount { get; set; }
        public string CommutationAmount { get; set; }
                public string GrossAmount { get; set; }
                public string FamilyPension { get; set; }
        
    }

    public class BankModel
    {
        public int ID { get; set; }

        [Required(ErrorMessage = "DA Rate is Required")]        
        [Display(Name = "Bank Name")]
        public String BankName { get; set; }

    }

    public class BPFP
    {
        public string PPOId { get; set; }
        public string FileNo { get; set; }
        public string Name { get; set; }        
        public string WifeName { get; set; }
        public string NetPension { get; set; }
        public string FamilyPension { get; set; }
        public string MedicalAllowence { get; set; }
        public string CommutationPensionMonthly { get; set; }
        
        public string DOB { get; set; }
        
        public string DOR { get; set; }
        public string DOE { get; set; }
        public string DoRestoration { get; set; }
        public string POC { get; set; }
        public string BAnkname { get; set; }        
        public string AccountNo { get; set; }

        public string BankPPONumber { get; set; }
        public string BankPensionarName { get; set; }
        public string BankPension { get; set; }

        public string MedicalAmount { get; set; }
        public string CommutateAmount { get; set; }       

        public string DPAY { get; set; }
        public string OtherAmount { get; set; }
        public string OLDAge { get; set; }
        public string LTC { get; set; }
        public string AdaAmount { get; set; }
        public string RecorveryAmount { get; set; }
        public string ArrearAmount { get; set; }
        public string GrossAmount { get; set; }
        public string Tax { get; set; }
        public string Netamount { get; set; }

        public string BankNamet { get; set; }
        public string BankAccountNo { get; set; }

        public string CPCC { get; set; }
        public string Diff1 { get; set; }
        public string medicaldiff { get; set; }

        public string RecordStatus { get; set; }

        public string Remarks { get; set; }

        public string BasicPensionEndDate { get; set; }        
        public string Narration { get; set; }
        public string LastMonthStatus { get; set; }
        public string LastMonthStatusSecond { get; set; }
        public string LastMonthStatusThird { get; set; }
        
        
    }

    public class AppSetting
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Select App Key is Required")]
        [Display(Name = "App Key")]
        public String AppKey { get; set; }        

        [Display(Name = "App Value")]
        public string AppValue { get; set; }

        [Display(Name = "Description")]
        public string Description { get; set; }

        [Display(Name = "Type")]
        public string Type { get; set; }
    }

    public class PensionGratuityModel
    {
        public string Id { get; set; }
        public string PRONo { get; set; }
        public string PRODate { get; set; }
        public string PFNPS { get; set; }
        public string EmployeeCode { get; set; }
        public string EmpName { get; set; }
        public string Designation { get; set; }
        public string CaseFileNo { get; set; }
        public string DOB { get; set; }
        public string DOA { get; set; }
        public string DOR { get; set; }
        public string AccountNo { get; set; }
        public string IFSCCode { get; set; }
        public string BankName { get; set; }
        public string Lastbasic { get; set; }
        public string LastDP { get; set; }
        public string LastOfficeName { get; set; }
        public string OrderNo { get; set; }
        public string OrderDate { get; set; }
        public string Pen_StartDate { get; set; }
        public string NatureOfPension { get; set; }
        public string BasicPension { get; set; }
        public string FamilyPension { get; set; }
        public string DCRG { get; set; }
        public string CommValue { get; set; }
        public string TotCommutation { get; set; }
        public string FixedMedicalAllowence { get; set; }
        public string Remarks { get; set; }
    }
}