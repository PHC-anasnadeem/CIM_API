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
public class tblBOCDecisionFinalActionService : ItblBOCDecisionFinalActionService
{
private readonly ItblBOCDecisionFinalActionRepository _tblBOCDecisionFinalActionRepository;
private readonly IUnitofWork _unitOfWork;
public tblBOCDecisionFinalActionService(ItblBOCDecisionFinalActionRepository objtblBOCDecisionFinalActionRepository, IUnitofWork unitOfWork)
{
 _tblBOCDecisionFinalActionRepository = objtblBOCDecisionFinalActionRepository;
 _unitOfWork = unitOfWork;
}
#region ItblBOCDecisionFinalActionService Members
public IEnumerable<tblBOCDecisionFinalAction> GettblBOCDecisionFinalActions()
{
 return _tblBOCDecisionFinalActionRepository.GetAll();
}
public IQueryable<tblBOCDecisionFinalAction> GettblBOCDecisionFinalActions(Expression<Func<tblBOCDecisionFinalAction, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblBOCDecisionFinalActionRepository.GetMany(where);
}
public tblBOCDecisionFinalAction GettblBOCDecisionFinalActionById(int id)
{
 return _tblBOCDecisionFinalActionRepository.GetById(id);
}
public void InserttblBOCDecisionFinalAction(tblBOCDecisionFinalAction objtblBOCDecisionFinalAction)
{
_tblBOCDecisionFinalActionRepository.Add(objtblBOCDecisionFinalAction);
_unitOfWork.Commit();
}
public void InsertBulktblBOCDecisionFinalAction(IEnumerable<tblBOCDecisionFinalAction> objtblBOCDecisionFinalAction)
{
foreach (var item in objtblBOCDecisionFinalAction)
{
 _tblBOCDecisionFinalActionRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblBOCDecisionFinalAction(tblBOCDecisionFinalAction objtblBOCDecisionFinalAction)
{
   _tblBOCDecisionFinalActionRepository.Update(objtblBOCDecisionFinalAction);
   _unitOfWork.Commit();
 }
public void DeletetblBOCDecisionFinalAction(tblBOCDecisionFinalAction objtblBOCDecisionFinalAction)
{
    _tblBOCDecisionFinalActionRepository.Delete(objtblBOCDecisionFinalAction);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblBOCDecisionFinalActionRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblBOCDecisionFinalActionRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblBOCDecisionFinalActionRepository != null)
       {
           _tblBOCDecisionFinalActionRepository.Dispose();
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
 ~tblBOCDecisionFinalActionService()
 {
     Dispose();
 }
}
}
