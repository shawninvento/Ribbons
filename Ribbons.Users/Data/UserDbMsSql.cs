using Ribbons.Data;
using System;
using System.Collections.Generic;
using System.Text;

namespace Ribbons.Users.Data
{
    public class UserDbMsSql : UserDb
    {
        public UserDbMsSql() : base(DatabaseEngine.MsSql) { }
    }
}
