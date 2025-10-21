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
public class tblOrg_Type_backupService : ItblOrg_Type_backupService
{
private readonly ItblOrg_Type_backupRepository _tblOrg_Type_backupRepository;
private readonly IUnitofWork _unitOfWork;
public tblOrg_Type_backupService(ItblOrg_Type_backupRepository objtblOrg_Type_backupRepository, IUnitofWork unitOfWork)
{
 _tblOrg_Type_backupRepository = objtblOrg_Type_backupRepository;
 _unitOfWork = unitOfWork;
}
#region ItblOrg_Type_backupService Members
public IEnumerable<tblOrg_Type_backup> GettblOrg_Type_backups()
{
 return _tblOrg_Type_backupRepository.GetAll();
}
public IQueryable<tblOrg_Type_backup> GettblOrg_Type_backups(Expression<Func<tblOrg_Type_backup, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblOrg_Type_backupRepository.GetMany(where);
}
public tblOrg_Type_backup GettblOrg_Type_backupById(int id)
{
 return _tblOrg_Type_backupRepository.GetById(id);
}
public void InserttblOrg_Type_backup(tblOrg_Type_backup objtblOrg_Type_backup)
{
_tblOrg_Type_backupRepository.Add(objtblOrg_Type_backup);
_unitOfWork.Commit();
}
public void InsertBulktblOrg_Type_backup(IEnumerable<tblOrg_Type_backup> objtblOrg_Type_backup)
{
foreach (var item in objtblOrg_Type_backup)
{
 _tblOrg_Type_backupRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblOrg_Type_backup(tblOrg_Type_backup objtblOrg_Type_backup)
{
   _tblOrg_Type_backupRepository.Update(objtblOrg_Type_backup);
   _unitOfWork.Commit();
 }
public void DeletetblOrg_Type_backup(tblOrg_Type_backup objtblOrg_Type_backup)
{
    _tblOrg_Type_backupRepository.Delete(objtblOrg_Type_backup);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblOrg_Type_backupRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblOrg_Type_backupRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblOrg_Type_backupRepository != null)
       {
           _tblOrg_Type_backupRepository.Dispose();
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
 ~tblOrg_Type_backupService()
 {
     Dispose();
 }
}
}
