using System;
using System.Collections.Generic;
using System.Linq;
using System.Transactions;
using System.Web;
using System.Web.Mvc;
using System.Web.Security;
using DotNetOpenAuth.AspNet;
using Microsoft.Web.WebPages.OAuth;
using WebMatrix.WebData;
using PensionCalculate.Filters;
using PensionCalculate.Models;
using System.Globalization;
using System.Net.NetworkInformation;
using System.Management;
using System.Data.SqlClient;
using System.Data;
using System.Configuration;

namespace PensionCalculate.Controllers
{
    [Authorize]
   // [InitializeSimpleMembership]
    public class AccountController : Controller
    {
        //
        // GET: /Account/Login
        PensionNewSystemEntities PE = new PensionNewSystemEntities();
        [AllowAnonymous]
        public ActionResult Login(string returnUrl)
        {
            Session["Username"] = null;
            Session["UserID"] = null;
            Session["Name"] = null;
            ViewBag.ReturnUrl = returnUrl;
            return View();
        }        

        public string getMacAddress()
        {
            NetworkInterface[] nics = NetworkInterface.GetAllNetworkInterfaces();
            String SMacAddress = string.Empty;
            foreach (NetworkInterface adapter in nics)
            {
                if (SMacAddress == String.Empty)
                {
                    IPInterfaceProperties Properties = adapter.GetIPProperties();
                    SMacAddress = adapter.GetPhysicalAddress().ToString();
                }
            }
            return SMacAddress;
        }


        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public ActionResult Login(LoginModel model, string returnUrl)
        {
            ViewBag.Login = "Login MOdal Enter";
            if (ModelState.IsValid)
            {
                ViewBag.Modal = "Modal Is valid";
                //string mac = getMacAddress();
                //ViewBag.mICCU = mac;

                
                //if (mac == "902B341E3D96")//902B341E3D96
                //{
                ViewBag.ErrorMessage= DBConnectionStatus();
                //if (DBConnectionStatus() == true)
                //{
                    ViewBag.MessageConnection = "You are connected with database.";
                    int num1;
                    if (int.TryParse(model.UserName, out num1))
                    {
                        num1 = Convert.ToInt32(model.UserName);
                    }
                    ViewBag.UserName = "UserName";
                    var p = PE.tbl_Login.Where(x => x.UserName.Equals(model.UserName) && x.Password.Equals(model.Password)).FirstOrDefault();
                    if (p != null)
                    {
                        ViewBag.EnterLogin = "Enter Login";
                        FormsAuthentication.SetAuthCookie(model.UserName, model.RememberMe);
                        Session["UserID"] = p.UserId;
                        Session["Username"] = p.UserName;
                        Session["Name"] = p.Name;
                        Session["Type"] = p.Type;

                        if (num1 > 0)
                        {
                            return RedirectToAction("Profile", "Pensionslip");
                        }
                        else
                        {
                            return RedirectToAction("Index", "Home");
                        }
                    }
                    else
                    {
                        ModelState.AddModelError("", "The user name or password provided is incorrect.");

                    }
                //}
                //else
                //{
                //    ViewBag.MessageConnection = "You are not connect with database.";
                //}
                //}
                //else
                //{
                //    ModelState.AddModelError("", "Please check iis or system setting. Setting not support this application");
                //}
               
            }

            // If we got this far, something failed, redisplay form
            return View(model);
        }


        private string DBConnectionStatus()
        {
            string Error = string.Empty;
            try
            {
               
                using (SqlConnection sqlConn = new SqlConnection(ConfigurationManager.ConnectionStrings["PensionConnection"].ToString()))
                {
                    sqlConn.Open();
                    if (sqlConn.State == ConnectionState.Open)
                    {
                        Error= "Success";
                    }
                    
                }
            }
            catch (SqlException SE )
            {
                Error= SE.Message.ToString();
                
            }
            catch (Exception EX)
            {
                Error= EX.Message.ToString();
            }

            return Error;
        }

        //
        // POST: /Account/LogOff
        
        [ValidateAntiForgeryToken]
        public ActionResult LogOff()
        {
            FormsAuthentication.SignOut();           
            Session["Username"] = null;
            Session["UserID"] = null;
            Session["Name"] = null;
            return RedirectToAction("Login", "Account");
        }

