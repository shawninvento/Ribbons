using Ribbons.Data;
using System;
using System.Collections.Generic;
using System.Text;

namespace Ribbons.Users.Data
{
    public class UserDbOracle : UserDb
    {
        public UserDbOracle() : base(DatabaseEngine.Oracle) { }
    }
}
