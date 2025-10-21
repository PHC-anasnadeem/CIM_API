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
public class tblCensusData_2024Service : ItblCensusData_2024Service
{
private readonly ItblCensusData_2024Repository _tblCensusData_2024Repository;
private readonly IUnitofWork _unitOfWork;
public tblCensusData_2024Service(ItblCensusData_2024Repository objtblCensusData_2024Repository, IUnitofWork unitOfWork)
{
 _tblCensusData_2024Repository = objtblCensusData_2024Repository;
 _unitOfWork = unitOfWork;
}
#region ItblCensusData_2024Service Members
public IEnumerable<tblCensusData_2024> GettblCensusData_2024s()
{
 return _tblCensusData_2024Repository.GetAll();
}
public IQueryable<tblCensusData_2024> GettblCensusData_2024s(Expression<Func<tblCensusData_2024, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblCensusData_2024Repository.GetMany(where);
}
public tblCensusData_2024 GettblCensusData_2024ById(int id)
{
 return _tblCensusData_2024Repository.GetById(id);
}
public void InserttblCensusData_2024(tblCensusData_2024 objtblCensusData_2024)
{
_tblCensusData_2024Repository.Add(objtblCensusData_2024);
_unitOfWork.Commit();
}
public void InsertBulktblCensusData_2024(IEnumerable<tblCensusData_2024> objtblCensusData_2024)
{
foreach (var item in objtblCensusData_2024)
{
 _tblCensusData_2024Repository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblCensusData_2024(tblCensusData_2024 objtblCensusData_2024)
{
   _tblCensusData_2024Repository.Update(objtblCensusData_2024);
   _unitOfWork.Commit();
 }
public void DeletetblCensusData_2024(tblCensusData_2024 objtblCensusData_2024)
{
    _tblCensusData_2024Repository.Delete(objtblCensusData_2024);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblCensusData_2024Repository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblCensusData_2024Repository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblCensusData_2024Repository != null)
       {
           _tblCensusData_2024Repository.Dispose();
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
 ~tblCensusData_2024Service()
 {
     Dispose();
 }
}
}