        //
        // GET: /Account/Register

        [AllowAnonymous]
        public ActionResult Register()
        {

            List<RegisterModel> _Register = new List<RegisterModel>();
            var Userlist = from um in PE.tbl_Login     
                           where um.Type != 3
                           select um;
            foreach (var item in Userlist)
            {
                RegisterModel _RM = new RegisterModel();
                _RM.UserName = item.UserName;
                _RM.Password = item.Password;
                _RM.Name = item.Name;
                _RM.Address = item.Address;
                _RM.City = item.City;
                _RM.PinCode = item.PinCode;
                _RM.MobileNo = item.MobileNo;
                _RM.EmailID = item.EmailID;
                _RM.FatherName = item.FatherName;
                _RM.RelativeContactNo = item.RelativePhoneNo;
                _RM.Salary = item.Salary;
                _RM.DoJ = Convert.ToDateTime(item.DOJ).ToString("dd/MM/yyyy");
                _RM.DOL = Convert.ToDateTime(item.DOL).ToString("dd/MM/yyyy") == "01/01/1900" ? "" : Convert.ToDateTime(item.DOL).ToString("dd/MM/yyyy"); 
                _RM.Gender = Convert.ToString(item.Gender);
                _RM.HighestQualification = Convert.ToString(item.HighestQualification);
                _RM.Status = item.Status.Value;
                _RM.Role = item.Type.Value;

                _RM.UserId = item.UserId;
                _Register.Add(_RM);
            }

            if (Convert.ToString(TempData["Success"]) == "1")
            {                
                ViewBag.Success = "User Registerd Successfully";
            }
            return View(_Register);
        }


        public int ResisterUser(String Name, string FatherName,string Address,string City,string PinCode,string MobileNo,string EailID,string RelativePhoneNo,string HighestQualification,string JoiningDate,string DOL,string Salary,string UserName,string Password,int status,string Role, int UserID)
        {
            int returnvalue = 0;
            if (UserID > 0)
            {
                tbl_Login L = (from item in PE.tbl_Login
                                        where item.UserId == UserID
                                        select item).FirstOrDefault();

                L.Name = Name;
                L.FatherName = FatherName;
                L.Address = Address;
                L.City = City;
                L.EmailID = EailID;
                L.Gender = 1;
                L.HighestQualification = HighestQualification;
                L.MobileNo = MobileNo;
                L.Password = Password;
                L.PinCode = PinCode;
                L.RelativePhoneNo = RelativePhoneNo;
                L.Salary = Salary;
                L.Status = status;
                L.Type = Convert.ToInt32(Role);
                L.UserName = UserName;
                L.DOJ = Convert.ToDateTime(DateTime.ParseExact(JoiningDate == string.Empty ? "01/01/1900" : JoiningDate, "dd/MM/yyyy", CultureInfo.InvariantCulture).ToString("MM/dd/yyyy", CultureInfo.InvariantCulture));
                L.DOL = Convert.ToDateTime(DateTime.ParseExact(DOL == string.Empty ? "01/01/1900" : JoiningDate, "dd/MM/yyyy", CultureInfo.InvariantCulture).ToString("MM/dd/yyyy", CultureInfo.InvariantCulture));
                PE.SaveChanges();
                returnvalue = 1;
            }
            else
            {
                tbl_Login L = new tbl_Login();
                L.Name = Name;
                L.FatherName = FatherName;
                L.Address = Address;
                L.City = City;
                L.EmailID = EailID;
                L.Gender = 1;
                L.HighestQualification = HighestQualification;
                L.MobileNo = MobileNo;
                L.Password = Password;
                L.PinCode = PinCode;
                L.RelativePhoneNo = RelativePhoneNo;
                L.Salary = Salary;
                L.Status = status;
                L.Type = Convert.ToInt32(Role);
                L.UserName = UserName;
                L.DOJ = Convert.ToDateTime(DateTime.ParseExact(JoiningDate == string.Empty ? "01/01/1900" : JoiningDate, "dd/MM/yyyy", CultureInfo.InvariantCulture).ToString("MM/dd/yyyy", CultureInfo.InvariantCulture));
                L.DOL = Convert.ToDateTime(DateTime.ParseExact(DOL == string.Empty ? "01/01/1900" : JoiningDate, "dd/MM/yyyy", CultureInfo.InvariantCulture).ToString("MM/dd/yyyy", CultureInfo.InvariantCulture));
                
                PE.AddTotbl_Login(L);
                PE.SaveChanges();
                returnvalue = 1;
            }
            return returnvalue;
        }

