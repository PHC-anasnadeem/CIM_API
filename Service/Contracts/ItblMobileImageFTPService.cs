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
public interface ItblMobileImageFTPService : IDisposable
{
 IEnumerable<tblMobileImageFTP> GettblMobileImageFTPs();
IQueryable<tblMobileImageFTP> GettblMobileImageFTPs(Expression<Func<tblMobileImageFTP, bool>> where);
tblMobileImageFTP GettblMobileImageFTPById(int id);
void InserttblMobileImageFTP(tblMobileImageFTP objtblMobileImageFTP);
void InsertBulktblMobileImageFTP(IEnumerable<tblMobileImageFTP> objtblMobileImageFTP);
void UpdatetblMobileImageFTP(tblMobileImageFTP objtblMobileImageFTP);
void DeletetblMobileImageFTP(tblMobileImageFTP objtblMobileImageFTP);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
