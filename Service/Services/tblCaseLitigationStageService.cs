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
public class tblCaseLitigationStageService : ItblCaseLitigationStageService
{
private readonly ItblCaseLitigationStageRepository _tblCaseLitigationStageRepository;
private readonly IUnitofWork _unitOfWork;
public tblCaseLitigationStageService(ItblCaseLitigationStageRepository objtblCaseLitigationStageRepository, IUnitofWork unitOfWork)
{
 _tblCaseLitigationStageRepository = objtblCaseLitigationStageRepository;
 _unitOfWork = unitOfWork;
}
#region ItblCaseLitigationStageService Members
public IEnumerable<tblCaseLitigationStage> GettblCaseLitigationStages()
{
 return _tblCaseLitigationStageRepository.GetAll();
}
public IQueryable<tblCaseLitigationStage> GettblCaseLitigationStages(Expression<Func<tblCaseLitigationStage, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblCaseLitigationStageRepository.GetMany(where);
}
public tblCaseLitigationStage GettblCaseLitigationStageById(int id)
{
 return _tblCaseLitigationStageRepository.GetById(id);
}
public void InserttblCaseLitigationStage(tblCaseLitigationStage objtblCaseLitigationStage)
{
_tblCaseLitigationStageRepository.Add(objtblCaseLitigationStage);
_unitOfWork.Commit();
}
public void InsertBulktblCaseLitigationStage(IEnumerable<tblCaseLitigationStage> objtblCaseLitigationStage)
{
foreach (var item in objtblCaseLitigationStage)
{
 _tblCaseLitigationStageRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblCaseLitigationStage(tblCaseLitigationStage objtblCaseLitigationStage)
{
   _tblCaseLitigationStageRepository.Update(objtblCaseLitigationStage);
   _unitOfWork.Commit();
 }
public void DeletetblCaseLitigationStage(tblCaseLitigationStage objtblCaseLitigationStage)
{
    _tblCaseLitigationStageRepository.Delete(objtblCaseLitigationStage);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblCaseLitigationStageRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblCaseLitigationStageRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblCaseLitigationStageRepository != null)
       {
           _tblCaseLitigationStageRepository.Dispose();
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
 ~tblCaseLitigationStageService()
 {
     Dispose();
 }
}
}
