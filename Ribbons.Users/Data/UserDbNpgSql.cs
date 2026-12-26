using Ribbons.Data;
using System;
using System.Collections.Generic;
using System.Text;

namespace Ribbons.Users.Data
{
    public class UserDbNpgSql : UserDb
    {
        public UserDbNpgSql() : base(DatabaseEngine.NpgSql) { }
    }
}