        //
        // POST: /Account/Register

        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public ActionResult Register(RegisterModel model)
        {
            if (ModelState.IsValid)
            {
                // Attempt to register the user
                try
                {
                     DateTime _DOJ = Convert.ToDateTime(DateTime.ParseExact(model.DoJ, "dd/MM/yyyy", CultureInfo.InvariantCulture).ToString("MM/dd/yyyy", CultureInfo.InvariantCulture));
                    tbl_Login l = new tbl_Login();
                    l.Address = model.Address;
                    l.City = model.City;
                    l.DOJ = _DOJ;
                    l.EmailID = model.EmailID;
                    l.FatherName = model.FatherName;
                    l.Gender = Convert.ToInt32(model.Gender);
                    l.HighestQualification = model.HighestQualification;
                    l.MobileNo = model.MobileNo;
                    l.Name = model.Name;
                    l.PinCode = model.PinCode;
                    l.RelativePhoneNo = model.RelativeContactNo;
                    l.Salary = model.Salary;
                    l.Status = Convert.ToInt32(model.Status);
                    l.UserName = model.UserName;
                    l.Password = model.Password;
                    PE.AddTotbl_Login(l);
                    PE.SaveChanges();

                    TempData["Success"] = "1";                   
                    //WebSecurity.CreateUserAndAccount(model.UserName, model.Password);
                    //WebSecurity.Login(model.UserName, model.Password);
                    
                    return RedirectToAction("Register", "Account");
                }
                catch (MembershipCreateUserException e)
                {
                    ModelState.AddModelError("", ErrorCodeToString(e.StatusCode));
                }
            }

            // If we got this far, something failed, redisplay form
            return View(model);
        }

        //
        // POST: /Account/Disassociate

        //[HttpPost]
        //[ValidateAntiForgeryToken]
        //public ActionResult Disassociate(string provider, string providerUserId)
        //{
        //    string ownerAccount = OAuthWebSecurity.GetUserName(provider, providerUserId);
        //    ManageMessageId? message = null;

        //    // Only disassociate the account if the currently logged in user is the owner
        //    if (ownerAccount == User.Identity.Name)
        //    {
        //        // Use a transaction to prevent the user from deleting their last login credential
        //        using (var scope = new TransactionScope(TransactionScopeOption.Required, new TransactionOptions { IsolationLevel = IsolationLevel.Serializable }))
        //        {
        //            bool hasLocalAccount = OAuthWebSecurity.HasLocalAccount(WebSecurity.GetUserId(User.Identity.Name));
        //            if (hasLocalAccount || OAuthWebSecurity.GetAccountsFromUserName(User.Identity.Name).Count > 1)
        //            {
        //                OAuthWebSecurity.DeleteAccount(provider, providerUserId);
        //                scope.Complete();
        //                message = ManageMessageId.RemoveLoginSuccess;
        //            }
        //        }
        //    }

        //    return RedirectToAction("Manage", new { Message = message });
        //}

        //
        // GET: /Account/Manage

        public ActionResult Manage(ManageMessageId? message)
        {
            ViewBag.StatusMessage =
                message == ManageMessageId.ChangePasswordSuccess ? "Your password has been changed."
                : message == ManageMessageId.SetPasswordSuccess ? "Your password has been set."
                : message == ManageMessageId.RemoveLoginSuccess ? "The external login was removed."
                : "";
            ViewBag.HasLocalPassword = OAuthWebSecurity.HasLocalAccount(WebSecurity.GetUserId(User.Identity.Name));
            ViewBag.ReturnUrl = Url.Action("Manage");
            return View();
        }

