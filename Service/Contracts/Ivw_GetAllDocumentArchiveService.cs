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
public interface Ivw_GetAllDocumentArchiveService : IDisposable
{
 IEnumerable<vw_GetAllDocumentArchive> Getvw_GetAllDocumentArchives();
IQueryable<vw_GetAllDocumentArchive> Getvw_GetAllDocumentArchives(Expression<Func<vw_GetAllDocumentArchive, bool>> where);
vw_GetAllDocumentArchive Getvw_GetAllDocumentArchiveById(int id);
void Insertvw_GetAllDocumentArchive(vw_GetAllDocumentArchive objvw_GetAllDocumentArchive);
void InsertBulkvw_GetAllDocumentArchive(IEnumerable<vw_GetAllDocumentArchive> objvw_GetAllDocumentArchive);
void Updatevw_GetAllDocumentArchive(vw_GetAllDocumentArchive objvw_GetAllDocumentArchive);
void Deletevw_GetAllDocumentArchive(vw_GetAllDocumentArchive objvw_GetAllDocumentArchive);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
