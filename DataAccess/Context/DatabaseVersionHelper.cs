using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;

namespace DataAccess.Context
{
    internal class DatabaseVersionHelper
    {
        internal static int GetHighestDatabaseVersion(Database context)
        {
            try
            {
                var current = context.Versions
                    .OrderByDescending(v => v.ReleaseDate)
                    .FirstOrDefault();

                if (current == null)
                {
                    return 0;
                }

                return current.VersionNo;
            }
            catch (SqlException ex) when (ex.Number == 208)
            {
                return 0;
            }
            catch (Exception)
            {
                throw;
            }
        }
    }
}
