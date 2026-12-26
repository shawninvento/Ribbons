using Ribbons.Data;
using System;
using System.Collections.Generic;
using System.Text;

namespace Ribbons.Users.Data
{
    public class UserDbMySql : UserDb
    {
        public UserDbMySql() : base(DatabaseEngine.MySql)
        {
        }
    }
}