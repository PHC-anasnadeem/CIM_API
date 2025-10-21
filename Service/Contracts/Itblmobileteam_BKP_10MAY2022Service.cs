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
public interface Itblmobileteam_BKP_10MAY2022Service : IDisposable
{
 IEnumerable<tblmobileteam_BKP_10MAY2022> Gettblmobileteam_BKP_10MAY2022s();
IQueryable<tblmobileteam_BKP_10MAY2022> Gettblmobileteam_BKP_10MAY2022s(Expression<Func<tblmobileteam_BKP_10MAY2022, bool>> where);
tblmobileteam_BKP_10MAY2022 Gettblmobileteam_BKP_10MAY2022ById(int id);
void Inserttblmobileteam_BKP_10MAY2022(tblmobileteam_BKP_10MAY2022 objtblmobileteam_BKP_10MAY2022);
void InsertBulktblmobileteam_BKP_10MAY2022(IEnumerable<tblmobileteam_BKP_10MAY2022> objtblmobileteam_BKP_10MAY2022);
void Updatetblmobileteam_BKP_10MAY2022(tblmobileteam_BKP_10MAY2022 objtblmobileteam_BKP_10MAY2022);
void Deletetblmobileteam_BKP_10MAY2022(tblmobileteam_BKP_10MAY2022 objtblmobileteam_BKP_10MAY2022);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
