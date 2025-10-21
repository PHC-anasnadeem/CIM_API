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
public interface Itblmobileteam_BKP_20Dec2021Service : IDisposable
{
 IEnumerable<tblmobileteam_BKP_20Dec2021> Gettblmobileteam_BKP_20Dec2021s();
IQueryable<tblmobileteam_BKP_20Dec2021> Gettblmobileteam_BKP_20Dec2021s(Expression<Func<tblmobileteam_BKP_20Dec2021, bool>> where);
tblmobileteam_BKP_20Dec2021 Gettblmobileteam_BKP_20Dec2021ById(int id);
void Inserttblmobileteam_BKP_20Dec2021(tblmobileteam_BKP_20Dec2021 objtblmobileteam_BKP_20Dec2021);
void InsertBulktblmobileteam_BKP_20Dec2021(IEnumerable<tblmobileteam_BKP_20Dec2021> objtblmobileteam_BKP_20Dec2021);
void Updatetblmobileteam_BKP_20Dec2021(tblmobileteam_BKP_20Dec2021 objtblmobileteam_BKP_20Dec2021);
void Deletetblmobileteam_BKP_20Dec2021(tblmobileteam_BKP_20Dec2021 objtblmobileteam_BKP_20Dec2021);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
