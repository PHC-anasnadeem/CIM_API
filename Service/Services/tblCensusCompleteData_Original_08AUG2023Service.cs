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
public class tblCensusCompleteData_Original_08AUG2023Service : ItblCensusCompleteData_Original_08AUG2023Service
{
private readonly ItblCensusCompleteData_Original_08AUG2023Repository _tblCensusCompleteData_Original_08AUG2023Repository;
private readonly IUnitofWork _unitOfWork;
public tblCensusCompleteData_Original_08AUG2023Service(ItblCensusCompleteData_Original_08AUG2023Repository objtblCensusCompleteData_Original_08AUG2023Repository, IUnitofWork unitOfWork)
{
 _tblCensusCompleteData_Original_08AUG2023Repository = objtblCensusCompleteData_Original_08AUG2023Repository;
 _unitOfWork = unitOfWork;
}
#region ItblCensusCompleteData_Original_08AUG2023Service Members
public IEnumerable<tblCensusCompleteData_Original_08AUG2023> GettblCensusCompleteData_Original_08AUG2023s()
{
 return _tblCensusCompleteData_Original_08AUG2023Repository.GetAll();
}
public IQueryable<tblCensusCompleteData_Original_08AUG2023> GettblCensusCompleteData_Original_08AUG2023s(Expression<Func<tblCensusCompleteData_Original_08AUG2023, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblCensusCompleteData_Original_08AUG2023Repository.GetMany(where);
}
public tblCensusCompleteData_Original_08AUG2023 GettblCensusCompleteData_Original_08AUG2023ById(int id)
{
 return _tblCensusCompleteData_Original_08AUG2023Repository.GetById(id);
}
public void InserttblCensusCompleteData_Original_08AUG2023(tblCensusCompleteData_Original_08AUG2023 objtblCensusCompleteData_Original_08AUG2023)
{
_tblCensusCompleteData_Original_08AUG2023Repository.Add(objtblCensusCompleteData_Original_08AUG2023);
_unitOfWork.Commit();
}
public void InsertBulktblCensusCompleteData_Original_08AUG2023(IEnumerable<tblCensusCompleteData_Original_08AUG2023> objtblCensusCompleteData_Original_08AUG2023)
{
foreach (var item in objtblCensusCompleteData_Original_08AUG2023)
{
 _tblCensusCompleteData_Original_08AUG2023Repository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblCensusCompleteData_Original_08AUG2023(tblCensusCompleteData_Original_08AUG2023 objtblCensusCompleteData_Original_08AUG2023)
{
   _tblCensusCompleteData_Original_08AUG2023Repository.Update(objtblCensusCompleteData_Original_08AUG2023);
   _unitOfWork.Commit();
 }
public void DeletetblCensusCompleteData_Original_08AUG2023(tblCensusCompleteData_Original_08AUG2023 objtblCensusCompleteData_Original_08AUG2023)
{
    _tblCensusCompleteData_Original_08AUG2023Repository.Delete(objtblCensusCompleteData_Original_08AUG2023);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblCensusCompleteData_Original_08AUG2023Repository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblCensusCompleteData_Original_08AUG2023Repository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblCensusCompleteData_Original_08AUG2023Repository != null)
       {
           _tblCensusCompleteData_Original_08AUG2023Repository.Dispose();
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
 ~tblCensusCompleteData_Original_08AUG2023Service()
 {
     Dispose();
 }
}
}
