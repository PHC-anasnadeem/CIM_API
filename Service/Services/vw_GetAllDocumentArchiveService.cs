using System.Collections.Generic;
using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
using Microsoft.Data.SqlClient;
using System.Collections;
using Service.Contracts;
using System.Data;
using System.Linq.Expressions;
using System.Linq;
using System;
namespace Service.Services
{
public class vw_GetAllDocumentArchiveService : Ivw_GetAllDocumentArchiveService
{
private readonly Ivw_GetAllDocumentArchiveRepository _vw_GetAllDocumentArchiveRepository;
private readonly IUnitofWork _unitOfWork;
public vw_GetAllDocumentArchiveService(Ivw_GetAllDocumentArchiveRepository objvw_GetAllDocumentArchiveRepository, IUnitofWork unitOfWork)
{
 _vw_GetAllDocumentArchiveRepository = objvw_GetAllDocumentArchiveRepository;
 _unitOfWork = unitOfWork;
}
#region Ivw_GetAllDocumentArchiveService Members
public IEnumerable<vw_GetAllDocumentArchive> Getvw_GetAllDocumentArchives()
{
 return _vw_GetAllDocumentArchiveRepository.GetAll();
}
public IQueryable<vw_GetAllDocumentArchive> Getvw_GetAllDocumentArchives(Expression<Func<vw_GetAllDocumentArchive, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _vw_GetAllDocumentArchiveRepository.GetMany(where);
}
public vw_GetAllDocumentArchive Getvw_GetAllDocumentArchiveById(int id)
{
 return _vw_GetAllDocumentArchiveRepository.GetById(id);
}
public void Insertvw_GetAllDocumentArchive(vw_GetAllDocumentArchive objvw_GetAllDocumentArchive)
{
_vw_GetAllDocumentArchiveRepository.Add(objvw_GetAllDocumentArchive);
_unitOfWork.Commit();
}
public void InsertBulkvw_GetAllDocumentArchive(IEnumerable<vw_GetAllDocumentArchive> objvw_GetAllDocumentArchive)
{
foreach (var item in objvw_GetAllDocumentArchive)
{
 _vw_GetAllDocumentArchiveRepository.Add(item);
}
_unitOfWork.Commit();
}
public void Updatevw_GetAllDocumentArchive(vw_GetAllDocumentArchive objvw_GetAllDocumentArchive)
{
   _vw_GetAllDocumentArchiveRepository.Update(objvw_GetAllDocumentArchive);
   _unitOfWork.Commit();
 }
public void Deletevw_GetAllDocumentArchive(vw_GetAllDocumentArchive objvw_GetAllDocumentArchive)
{
    _vw_GetAllDocumentArchiveRepository.Delete(objvw_GetAllDocumentArchive);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _vw_GetAllDocumentArchiveRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _vw_GetAllDocumentArchiveRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_vw_GetAllDocumentArchiveRepository != null)
       {
           _vw_GetAllDocumentArchiveRepository.Dispose();
       }
       if (_unitOfWork != null)
       {
           _unitOfWork.Dispose();
       }
   }
 }
 public void Dispose()
 {
     Dispose(true);
    GC.SuppressFinalize(this);
}
 ~vw_GetAllDocumentArchiveService()
 {
     Dispose();
 }
}
}
