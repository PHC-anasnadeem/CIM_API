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
public interface Itblmobileteam_BKP_11APR2023Service : IDisposable
{
 IEnumerable<tblmobileteam_BKP_11APR2023> Gettblmobileteam_BKP_11APR2023s();
IQueryable<tblmobileteam_BKP_11APR2023> Gettblmobileteam_BKP_11APR2023s(Expression<Func<tblmobileteam_BKP_11APR2023, bool>> where);
tblmobileteam_BKP_11APR2023 Gettblmobileteam_BKP_11APR2023ById(int id);
void Inserttblmobileteam_BKP_11APR2023(tblmobileteam_BKP_11APR2023 objtblmobileteam_BKP_11APR2023);
void InsertBulktblmobileteam_BKP_11APR2023(IEnumerable<tblmobileteam_BKP_11APR2023> objtblmobileteam_BKP_11APR2023);
void Updatetblmobileteam_BKP_11APR2023(tblmobileteam_BKP_11APR2023 objtblmobileteam_BKP_11APR2023);
void Deletetblmobileteam_BKP_11APR2023(tblmobileteam_BKP_11APR2023 objtblmobileteam_BKP_11APR2023);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
