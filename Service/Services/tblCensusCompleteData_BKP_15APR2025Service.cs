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
public class tblCensusCompleteData_BKP_15APR2025Service : ItblCensusCompleteData_BKP_15APR2025Service
{
private readonly ItblCensusCompleteData_BKP_15APR2025Repository _tblCensusCompleteData_BKP_15APR2025Repository;
private readonly IUnitofWork _unitOfWork;
public tblCensusCompleteData_BKP_15APR2025Service(ItblCensusCompleteData_BKP_15APR2025Repository objtblCensusCompleteData_BKP_15APR2025Repository, IUnitofWork unitOfWork)
{
 _tblCensusCompleteData_BKP_15APR2025Repository = objtblCensusCompleteData_BKP_15APR2025Repository;
 _unitOfWork = unitOfWork;
}
#region ItblCensusCompleteData_BKP_15APR2025Service Members
public IEnumerable<tblCensusCompleteData_BKP_15APR2025> GettblCensusCompleteData_BKP_15APR2025s()
{
 return _tblCensusCompleteData_BKP_15APR2025Repository.GetAll();
}
public IQueryable<tblCensusCompleteData_BKP_15APR2025> GettblCensusCompleteData_BKP_15APR2025s(Expression<Func<tblCensusCompleteData_BKP_15APR2025, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblCensusCompleteData_BKP_15APR2025Repository.GetMany(where);
}
public tblCensusCompleteData_BKP_15APR2025 GettblCensusCompleteData_BKP_15APR2025ById(int id)
{
 return _tblCensusCompleteData_BKP_15APR2025Repository.GetById(id);
}
public void InserttblCensusCompleteData_BKP_15APR2025(tblCensusCompleteData_BKP_15APR2025 objtblCensusCompleteData_BKP_15APR2025)
{
_tblCensusCompleteData_BKP_15APR2025Repository.Add(objtblCensusCompleteData_BKP_15APR2025);
_unitOfWork.Commit();
}
public void InsertBulktblCensusCompleteData_BKP_15APR2025(IEnumerable<tblCensusCompleteData_BKP_15APR2025> objtblCensusCompleteData_BKP_15APR2025)
{
foreach (var item in objtblCensusCompleteData_BKP_15APR2025)
{
 _tblCensusCompleteData_BKP_15APR2025Repository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblCensusCompleteData_BKP_15APR2025(tblCensusCompleteData_BKP_15APR2025 objtblCensusCompleteData_BKP_15APR2025)
{
   _tblCensusCompleteData_BKP_15APR2025Repository.Update(objtblCensusCompleteData_BKP_15APR2025);
   _unitOfWork.Commit();
 }
public void DeletetblCensusCompleteData_BKP_15APR2025(tblCensusCompleteData_BKP_15APR2025 objtblCensusCompleteData_BKP_15APR2025)
{
    _tblCensusCompleteData_BKP_15APR2025Repository.Delete(objtblCensusCompleteData_BKP_15APR2025);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblCensusCompleteData_BKP_15APR2025Repository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblCensusCompleteData_BKP_15APR2025Repository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblCensusCompleteData_BKP_15APR2025Repository != null)
       {
           _tblCensusCompleteData_BKP_15APR2025Repository.Dispose();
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
 ~tblCensusCompleteData_BKP_15APR2025Service()
 {
     Dispose();
 }
}
}
