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
public interface ItblNewsEvents_ImagesService : IDisposable
{
 IEnumerable<tblNewsEvents_Images> GettblNewsEvents_Imagess();
IQueryable<tblNewsEvents_Images> GettblNewsEvents_Imagess(Expression<Func<tblNewsEvents_Images, bool>> where);
tblNewsEvents_Images GettblNewsEvents_ImagesById(int id);
void InserttblNewsEvents_Images(tblNewsEvents_Images objtblNewsEvents_Images);
void InsertBulktblNewsEvents_Images(IEnumerable<tblNewsEvents_Images> objtblNewsEvents_Images);
void UpdatetblNewsEvents_Images(tblNewsEvents_Images objtblNewsEvents_Images);
void DeletetblNewsEvents_Images(tblNewsEvents_Images objtblNewsEvents_Images);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
