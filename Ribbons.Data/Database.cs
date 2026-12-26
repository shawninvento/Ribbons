using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Ribbons.Data
{
    public abstract class Database : DbContext
    {
        protected DatabaseEngine DatabaseEngine { get; }

        protected Database(DatabaseEngine databaseEngine)
        {
            DatabaseEngine = databaseEngine;
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            switch (DatabaseEngine)
            {
                case DatabaseEngine.MsSql:
                    optionsBuilder.UseSqlServer();
                    break;
                case DatabaseEngine.MySql:
                    optionsBuilder.UseMySQL();
                    break;
                case DatabaseEngine.NpgSql:
                    optionsBuilder.UseNpgsql();
                    break;
                case DatabaseEngine.Oracle:
                    optionsBuilder.UseOracle();
                    break;
                case DatabaseEngine.Sqlite:
                    optionsBuilder.UseSqlite();
                    break;
                default:
                    throw new InvalidOperationException();
            }

            base.OnConfiguring(optionsBuilder);
        }
    }
}