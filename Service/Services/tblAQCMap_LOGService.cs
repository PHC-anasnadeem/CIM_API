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
public class tblAQCMap_LOGService : ItblAQCMap_LOGService
{
private readonly ItblAQCMap_LOGRepository _tblAQCMap_LOGRepository;
private readonly IUnitofWork _unitOfWork;
public tblAQCMap_LOGService(ItblAQCMap_LOGRepository objtblAQCMap_LOGRepository, IUnitofWork unitOfWork)
{
 _tblAQCMap_LOGRepository = objtblAQCMap_LOGRepository;
 _unitOfWork = unitOfWork;
}
#region ItblAQCMap_LOGService Members
public IEnumerable<tblAQCMap_LOG> GettblAQCMap_LOGs()
{
 return _tblAQCMap_LOGRepository.GetAll();
}
public IQueryable<tblAQCMap_LOG> GettblAQCMap_LOGs(Expression<Func<tblAQCMap_LOG, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblAQCMap_LOGRepository.GetMany(where);
}
public tblAQCMap_LOG GettblAQCMap_LOGById(int id)
{
 return _tblAQCMap_LOGRepository.GetById(id);
}
public void InserttblAQCMap_LOG(tblAQCMap_LOG objtblAQCMap_LOG)
{
_tblAQCMap_LOGRepository.Add(objtblAQCMap_LOG);
_unitOfWork.Commit();
}
public void InsertBulktblAQCMap_LOG(IEnumerable<tblAQCMap_LOG> objtblAQCMap_LOG)
{
foreach (var item in objtblAQCMap_LOG)
{
 _tblAQCMap_LOGRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblAQCMap_LOG(tblAQCMap_LOG objtblAQCMap_LOG)
{
   _tblAQCMap_LOGRepository.Update(objtblAQCMap_LOG);
   _unitOfWork.Commit();
 }
public void DeletetblAQCMap_LOG(tblAQCMap_LOG objtblAQCMap_LOG)
{
    _tblAQCMap_LOGRepository.Delete(objtblAQCMap_LOG);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblAQCMap_LOGRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblAQCMap_LOGRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblAQCMap_LOGRepository != null)
       {
           _tblAQCMap_LOGRepository.Dispose();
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
 ~tblAQCMap_LOGService()
 {
     Dispose();
 }
}
}
