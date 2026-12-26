using System;
using System.Collections.Generic;
using System.Text;

namespace Ribbons.Data
{
    public abstract class DatabaseProvider<TDatabase> where TDatabase : Database
    {
        protected abstract TDatabase GetInstance();
    }
}