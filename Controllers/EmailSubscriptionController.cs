
using System;
using System.Configuration;
using System.Data;
using System.Data.EntityClient;
using System.Data.SqlClient;
using System.ComponentModel.DataAnnotations;
using System.Security.Cryptography;
using System.Text;
using System.Web.Mvc;
using Hindustancopperlimited.Models;
using Hindustancopperlimited.GlobalClass;

namespace Hindustancopperlimited.Controllers
{
    public class EmailSubscriptionController : Controller
    {
        // =========================================
        // DATABASE CONNECTION
        // =========================================

        private string GetSqlConnectionString()
        {
            ConnectionStringSettings settings =
                ConfigurationManager.ConnectionStrings["HclEntities"];

            if (settings == null || string.IsNullOrWhiteSpace(settings.ConnectionString))
            {
                throw new ConfigurationErrorsException(
                    "HclEntities connection string was not found in Web.config.");
            }

            return settings.ConnectionString;
        }

        // =========================================
        // GENERATE SECURE TOKEN
        // =========================================

        private string GenerateToken()
        {
            byte[] bytes = new byte[32];

            using (RandomNumberGenerator rng = RandomNumberGenerator.Create())
            {
                rng.GetBytes(bytes);
            }

            return Convert.ToBase64String(bytes)
                .Replace("+", "-")
                .Replace("/", "_")
                .Replace("=", "");
        }

        // =========================================
        // GENERATE TOKEN HASH
        // =========================================

        private string GenerateTokenHash(string token)
        {
            using (SHA256 sha = SHA256.Create())
            {
                byte[] bytes = sha.ComputeHash( Encoding.UTF8.GetBytes(token));
                StringBuilder result = new StringBuilder();
                foreach (byte b in bytes)
                {
                    result.Append(b.ToString("x2"));
                }
                return result.ToString();
            }
        }

        // =========================================
        // GENERATE ABSOLUTE URL
        // =========================================

        private string GetAbsoluteUrl(string action,object routeValues)
        {
            return Url.Action( action,"EmailSubscription", routeValues, Request.Url.Scheme);
        }

        // =========================================
        // SUBSCRIBE
        // =========================================

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Subscribe(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
            {
                return Content( "Please enter your email address.");
            }
            //return Content("Thank you! Please check your email " + "and verify your subscription.");
            return Redirect(Request.UrlReferrer?.ToString() ?? Url.Action("Index", "Home"));
            #region Block
            //email = email.Trim();
            //if (email.Length > 254 || !new EmailAddressAttribute().IsValid(email))
            //{
            //    return Content(  "Please enter a valid email address.");
            //}
            //string token = GenerateToken();
            //string tokenHash = GenerateTokenHash(token);
            //DateTime expiry = DateTime.Now.AddHours(24);
            //try
            //{
            //    int result;
            //    using (SqlConnection con = new SqlConnection(GetSqlConnectionString()))
            //    {
            //        using (SqlCommand cmd =  new SqlCommand( "dbo.USP_EmailSubscription_Subscribe", con))
            //        {
            //            cmd.CommandType = CommandType.StoredProcedure;
            //            cmd.Parameters.Add("@Email",  SqlDbType.NVarChar, 254).Value = email;
            //            cmd.Parameters.Add( "@TokenHash", SqlDbType.NVarChar,64).Value = tokenHash;
            //            cmd.Parameters.Add( "@Expiry", SqlDbType.DateTime).Value = expiry;
            //            con.Open();
            //            object dbResult = cmd.ExecuteScalar();
            //            result = Convert.ToInt32(dbResult);
            //        }
            //    }
            //    if (result == 2)
            //    {
            //        return Content( "This email address is already subscribed.");
            //    }

            //    if (result != 1)
            //    {
            //        return Content( "Unable to process your subscription. Please try again.");
            //    }
            //    string verifyUrl = GetAbsoluteUrl(  "Verify", new { token = token });
            //    string message =
            //        "Thank you for subscribing to Hindustan Copper Limited."
            //        + "<br/><br/>"
            //        + "Please click the link below to verify your email address:"
            //        + "<br/><br/>"
            //        + "<a href='" + verifyUrl + "'>Verify Email Address</a>"
            //        + "<br/><br/>"
            //        + "This verification link will expire in 24 hours.";
            //    string emailResult = Utility.SendEmail( email, "HCL Email Subscription Verification", message);
            //    if (string.IsNullOrEmpty(emailResult))
            //    {
            //        return Content( "Your subscription request was saved, "  + "but the verification email could not be sent. " + "Please try again.");
            //    }
            //    return Content( "Thank you! Please check your email " + "and verify your subscription.");
            //}
            //catch (Exception ex)
            //{
            //    return Content( "Something went wrong while processing your subscription. " + "Please try again later.");
            //}
            #endregion Block
        }

