/**
 * C# file with security vulnerabilities for testing Security Code Scan
 */

using System;
using System.Data.SqlClient;
using System.Diagnostics;
using System.IO;
using System.Security.Cryptography;
using System.Web;
using System.Web.Mvc;

namespace VulnerableApp
{
    public class VulnerableController : Controller
    {
        // Hardcoded credentials
        private const string ApiKey = "sk-1234567890abcdef";
        private const string Password = "admin123";
        private const string ConnectionString = "Server=myserver;Database=mydb;User Id=sa;Password=P@ssw0rd;";

        // SQL Injection
        public ActionResult GetUser(string userId)
        {
            using (var conn = new SqlConnection(ConnectionString))
            {
                conn.Open();
                var cmd = new SqlCommand($"SELECT * FROM Users WHERE Id = {userId}", conn);  // SQL injection
                var reader = cmd.ExecuteReader();
                return View(reader);
            }
        }

        // Command Injection
        public ActionResult ExecuteCommand(string command)
        {
            Process.Start("cmd.exe", "/c " + command);  // Command injection
            return Content("Command executed");
        }

        // XSS vulnerability
        public ActionResult Search(string query)
        {
            return Content($"<html><body>Results for: {query}</body></html>");  // XSS
        }

        // Path Traversal
        public ActionResult ReadFile(string filename)
        {
            string content = File.ReadAllText(filename);  // Path traversal
            return Content(content);
        }

        // Weak cryptography - MD5
        public string HashPasswordMD5(string password)
        {
            using (var md5 = MD5.Create())  // Weak hash
            {
                byte[] hash = md5.ComputeHash(System.Text.Encoding.UTF8.GetBytes(password));
                return Convert.ToBase64String(hash);
            }
        }

        // Weak cryptography - SHA1
        public string HashPasswordSHA1(string password)
        {
            using (var sha1 = SHA1.Create())  // Weak hash
            {
                byte[] hash = sha1.ComputeHash(System.Text.Encoding.UTF8.GetBytes(password));
                return Convert.ToBase64String(hash);
            }
        }

        // Weak cryptography - DES
        public byte[] EncryptDES(string data, string key)
        {
            using (var des = DES.Create())  // Weak encryption algorithm
            {
                des.Key = System.Text.Encoding.UTF8.GetBytes(key);
                des.IV = new byte[8];
                using (var encryptor = des.CreateEncryptor())
                {
                    byte[] dataBytes = System.Text.Encoding.UTF8.GetBytes(data);
                    return encryptor.TransformFinalBlock(dataBytes, 0, dataBytes.Length);
                }
            }
        }

        // Insecure random
        public string GenerateToken()
        {
            Random rand = new Random();  // Weak random for security
            return rand.Next(100000, 999999).ToString();
        }

        // LDAP Injection
        public void SearchLDAP(string username)
        {
            string filter = $"(uid={username})";  // LDAP injection
            // DirectorySearcher searcher = new DirectorySearcher(filter);
        }

        // XML External Entity (XXE)
        public void ParseXML(string xml)
        {
            var settings = new System.Xml.XmlReaderSettings();
            // XXE vulnerability - DTD processing enabled by default
            var reader = System.Xml.XmlReader.Create(new StringReader(xml), settings);
            reader.Read();
        }

        // Insecure cookie
        public ActionResult Login(string username)
        {
            var cookie = new HttpCookie("session", username);
            cookie.Secure = false;  // Insecure cookie
            cookie.HttpOnly = false;  // Not HttpOnly
            Response.Cookies.Add(cookie);
            return RedirectToAction("Index");
        }

        // Open redirect
        public ActionResult Redirect(string url)
        {
            return Redirect(url);  // Open redirect vulnerability
        }

        // CSRF missing
        [HttpPost]
        public ActionResult DeleteAccount(int userId)
        {
            // No ValidateAntiForgeryToken attribute - CSRF vulnerability
            // DeleteUser(userId);
            return Content("Account deleted");
        }

        // Unsafe deserialization
        public object DeserializeData(byte[] data)
        {
            var formatter = new System.Runtime.Serialization.Formatters.Binary.BinaryFormatter();
            using (var stream = new MemoryStream(data))
            {
                return formatter.Deserialize(stream);  // Insecure deserialization
            }
        }

        // Directory listing enabled
        public ActionResult ListFiles(string directory)
        {
            var files = Directory.GetFiles(directory);  // Information disclosure
            return Json(files, JsonRequestBehavior.AllowGet);
        }
    }
}
