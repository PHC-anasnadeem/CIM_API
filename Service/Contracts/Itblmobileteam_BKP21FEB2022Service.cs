using System;
using System.Collections.Generic;
using DataAccess.BLL;
using System.Collections;
using Microsoft.Data.SqlClient;
using System.Data;
using System.Linq.Expressions;
using System.Linq;
namespace Service.Contracts
{
public interface Itblmobileteam_BKP21FEB2022Service : IDisposable
{
 IEnumerable<tblmobileteam_BKP21FEB2022> Gettblmobileteam_BKP21FEB2022s();
IQueryable<tblmobileteam_BKP21FEB2022> Gettblmobileteam_BKP21FEB2022s(Expression<Func<tblmobileteam_BKP21FEB2022, bool>> where);
tblmobileteam_BKP21FEB2022 Gettblmobileteam_BKP21FEB2022ById(int id);
void Inserttblmobileteam_BKP21FEB2022(tblmobileteam_BKP21FEB2022 objtblmobileteam_BKP21FEB2022);
void InsertBulktblmobileteam_BKP21FEB2022(IEnumerable<tblmobileteam_BKP21FEB2022> objtblmobileteam_BKP21FEB2022);
void Updatetblmobileteam_BKP21FEB2022(tblmobileteam_BKP21FEB2022 objtblmobileteam_BKP21FEB2022);
void Deletetblmobileteam_BKP21FEB2022(tblmobileteam_BKP21FEB2022 objtblmobileteam_BKP21FEB2022);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
