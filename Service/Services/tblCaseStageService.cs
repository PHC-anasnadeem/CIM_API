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
public class tblCaseStageService : ItblCaseStageService
{
private readonly ItblCaseStageRepository _tblCaseStageRepository;
private readonly IUnitofWork _unitOfWork;
public tblCaseStageService(ItblCaseStageRepository objtblCaseStageRepository, IUnitofWork unitOfWork)
{
 _tblCaseStageRepository = objtblCaseStageRepository;
 _unitOfWork = unitOfWork;
}
#region ItblCaseStageService Members
public IEnumerable<tblCaseStage> GettblCaseStages()
{
 return _tblCaseStageRepository.GetAll();
}
public IQueryable<tblCaseStage> GettblCaseStages(Expression<Func<tblCaseStage, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblCaseStageRepository.GetMany(where);
}
public tblCaseStage GettblCaseStageById(int id)
{
 return _tblCaseStageRepository.GetById(id);
}
public void InserttblCaseStage(tblCaseStage objtblCaseStage)
{
_tblCaseStageRepository.Add(objtblCaseStage);
_unitOfWork.Commit();
}
public void InsertBulktblCaseStage(IEnumerable<tblCaseStage> objtblCaseStage)
{
foreach (var item in objtblCaseStage)
{
 _tblCaseStageRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblCaseStage(tblCaseStage objtblCaseStage)
{
   _tblCaseStageRepository.Update(objtblCaseStage);
   _unitOfWork.Commit();
 }
public void DeletetblCaseStage(tblCaseStage objtblCaseStage)
{
    _tblCaseStageRepository.Delete(objtblCaseStage);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblCaseStageRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblCaseStageRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblCaseStageRepository != null)
       {
           _tblCaseStageRepository.Dispose();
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
 ~tblCaseStageService()
 {
     Dispose();
 }
}
}
