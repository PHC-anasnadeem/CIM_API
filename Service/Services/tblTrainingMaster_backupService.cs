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
public class tblTrainingMaster_backupService : ItblTrainingMaster_backupService
{
private readonly ItblTrainingMaster_backupRepository _tblTrainingMaster_backupRepository;
private readonly IUnitofWork _unitOfWork;
public tblTrainingMaster_backupService(ItblTrainingMaster_backupRepository objtblTrainingMaster_backupRepository, IUnitofWork unitOfWork)
{
 _tblTrainingMaster_backupRepository = objtblTrainingMaster_backupRepository;
 _unitOfWork = unitOfWork;
}
#region ItblTrainingMaster_backupService Members
public IEnumerable<tblTrainingMaster_backup> GettblTrainingMaster_backups()
{
 return _tblTrainingMaster_backupRepository.GetAll();
}
public IQueryable<tblTrainingMaster_backup> GettblTrainingMaster_backups(Expression<Func<tblTrainingMaster_backup, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblTrainingMaster_backupRepository.GetMany(where);
}
public tblTrainingMaster_backup GettblTrainingMaster_backupById(int id)
{
 return _tblTrainingMaster_backupRepository.GetById(id);
}
public void InserttblTrainingMaster_backup(tblTrainingMaster_backup objtblTrainingMaster_backup)
{
_tblTrainingMaster_backupRepository.Add(objtblTrainingMaster_backup);
_unitOfWork.Commit();
}
public void InsertBulktblTrainingMaster_backup(IEnumerable<tblTrainingMaster_backup> objtblTrainingMaster_backup)
{
foreach (var item in objtblTrainingMaster_backup)
{
 _tblTrainingMaster_backupRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblTrainingMaster_backup(tblTrainingMaster_backup objtblTrainingMaster_backup)
{
   _tblTrainingMaster_backupRepository.Update(objtblTrainingMaster_backup);
   _unitOfWork.Commit();
 }
public void DeletetblTrainingMaster_backup(tblTrainingMaster_backup objtblTrainingMaster_backup)
{
    _tblTrainingMaster_backupRepository.Delete(objtblTrainingMaster_backup);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblTrainingMaster_backupRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblTrainingMaster_backupRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblTrainingMaster_backupRepository != null)
       {
           _tblTrainingMaster_backupRepository.Dispose();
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
 ~tblTrainingMaster_backupService()
 {
     Dispose();
 }
}
}
