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
public class tblCensusCompleteData_TEMP_2589Service : ItblCensusCompleteData_TEMP_2589Service
{
private readonly ItblCensusCompleteData_TEMP_2589Repository _tblCensusCompleteData_TEMP_2589Repository;
private readonly IUnitofWork _unitOfWork;
public tblCensusCompleteData_TEMP_2589Service(ItblCensusCompleteData_TEMP_2589Repository objtblCensusCompleteData_TEMP_2589Repository, IUnitofWork unitOfWork)
{
 _tblCensusCompleteData_TEMP_2589Repository = objtblCensusCompleteData_TEMP_2589Repository;
 _unitOfWork = unitOfWork;
}
#region ItblCensusCompleteData_TEMP_2589Service Members
public IEnumerable<tblCensusCompleteData_TEMP_2589> GettblCensusCompleteData_TEMP_2589s()
{
 return _tblCensusCompleteData_TEMP_2589Repository.GetAll();
}
public IQueryable<tblCensusCompleteData_TEMP_2589> GettblCensusCompleteData_TEMP_2589s(Expression<Func<tblCensusCompleteData_TEMP_2589, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblCensusCompleteData_TEMP_2589Repository.GetMany(where);
}
public tblCensusCompleteData_TEMP_2589 GettblCensusCompleteData_TEMP_2589ById(int id)
{
 return _tblCensusCompleteData_TEMP_2589Repository.GetById(id);
}
public void InserttblCensusCompleteData_TEMP_2589(tblCensusCompleteData_TEMP_2589 objtblCensusCompleteData_TEMP_2589)
{
_tblCensusCompleteData_TEMP_2589Repository.Add(objtblCensusCompleteData_TEMP_2589);
_unitOfWork.Commit();
}
public void InsertBulktblCensusCompleteData_TEMP_2589(IEnumerable<tblCensusCompleteData_TEMP_2589> objtblCensusCompleteData_TEMP_2589)
{
foreach (var item in objtblCensusCompleteData_TEMP_2589)
{
 _tblCensusCompleteData_TEMP_2589Repository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblCensusCompleteData_TEMP_2589(tblCensusCompleteData_TEMP_2589 objtblCensusCompleteData_TEMP_2589)
{
   _tblCensusCompleteData_TEMP_2589Repository.Update(objtblCensusCompleteData_TEMP_2589);
   _unitOfWork.Commit();
 }
public void DeletetblCensusCompleteData_TEMP_2589(tblCensusCompleteData_TEMP_2589 objtblCensusCompleteData_TEMP_2589)
{
    _tblCensusCompleteData_TEMP_2589Repository.Delete(objtblCensusCompleteData_TEMP_2589);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblCensusCompleteData_TEMP_2589Repository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblCensusCompleteData_TEMP_2589Repository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblCensusCompleteData_TEMP_2589Repository != null)
       {
           _tblCensusCompleteData_TEMP_2589Repository.Dispose();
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
 ~tblCensusCompleteData_TEMP_2589Service()
 {
     Dispose();
 }
}
}
