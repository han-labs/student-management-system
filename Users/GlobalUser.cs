using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Drawing;


namespace Day02
{
    public static class GlobalUser
    {
        public static int UserID { get; set; }
        public static string Username { get; set; }
        public static string FirstName { get; set; }
        public static string LastName { get; set; }
        public static Image ProfilePicture { get; set; }

        public static void Clear()
        {
            UserID = 0;
            Username = null;
            FirstName = null;
            LastName = null;
            ProfilePicture = null;
        }
    }
}