        //
        // POST: /Account/Manage

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Manage(LocalPasswordModel model)
        {
            bool hasLocalAccount = OAuthWebSecurity.HasLocalAccount(WebSecurity.GetUserId(User.Identity.Name));
            ViewBag.HasLocalPassword = hasLocalAccount;
            ViewBag.ReturnUrl = Url.Action("Manage");
            if (hasLocalAccount)
            {
                if (ModelState.IsValid)
                {
                    // ChangePassword will throw an exception rather than return false in certain failure scenarios.
                    bool changePasswordSucceeded;
                    try
                    {
                        changePasswordSucceeded = WebSecurity.ChangePassword(User.Identity.Name, model.OldPassword, model.NewPassword);
                    }
                    catch (Exception)
                    {
                        changePasswordSucceeded = false;
                    }

                    if (changePasswordSucceeded)
                    {
                        return RedirectToAction("Manage", new { Message = ManageMessageId.ChangePasswordSuccess });
                    }
                    else
                    {
                        ModelState.AddModelError("", "The current password is incorrect or the new password is invalid.");
                    }
                }
            }
            else
            {
                // User does not have a local password so remove any validation errors caused by a missing
                // OldPassword field
                ModelState state = ModelState["OldPassword"];
                if (state != null)
                {
                    state.Errors.Clear();
                }

                if (ModelState.IsValid)
                {
                    try
                    {
                        WebSecurity.CreateAccount(User.Identity.Name, model.NewPassword);
                        return RedirectToAction("Manage", new { Message = ManageMessageId.SetPasswordSuccess });
                    }
                    catch (Exception e)
                    {
                        ModelState.AddModelError("", e);
                    }
                }
            }

            // If we got this far, something failed, redisplay form
            return View(model);
        }

        //
        // POST: /Account/ExternalLogin

        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public ActionResult ExternalLogin(string provider, string returnUrl)
        {
            return new ExternalLoginResult(provider, Url.Action("ExternalLoginCallback", new { ReturnUrl = returnUrl }));
        }

        //
        // GET: /Account/ExternalLoginCallback

        [AllowAnonymous]
        public ActionResult ExternalLoginCallback(string returnUrl)
        {
            AuthenticationResult result = OAuthWebSecurity.VerifyAuthentication(Url.Action("ExternalLoginCallback", new { ReturnUrl = returnUrl }));
            if (!result.IsSuccessful)
            {
                return RedirectToAction("ExternalLoginFailure");
            }

            if (OAuthWebSecurity.Login(result.Provider, result.ProviderUserId, createPersistentCookie: false))
            {
                return RedirectToLocal(returnUrl);
            }

            if (User.Identity.IsAuthenticated)
            {
                // If the current user is logged in add the new account
                OAuthWebSecurity.CreateOrUpdateAccount(result.Provider, result.ProviderUserId, User.Identity.Name);
                return RedirectToLocal(returnUrl);
            }
            else
            {
                // User is new, ask for their desired membership name
                string loginData = OAuthWebSecurity.SerializeProviderUserId(result.Provider, result.ProviderUserId);
                ViewBag.ProviderDisplayName = OAuthWebSecurity.GetOAuthClientData(result.Provider).DisplayName;
                ViewBag.ReturnUrl = returnUrl;
                return View("ExternalLoginConfirmation", new RegisterExternalLoginModel { UserName = result.UserName, ExternalLoginData = loginData });
            }
        }

        //
        // POST: /Account/ExternalLoginConfirmation

        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public ActionResult ExternalLoginConfirmation(RegisterExternalLoginModel model, string returnUrl)
        {
            string provider = null;
            string providerUserId = null;

            if (User.Identity.IsAuthenticated || !OAuthWebSecurity.TryDeserializeProviderUserId(model.ExternalLoginData, out provider, out providerUserId))
            {
                return RedirectToAction("Manage");
            }

            if (ModelState.IsValid)
            {
                // Insert a new user into the database
                using (UsersContext db = new UsersContext())
                {
                    UserProfile user = db.UserProfiles.FirstOrDefault(u => u.UserName.ToLower() == model.UserName.ToLower());
                    // Check if user already exists
                    if (user == null)
                    {
                        // Insert name into the profile table
                        db.UserProfiles.Add(new UserProfile { UserName = model.UserName });
                        db.SaveChanges();

                        OAuthWebSecurity.CreateOrUpdateAccount(provider, providerUserId, model.UserName);
                        OAuthWebSecurity.Login(provider, providerUserId, createPersistentCookie: false);

                        return RedirectToLocal(returnUrl);
                    }
                    else
                    {
                        ModelState.AddModelError("UserName", "User name already exists. Please enter a different user name.");
                    }
                }
            }

            ViewBag.ProviderDisplayName = OAuthWebSecurity.GetOAuthClientData(provider).DisplayName;
            ViewBag.ReturnUrl = returnUrl;
            return View(model);
        }

