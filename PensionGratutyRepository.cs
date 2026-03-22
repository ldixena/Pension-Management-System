using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

using PensionCalculate.Models;
using System.Data.SqlClient;
using System.Configuration;
using System.Data;

namespace PensionCalculate.Repository
{
    public class PensionGratutyRepository
    {
        private SqlConnection con;
        //To Handle connection related activities
        private void connection()
        {
            string constr = ConfigurationManager.ConnectionStrings["PensionConnection"].ToString();
            con = new SqlConnection(constr);
        }
        
        //To view employee details with generic list 
        public PensionGratuityModel GetPensiongratutity(string EmployeeCode)
        {
            connection();
            PensionGratuityModel obj = new PensionGratuityModel();
            SqlCommand com = new SqlCommand("select Id,PayeeCode,Name,Father_Name,Mobile,Email,PermanentAddress,Convert(varchar(10), Convert(datetime,Date_of_Birth),120) as Date_of_Birth,Convert(varchar(10),Convert(datetime,Date_Of_Joining),120) as Date_of_Joining,Date_of_Retirement,Designation,Posting_Place from HRMS where PayeeCode='" + EmployeeCode + "'", con);
            com.CommandType = CommandType.Text;            
            SqlDataAdapter da = new SqlDataAdapter(com);
            DataTable dt = new DataTable();
            con.Open();
            da.Fill(dt);
            con.Close();

            //Bind EmpModel generic list using LINQ 
            obj = (from DataRow dr in dt.Rows
                            select new PensionGratuityModel()
                            {
                                EmployeeCode = Convert.ToString(dr["PayeeCode"]),
                                EmpName = Convert.ToString(dr["Name"]),
                                FamilyPension = Convert.ToString(dr["Father_Name"]),
                                Designation = Convert.ToString(dr["Mobile"]),
                                IFSCCode = Convert.ToString(dr["Email"]),
                                PFNPS = Convert.ToString(dr["PermanentAddress"]),
                                DOB = Convert.ToString(dr["Date_of_Birth"]),
                                DOA = Convert.ToString(dr["Date_of_Joining"]),
                                DOR = Convert.ToString(dr["Date_of_Retirement"]),
                                AccountNo = Convert.ToString(dr["Posting_Place"]),
                                DCRG = Convert.ToString(dr["Designation"])
                                
                            }).FirstOrDefault();
            return obj;
        }

        //public List<tblPayscale> GetAveragePayScale( string PayScale,string ppo)
        //{
        //    connection();
        //    List<tblPayscale> categoryList = new List<tblPayscale>();
        //    SqlCommand com = new SqlCommand("GetAveragePayScale", con);
        //    com.CommandType = CommandType.StoredProcedure;
        //    com.Parameters.AddWithValue("@PPO", ppo);
        //    com.Parameters.AddWithValue("@PayScale", PayScale);
        //    SqlDataAdapter da = new SqlDataAdapter(com);
        //    DataTable dt = new DataTable();
        //    con.Open();
        //    da.Fill(dt);
        //    con.Close();

        //    //Bind EmpModel generic list using LINQ 
        //    categoryList = (from DataRow dr in dt.Rows
        //                    select new tblPayscale()
        //                    {
        //                        //PayScale = Convert.ToString(dr["PayScale"]),
        //                        NextSessionValue = Convert.ToDecimal(dr["NextSessionValue"]),
        //                        NextSessionValue2 = Convert.ToDecimal(dr["NextSessionValue2"]),
        //                        LastPay = Convert.ToDecimal(dr["NextSessionValue3"]),
        //                        PayScale = Convert.ToString(dr["NextSessionValue4"])
        //                    }).ToList();
        //    return categoryList;
        //}

        ////To view employee details with generic list 
        //public List<tblPayscale> GetPayScale(string PayScale, string ppo)
        //{
        //    connection();
        //    List<tblPayscale> categoryList = new List<tblPayscale>();
        //    SqlCommand com = new SqlCommand("GetPayScale", con);
        //    com.CommandType = CommandType.StoredProcedure;
        //    com.Parameters.AddWithValue("@PPO", ppo);
        //    com.Parameters.AddWithValue("@PayScale", PayScale);
        //    SqlDataAdapter da = new SqlDataAdapter(com);
        //    DataTable dt = new DataTable();
        //    con.Open();
        //    da.Fill(dt);
        //    con.Close();

        //    //Bind EmpModel generic list using LINQ 
        //    categoryList = (from DataRow dr in dt.Rows
        //                    select new tblPayscale()
        //                    {
        //                        LastPay = Convert.ToDecimal(dr["lastPay"]),
        //                        PayScale = Convert.ToString(dr["PayScale"]),
        //                        NextSessionValue = Convert.ToDecimal(dr["NextSessionValue"]),
        //                        NextSessionValue2 = Convert.ToDecimal(dr["NextSessionValue2"])
        //                    }).ToList();
        //    return categoryList;
        //}

