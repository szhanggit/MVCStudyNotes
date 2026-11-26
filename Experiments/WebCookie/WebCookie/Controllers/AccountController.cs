using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using WebCookie.Infrastructure;
using WebCookie.Models;

namespace WebCookie.Controllers
{
    public class AccountController : Controller
    {
        private bool IfUseRememberMe = true;
        private string desKey = ConfigurationManager.AppSettings["DESKEY"];

        // GET: Account
        public ActionResult Index()
        {
            return View();
        }

        public ActionResult Login()
        {
            CookieModel cookie_model = new CookieModel();
            string cookieName = nameof(CookieModel).GetHashCode().ToString();
            var cookie = Request.Cookies.Get(cookieName);
            //Response.Cookies[cookieName].Expires = DateTime.Now.AddDays(-1);

            if (cookie != null && IfUseRememberMe)
            {
                var cookieObj = Security.DecryptDES(cookie.Value, desKey, desKey);
                cookie_model = JsonConvert.DeserializeObject<CookieModel>(cookieObj);
                LoginModelRequest model = new LoginModelRequest();
                model.AccountName = cookie_model.AccountName;
                model.AccountPwd = cookie_model.Pwd;
                model.RememberMe = Convert.ToBoolean(cookie_model.IsRemember);
                return View(model);
            }
            else
            {
                return View();
            }
        }

        [HttpPost]
        public ActionResult Login(LoginModelRequest model)
        {
            string cookieName = nameof(CookieModel).GetHashCode().ToString();
            if (model.RememberMe && IfUseRememberMe)
            {
                var cookie = new HttpCookie(cookieName);
                CookieModel cookie_model = new CookieModel();
                cookie_model.AccountName = model.AccountName;
                cookie_model.Pwd = model.AccountPwd;
                cookie_model.IsRemember = model.RememberMe.ToString();
                cookie.Value = Security.EncryptDES(JsonConvert.SerializeObject(cookie_model), desKey, desKey);
                cookie.HttpOnly = true;//
                cookie.Expires = DateTime.Now.AddDays(1);//
                Response.Cookies.Set(cookie);
            }
            else if (Response.Cookies[cookieName] != null)
            {
                Response.Cookies[cookieName].Expires = DateTime.Now.AddDays(-1);
            }





            return View();
        }

        private string UpdateViewTokenInCookie(HttpCookie cookie, ConsumerToken newViewToken)
        {
            CookieModel cookieModel = null;
            try
            {
                string decryptedCookie = Security.DecryptDES(cookie.Value, desKey, desKey);
                cookieModel = JsonConvert.DeserializeObject<CookieModel>(decryptedCookie);
                if (cookieModel != null)
                {
                    cookieModel.ViewToken = newViewToken.TokenValue.ToString();
                }
                else throw new Exception("Cookie is null");
                return Security.EncryptDES(JsonConvert.SerializeObject(cookieModel), desKey, desKey);
            }
            catch (Exception ex)
            {
                return string.Empty;
            }
        }
    }
}