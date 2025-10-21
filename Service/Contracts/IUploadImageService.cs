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
public interface IUploadImageService : IDisposable
{
 IEnumerable<UploadImage> GetUploadImages();
IQueryable<UploadImage> GetUploadImages(Expression<Func<UploadImage, bool>> where);
UploadImage GetUploadImageById(int id);
void InsertUploadImage(UploadImage objUploadImage);
void InsertBulkUploadImage(IEnumerable<UploadImage> objUploadImage);
void UpdateUploadImage(UploadImage objUploadImage);
void DeleteUploadImage(UploadImage objUploadImage);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
