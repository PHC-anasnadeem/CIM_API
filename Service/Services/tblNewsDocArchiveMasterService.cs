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
public class tblNewsDocArchiveMasterService : ItblNewsDocArchiveMasterService
{
private readonly ItblNewsDocArchiveMasterRepository _tblNewsDocArchiveMasterRepository;
private readonly IUnitofWork _unitOfWork;
public tblNewsDocArchiveMasterService(ItblNewsDocArchiveMasterRepository objtblNewsDocArchiveMasterRepository, IUnitofWork unitOfWork)
{
 _tblNewsDocArchiveMasterRepository = objtblNewsDocArchiveMasterRepository;
 _unitOfWork = unitOfWork;
}
#region ItblNewsDocArchiveMasterService Members
public IEnumerable<tblNewsDocArchiveMaster> GettblNewsDocArchiveMasters()
{
 return _tblNewsDocArchiveMasterRepository.GetAll();
}
public IQueryable<tblNewsDocArchiveMaster> GettblNewsDocArchiveMasters(Expression<Func<tblNewsDocArchiveMaster, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblNewsDocArchiveMasterRepository.GetMany(where);
}
public tblNewsDocArchiveMaster GettblNewsDocArchiveMasterById(int id)
{
 return _tblNewsDocArchiveMasterRepository.GetById(id);
}
public void InserttblNewsDocArchiveMaster(tblNewsDocArchiveMaster objtblNewsDocArchiveMaster)
{
_tblNewsDocArchiveMasterRepository.Add(objtblNewsDocArchiveMaster);
_unitOfWork.Commit();
}
public void InsertBulktblNewsDocArchiveMaster(IEnumerable<tblNewsDocArchiveMaster> objtblNewsDocArchiveMaster)
{
foreach (var item in objtblNewsDocArchiveMaster)
{
 _tblNewsDocArchiveMasterRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblNewsDocArchiveMaster(tblNewsDocArchiveMaster objtblNewsDocArchiveMaster)
{
   _tblNewsDocArchiveMasterRepository.Update(objtblNewsDocArchiveMaster);
   _unitOfWork.Commit();
 }
public void DeletetblNewsDocArchiveMaster(tblNewsDocArchiveMaster objtblNewsDocArchiveMaster)
{
    _tblNewsDocArchiveMasterRepository.Delete(objtblNewsDocArchiveMaster);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblNewsDocArchiveMasterRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblNewsDocArchiveMasterRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblNewsDocArchiveMasterRepository != null)
       {
           _tblNewsDocArchiveMasterRepository.Dispose();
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
 ~tblNewsDocArchiveMasterService()
 {
     Dispose();
 }
}
}
