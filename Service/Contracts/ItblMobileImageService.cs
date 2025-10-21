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
public interface ItblMobileImageService : IDisposable
{
 IEnumerable<tblMobileImage> GettblMobileImages();
IQueryable<tblMobileImage> GettblMobileImages(Expression<Func<tblMobileImage, bool>> where);
tblMobileImage GettblMobileImageById(int id);
void InserttblMobileImage(tblMobileImage objtblMobileImage);
void InsertBulktblMobileImage(IEnumerable<tblMobileImage> objtblMobileImage);
void UpdatetblMobileImage(tblMobileImage objtblMobileImage);
void DeletetblMobileImage(tblMobileImage objtblMobileImage);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
