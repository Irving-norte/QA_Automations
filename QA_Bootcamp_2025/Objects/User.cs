using aUI.Automation.HelperObjects.Models;

namespace QA_Bootcamp_2025.Objects
{
    public class User : IUser
    {
        public string Username { get; set; }
        public string Password { get; set; }
        public string SecretKey { get; set; }
        public int Salid { get; set; }
        public bool Valid { get; set; }
        public bool RememberMe { get; set; }
        public bool DHOnly { get; set; }
        public User()
        {
            Username = string.Empty;
            Password = string.Empty;
            SecretKey = string.Empty;
            Valid = true;
            RememberMe = true;
        }
    }
}