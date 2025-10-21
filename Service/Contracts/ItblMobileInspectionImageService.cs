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
public interface ItblMobileInspectionImageService : IDisposable
{
 IEnumerable<tblMobileInspectionImage> GettblMobileInspectionImages();
IQueryable<tblMobileInspectionImage> GettblMobileInspectionImages(Expression<Func<tblMobileInspectionImage, bool>> where);
tblMobileInspectionImage GettblMobileInspectionImageById(int id);
void InserttblMobileInspectionImage(tblMobileInspectionImage objtblMobileInspectionImage);
void InsertBulktblMobileInspectionImage(IEnumerable<tblMobileInspectionImage> objtblMobileInspectionImage);
void UpdatetblMobileInspectionImage(tblMobileInspectionImage objtblMobileInspectionImage);
void DeletetblMobileInspectionImage(tblMobileInspectionImage objtblMobileInspectionImage);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
