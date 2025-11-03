using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess.Context
{
    internal class DatabaseVersionHelper
    {
        internal static int GetHighestDatabaseVersion(DBData context)
        {
            var current = context.Versions
                .OrderByDescending(v => v.ReleaseDate)
                .FirstOrDefault();

            if (current == null)
                return 0; // Handle case where no versions exist

            return current.VersionNo;
        }
    }
}
