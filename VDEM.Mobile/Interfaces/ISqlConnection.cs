using SQLite;
using System;
using System.Collections.Generic;
using System.Text;

namespace VDEM.Mobile.Interfaces
{
    public interface ISqlConnection
    {
        SQLiteConnection Connection();
    }
}
