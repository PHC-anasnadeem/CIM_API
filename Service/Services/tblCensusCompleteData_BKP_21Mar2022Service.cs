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
public class tblCensusCompleteData_BKP_21Mar2022Service : ItblCensusCompleteData_BKP_21Mar2022Service
{
private readonly ItblCensusCompleteData_BKP_21Mar2022Repository _tblCensusCompleteData_BKP_21Mar2022Repository;
private readonly IUnitofWork _unitOfWork;
public tblCensusCompleteData_BKP_21Mar2022Service(ItblCensusCompleteData_BKP_21Mar2022Repository objtblCensusCompleteData_BKP_21Mar2022Repository, IUnitofWork unitOfWork)
{
 _tblCensusCompleteData_BKP_21Mar2022Repository = objtblCensusCompleteData_BKP_21Mar2022Repository;
 _unitOfWork = unitOfWork;
}
#region ItblCensusCompleteData_BKP_21Mar2022Service Members
public IEnumerable<tblCensusCompleteData_BKP_21Mar2022> GettblCensusCompleteData_BKP_21Mar2022s()
{
 return _tblCensusCompleteData_BKP_21Mar2022Repository.GetAll();
}
public IQueryable<tblCensusCompleteData_BKP_21Mar2022> GettblCensusCompleteData_BKP_21Mar2022s(Expression<Func<tblCensusCompleteData_BKP_21Mar2022, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblCensusCompleteData_BKP_21Mar2022Repository.GetMany(where);
}
public tblCensusCompleteData_BKP_21Mar2022 GettblCensusCompleteData_BKP_21Mar2022ById(int id)
{
 return _tblCensusCompleteData_BKP_21Mar2022Repository.GetById(id);
}
public void InserttblCensusCompleteData_BKP_21Mar2022(tblCensusCompleteData_BKP_21Mar2022 objtblCensusCompleteData_BKP_21Mar2022)
{
_tblCensusCompleteData_BKP_21Mar2022Repository.Add(objtblCensusCompleteData_BKP_21Mar2022);
_unitOfWork.Commit();
}
public void InsertBulktblCensusCompleteData_BKP_21Mar2022(IEnumerable<tblCensusCompleteData_BKP_21Mar2022> objtblCensusCompleteData_BKP_21Mar2022)
{
foreach (var item in objtblCensusCompleteData_BKP_21Mar2022)
{
 _tblCensusCompleteData_BKP_21Mar2022Repository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblCensusCompleteData_BKP_21Mar2022(tblCensusCompleteData_BKP_21Mar2022 objtblCensusCompleteData_BKP_21Mar2022)
{
   _tblCensusCompleteData_BKP_21Mar2022Repository.Update(objtblCensusCompleteData_BKP_21Mar2022);
   _unitOfWork.Commit();
 }
public void DeletetblCensusCompleteData_BKP_21Mar2022(tblCensusCompleteData_BKP_21Mar2022 objtblCensusCompleteData_BKP_21Mar2022)
{
    _tblCensusCompleteData_BKP_21Mar2022Repository.Delete(objtblCensusCompleteData_BKP_21Mar2022);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblCensusCompleteData_BKP_21Mar2022Repository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblCensusCompleteData_BKP_21Mar2022Repository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblCensusCompleteData_BKP_21Mar2022Repository != null)
       {
           _tblCensusCompleteData_BKP_21Mar2022Repository.Dispose();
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
 ~tblCensusCompleteData_BKP_21Mar2022Service()
 {
     Dispose();
 }
}
}