        // =========================================
        // VERIFY EMAIL
        // =========================================


        [HttpGet]
        public ActionResult Verify(string token)
        {
            if (string.IsNullOrWhiteSpace(token))
            {
                return Content("Invalid verification link.");
            }
            string tokenHash = GenerateTokenHash(token);
            // Generate a separate unsubscribe token.
            string unsubscribeToken = GenerateToken();
            string unsubscribeHash = GenerateTokenHash(unsubscribeToken);
            try
            {
                int result = 0;  int subscriptionId = 0;  string email = null;
                using (SqlConnection con = new SqlConnection(GetSqlConnectionString()))
                {
                    using (SqlCommand cmd = new SqlCommand( "dbo.USP_EmailSubscription_Verify", con))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.Add( "@TokenHash", SqlDbType.NVarChar, 64).Value = tokenHash;
                        cmd.Parameters.Add( "@UnsubscribeTokenHash", SqlDbType.NVarChar, 64).Value = unsubscribeHash;
                        con.Open();
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                result = Convert.ToInt32(reader["Result"]);
                                if (result == 1)
                                {
                                    subscriptionId = Convert.ToInt32( reader["SubscriptionId"]);
                                    email = Convert.ToString( reader["Email"]);
                                }
                            }
                        }
                    }
                }
                if (result != 1 || subscriptionId <= 0 || string.IsNullOrEmpty(email))
                {
                    return Content( "This verification link is invalid, expired " + "or has already been used.");
                }
                // Generate unsubscribe URL with actual SubscriptionId.
                string unsubscribeUrl = GetAbsoluteUrl("Unsubscribe", new { id = subscriptionId, token = unsubscribeToken});
                string message =
                    "Your email address has been successfully verified."
                    + "<br/><br/>"
                    + "Thank you for subscribing to Hindustan Copper Limited."
                    + "<br/><br/>"
                    + "To unsubscribe from email updates, use the link below:"
                    + "<br/><br/>"
                    + "<a href='" + unsubscribeUrl + "'>Unsubscribe</a>";

                // Send confirmation email.
                Utility.SendEmail( email,"HCL Subscription Confirmed", message);
                return Content( "Your email address has been verified successfully. " + "Thank you for subscribing.");
            }
            catch (Exception ex)
            {
                // Log exception securely in production.
                return Content( "Unable to verify your email. Please try again later.");
            }
        }

        // =========================================
        // UNSUBSCRIBE
        // =========================================

        [HttpGet]
        public ActionResult Unsubscribe(int id, string token)
        {
            if (id <= 0 || string.IsNullOrWhiteSpace(token))
            {
                return Content("Invalid unsubscribe link.");
            }
            string tokenHash = GenerateTokenHash(token);
            try
            {
                int result = 0;
                using (SqlConnection con =   new SqlConnection(GetSqlConnectionString()))
                {
                    using (SqlCommand cmd = new SqlCommand( "dbo.USP_EmailSubscription_Unsubscribe", con))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.Add( "@SubscriptionId", SqlDbType.Int).Value = id;
                        cmd.Parameters.Add( "@TokenHash", SqlDbType.NVarChar,64).Value = tokenHash;
                        con.Open();
                        object dbResult = cmd.ExecuteScalar();
                        if (dbResult != null && dbResult != DBNull.Value)
                        {
                            result = Convert.ToInt32(dbResult);
                        }
                    }
                }

                if (result == 1)
                {
                    return Content( "You have successfully unsubscribed " + "from HCL email updates.");
                }
                return Content(  "This unsubscribe link is invalid " + "or has already been used.");

            }
            catch (Exception ex)
            {
                // Log exception securely in production.
                return Content( "Unable to process your unsubscribe request. "  + "Please try again later.");
            }
        }
    }
}