        ////To view employee details with generic list 
        //public List<tblPayscale> GetFamilyPayScale(string PayScale, string ppo)
        //{
        //    connection();
        //    List<tblPayscale> categoryList = new List<tblPayscale>();
        //    SqlCommand com = new SqlCommand("GetFamilyPayScale", con);
        //    com.CommandType = CommandType.StoredProcedure;
        //    com.Parameters.AddWithValue("@PPO", ppo);
        //    com.Parameters.AddWithValue("@PayScale", PayScale);
        //    SqlDataAdapter da = new SqlDataAdapter(com);
        //    DataTable dt = new DataTable();
        //    con.Open();
        //    da.Fill(dt);
        //    con.Close();

        //    //Bind EmpModel generic list using LINQ 
        //    categoryList = (from DataRow dr in dt.Rows
        //                    select new tblPayscale()
        //                    {
        //                        LastPay = Convert.ToDecimal(dr["lastPay"]),
        //                        PayScale = Convert.ToString(dr["PayScale"]),
        //                        NextSessionValue = Convert.ToDecimal(dr["NextSessionValue"]),
        //                        NextSessionValue2 = Convert.ToDecimal(dr["NextSessionValue2"])
        //                    }).ToList();
        //    return categoryList;
        //}

        //public string UpdatePayScale(string ppo,string payScale)
        //{
        //    connection();            
        //    SqlCommand com = new SqlCommand("update tblUserDetail set PayScale='" + payScale + "' where PPOID='" + ppo + "'", con);
        //    com.CommandType = CommandType.Text;            
            
        //    con.Open();
        //    int result= com.ExecuteNonQuery();
        //    con.Close();

        //    if (result > 0)
        //    {
        //        return "Record UPdate Successfully.";
        //    }
        //    else
        //    {
        //        return "Error";
        //    }                        
        //}

        public int savePensiongratutity(PensionGratuityModel obj)
        {
            connection();
            List<tblPayscale> categoryList = new List<tblPayscale>();
            SqlCommand com = new SqlCommand("SavePensionGratutity", con);
            com.CommandType = CommandType.StoredProcedure;
            com.Parameters.AddWithValue("@PRONo", obj.PRONo);
            com.Parameters.AddWithValue("@PRODate", obj.PRODate);
            com.Parameters.AddWithValue("@PFNPS", obj.PFNPS);
            com.Parameters.AddWithValue("@EmployeeCode", obj.EmployeeCode);
            com.Parameters.AddWithValue("@EmpName", obj.EmpName);
            com.Parameters.AddWithValue("@Designation", obj.Designation);
            com.Parameters.AddWithValue("@CaseFileNo", obj.CaseFileNo);
            com.Parameters.AddWithValue("@DOB", obj.DOB);
            com.Parameters.AddWithValue("@DOA", obj.DOA);
            com.Parameters.AddWithValue("@DOR", obj.DOR);
            com.Parameters.AddWithValue("@AccountNo", obj.AccountNo);
            com.Parameters.AddWithValue("@IFSCCode", obj.IFSCCode);
            com.Parameters.AddWithValue("@BankName", obj.BankName);
            com.Parameters.AddWithValue("@Lastbasic", obj.LastDP);
            com.Parameters.AddWithValue("@LastDP", obj.LastDP);
            com.Parameters.AddWithValue("@LastOfficeName", obj.LastOfficeName);
            com.Parameters.AddWithValue("@OrderNo", obj.OrderNo);
            com.Parameters.AddWithValue("@OrderDate", obj.OrderDate);
            com.Parameters.AddWithValue("@Pen_StartDate", obj.Pen_StartDate);
            com.Parameters.AddWithValue("@NatureOfPension", obj.NatureOfPension);
            com.Parameters.AddWithValue("@BasicPension", obj.BasicPension);
            com.Parameters.AddWithValue("@FamilyPension", obj.FamilyPension);
            com.Parameters.AddWithValue("@DCRG", obj.DCRG);
            com.Parameters.AddWithValue("@CommValue", obj.CommValue);
            com.Parameters.AddWithValue("@TotCommutation", obj.TotCommutation);
            com.Parameters.AddWithValue("@FixedMedicalAllowence", obj.FixedMedicalAllowence);
            com.Parameters.AddWithValue("@Remarks", obj.Remarks);
                        
            con.Open();
            int i = com.ExecuteNonQuery();
            con.Close();
            //Bind EmpModel generic list using LINQ 
            return i;
        }

        
    }
}