        //
        // GET: /Account/ExternalLoginFailure

        [AllowAnonymous]
        public ActionResult ExternalLoginFailure()
        {
            return View();
        }

        [AllowAnonymous]
        [ChildActionOnly]
        public ActionResult ExternalLoginsList(string returnUrl)
        {
            ViewBag.ReturnUrl = returnUrl;
            return PartialView("_ExternalLoginsListPartial", OAuthWebSecurity.RegisteredClientData);
        }

        [ChildActionOnly]
        public ActionResult RemoveExternalLogins()
        {
            ICollection<OAuthAccount> accounts = OAuthWebSecurity.GetAccountsFromUserName(User.Identity.Name);
            List<ExternalLogin> externalLogins = new List<ExternalLogin>();
            foreach (OAuthAccount account in accounts)
            {
                AuthenticationClientData clientData = OAuthWebSecurity.GetOAuthClientData(account.Provider);

                externalLogins.Add(new ExternalLogin
                {
                    Provider = account.Provider,
                    ProviderDisplayName = clientData.DisplayName,
                    ProviderUserId = account.ProviderUserId,
                });
            }

            ViewBag.ShowRemoveButton = externalLogins.Count > 1 || OAuthWebSecurity.HasLocalAccount(WebSecurity.GetUserId(User.Identity.Name));
            return PartialView("_RemoveExternalLoginsPartial", externalLogins);
        }

        #region Helpers
        private ActionResult RedirectToLocal(string returnUrl)
        {
            if (Url.IsLocalUrl(returnUrl))
            {
                return Redirect(returnUrl);
            }
            else
            {
                return RedirectToAction("Index", "Home");
            }
        }

        public enum ManageMessageId
        {
            ChangePasswordSuccess,
            SetPasswordSuccess,
            RemoveLoginSuccess,
        }

        internal class ExternalLoginResult : ActionResult
        {
            public ExternalLoginResult(string provider, string returnUrl)
            {
                Provider = provider;
                ReturnUrl = returnUrl;
            }

            public string Provider { get; private set; }
            public string ReturnUrl { get; private set; }

            public override void ExecuteResult(ControllerContext context)
            {
                OAuthWebSecurity.RequestAuthentication(Provider, ReturnUrl);
            }
        }

        private static string ErrorCodeToString(MembershipCreateStatus createStatus)
        {
            // See http://go.microsoft.com/fwlink/?LinkID=177550 for
            // a full list of status codes.
            switch (createStatus)
            {
                case MembershipCreateStatus.DuplicateUserName:
                    return "User name already exists. Please enter a different user name.";

                case MembershipCreateStatus.DuplicateEmail:
                    return "A user name for that e-mail address already exists. Please enter a different e-mail address.";

                case MembershipCreateStatus.InvalidPassword:
                    return "The password provided is invalid. Please enter a valid password value.";

                case MembershipCreateStatus.InvalidEmail:
                    return "The e-mail address provided is invalid. Please check the value and try again.";

                case MembershipCreateStatus.InvalidAnswer:
                    return "The password retrieval answer provided is invalid. Please check the value and try again.";

                case MembershipCreateStatus.InvalidQuestion:
                    return "The password retrieval question provided is invalid. Please check the value and try again.";

                case MembershipCreateStatus.InvalidUserName:
                    return "The user name provided is invalid. Please check the value and try again.";

                case MembershipCreateStatus.ProviderError:
                    return "The authentication provider returned an error. Please verify your entry and try again. If the problem persists, please contact your system administrator.";

                case MembershipCreateStatus.UserRejected:
                    return "The user creation request has been canceled. Please verify your entry and try again. If the problem persists, please contact your system administrator.";

                default:
                    return "An unknown error occurred. Please verify your entry and try again. If the problem persists, please contact your system administrator.";
            }
        }
        #endregion
    }
}
