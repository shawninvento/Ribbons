using Ribbons.Data;
using System;
using System.Collections.Generic;
using System.Text;

namespace Ribbons.Users.Data
{
    public abstract class UserDb : Database
    {
        protected UserDb(DatabaseEngine databaseEngine) : base(databaseEngine)
        {
        }
    }
}