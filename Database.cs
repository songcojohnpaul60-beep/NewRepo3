

using System;
using System.Collections.Generic;
using System.Data; // Siguraduhing nandito ito
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace billot
{
    // 1. Gawing 'public' ang class imbes na 'internal'
    public class Database
    {
        DataTable dTable;
        SqlDataAdapter sqlDA;
        SqlCommand sqlCmd;

        // 2. Gawing 'public' ang SqlConnection para ma-access ng ibang forms
        public SqlConnection sqlCon;
        string ConStr;

        public Database()
        {
            // Inayos ko rin ang Connection String para maging portable gamit ang |DataDirectory|
            // Siguraduhin na ang dbrent.mdf ay nasa loob ng iyong Project Folder
            ConStr = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=|DataDirectory|\dbrent.mdf;Integrated Security=True";

            sqlCon = new SqlConnection(ConStr);

            if (sqlCon.State == ConnectionState.Closed)
            {
                sqlCon.Open();
            }
        }

        public int cudCMD(string sql)
        {
            sqlCmd = new SqlCommand(sql, sqlCon);
            return sqlCmd.ExecuteNonQuery();
        }

        public DataTable selectCmd(string sql)
        {
            dTable = new DataTable();
            sqlDA = new SqlDataAdapter(sql, ConStr);
            sqlDA.Fill(dTable);
            sqlDA.Dispose();
            return dTable;
        }
    }
}


/*using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.SqlClient;

namespace billot
{
    internal class Database
    {
        DataTable dTable;
        SqlDataAdapter sqlDA;
        SqlCommand sqlCmd;
        SqlConnection sqlCon;
        string ConStr;
    


    public Database()
        {
            ConStr = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=\dbrent.mdf;Integrated Security=True";
            sqlCon = new SqlConnection(ConStr);
            sqlCon.Open();
        }

        public int cudCMD(string sql)
        {
            sqlCmd = new SqlCommand(sql, sqlCon);
            return sqlCmd.ExecuteNonQuery();
        }

        public DataTable selectCmd(string sql)
        {
            dTable = new DataTable();
            sqlDA = new SqlDataAdapter(sql, ConStr);
            sqlDA.Fill(dTable);
            sqlDA.Dispose();
            return dTable;
        }
    }
}
*/