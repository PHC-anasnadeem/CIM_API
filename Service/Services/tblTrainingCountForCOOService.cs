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
public class tblTrainingCountForCOOService : ItblTrainingCountForCOOService
{
private readonly ItblTrainingCountForCOORepository _tblTrainingCountForCOORepository;
private readonly IUnitofWork _unitOfWork;
public tblTrainingCountForCOOService(ItblTrainingCountForCOORepository objtblTrainingCountForCOORepository, IUnitofWork unitOfWork)
{
 _tblTrainingCountForCOORepository = objtblTrainingCountForCOORepository;
 _unitOfWork = unitOfWork;
}
#region ItblTrainingCountForCOOService Members
public IEnumerable<tblTrainingCountForCOO> GettblTrainingCountForCOOs()
{
 return _tblTrainingCountForCOORepository.GetAll();
}
public IQueryable<tblTrainingCountForCOO> GettblTrainingCountForCOOs(Expression<Func<tblTrainingCountForCOO, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblTrainingCountForCOORepository.GetMany(where);
}
public tblTrainingCountForCOO GettblTrainingCountForCOOById(int id)
{
 return _tblTrainingCountForCOORepository.GetById(id);
}
public void InserttblTrainingCountForCOO(tblTrainingCountForCOO objtblTrainingCountForCOO)
{
_tblTrainingCountForCOORepository.Add(objtblTrainingCountForCOO);
_unitOfWork.Commit();
}
public void InsertBulktblTrainingCountForCOO(IEnumerable<tblTrainingCountForCOO> objtblTrainingCountForCOO)
{
foreach (var item in objtblTrainingCountForCOO)
{
 _tblTrainingCountForCOORepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblTrainingCountForCOO(tblTrainingCountForCOO objtblTrainingCountForCOO)
{
   _tblTrainingCountForCOORepository.Update(objtblTrainingCountForCOO);
   _unitOfWork.Commit();
 }
public void DeletetblTrainingCountForCOO(tblTrainingCountForCOO objtblTrainingCountForCOO)
{
    _tblTrainingCountForCOORepository.Delete(objtblTrainingCountForCOO);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblTrainingCountForCOORepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblTrainingCountForCOORepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblTrainingCountForCOORepository != null)
       {
           _tblTrainingCountForCOORepository.Dispose();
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
 ~tblTrainingCountForCOOService()
 {
     Dispose();
 }
}
}
