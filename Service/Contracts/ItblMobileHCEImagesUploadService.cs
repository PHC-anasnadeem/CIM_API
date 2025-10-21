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
public interface ItblMobileHCEImagesUploadService : IDisposable
{
 IEnumerable<tblMobileHCEImagesUpload> GettblMobileHCEImagesUploads();
IQueryable<tblMobileHCEImagesUpload> GettblMobileHCEImagesUploads(Expression<Func<tblMobileHCEImagesUpload, bool>> where);
tblMobileHCEImagesUpload GettblMobileHCEImagesUploadById(int id);
void InserttblMobileHCEImagesUpload(tblMobileHCEImagesUpload objtblMobileHCEImagesUpload);
void InsertBulktblMobileHCEImagesUpload(IEnumerable<tblMobileHCEImagesUpload> objtblMobileHCEImagesUpload);
void UpdatetblMobileHCEImagesUpload(tblMobileHCEImagesUpload objtblMobileHCEImagesUpload);
void DeletetblMobileHCEImagesUpload(tblMobileHCEImagesUpload objtblMobileHCEImagesUpload);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
