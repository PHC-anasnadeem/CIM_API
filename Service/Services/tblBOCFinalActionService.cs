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
public class tblBOCFinalActionService : ItblBOCFinalActionService
{
private readonly ItblBOCFinalActionRepository _tblBOCFinalActionRepository;
private readonly IUnitofWork _unitOfWork;
public tblBOCFinalActionService(ItblBOCFinalActionRepository objtblBOCFinalActionRepository, IUnitofWork unitOfWork)
{
 _tblBOCFinalActionRepository = objtblBOCFinalActionRepository;
 _unitOfWork = unitOfWork;
}
#region ItblBOCFinalActionService Members
public IEnumerable<tblBOCFinalAction> GettblBOCFinalActions()
{
 return _tblBOCFinalActionRepository.GetAll();
}
public IQueryable<tblBOCFinalAction> GettblBOCFinalActions(Expression<Func<tblBOCFinalAction, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblBOCFinalActionRepository.GetMany(where);
}
public tblBOCFinalAction GettblBOCFinalActionById(int id)
{
 return _tblBOCFinalActionRepository.GetById(id);
}
public void InserttblBOCFinalAction(tblBOCFinalAction objtblBOCFinalAction)
{
_tblBOCFinalActionRepository.Add(objtblBOCFinalAction);
_unitOfWork.Commit();
}
public void InsertBulktblBOCFinalAction(IEnumerable<tblBOCFinalAction> objtblBOCFinalAction)
{
foreach (var item in objtblBOCFinalAction)
{
 _tblBOCFinalActionRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblBOCFinalAction(tblBOCFinalAction objtblBOCFinalAction)
{
   _tblBOCFinalActionRepository.Update(objtblBOCFinalAction);
   _unitOfWork.Commit();
 }
public void DeletetblBOCFinalAction(tblBOCFinalAction objtblBOCFinalAction)
{
    _tblBOCFinalActionRepository.Delete(objtblBOCFinalAction);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblBOCFinalActionRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblBOCFinalActionRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblBOCFinalActionRepository != null)
       {
           _tblBOCFinalActionRepository.Dispose();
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
 ~tblBOCFinalActionService()
 {
     Dispose();
 }
}
}
