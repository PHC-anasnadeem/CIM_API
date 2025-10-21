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
public class tblcomplaints_17june19Service : Itblcomplaints_17june19Service
{
private readonly Itblcomplaints_17june19Repository _tblcomplaints_17june19Repository;
private readonly IUnitofWork _unitOfWork;
public tblcomplaints_17june19Service(Itblcomplaints_17june19Repository objtblcomplaints_17june19Repository, IUnitofWork unitOfWork)
{
 _tblcomplaints_17june19Repository = objtblcomplaints_17june19Repository;
 _unitOfWork = unitOfWork;
}
#region Itblcomplaints_17june19Service Members
public IEnumerable<tblcomplaints_17june19> Gettblcomplaints_17june19s()
{
 return _tblcomplaints_17june19Repository.GetAll();
}
public IQueryable<tblcomplaints_17june19> Gettblcomplaints_17june19s(Expression<Func<tblcomplaints_17june19, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblcomplaints_17june19Repository.GetMany(where);
}
public tblcomplaints_17june19 Gettblcomplaints_17june19ById(int id)
{
 return _tblcomplaints_17june19Repository.GetById(id);
}
public void Inserttblcomplaints_17june19(tblcomplaints_17june19 objtblcomplaints_17june19)
{
_tblcomplaints_17june19Repository.Add(objtblcomplaints_17june19);
_unitOfWork.Commit();
}
public void InsertBulktblcomplaints_17june19(IEnumerable<tblcomplaints_17june19> objtblcomplaints_17june19)
{
foreach (var item in objtblcomplaints_17june19)
{
 _tblcomplaints_17june19Repository.Add(item);
}
_unitOfWork.Commit();
}
public void Updatetblcomplaints_17june19(tblcomplaints_17june19 objtblcomplaints_17june19)
{
   _tblcomplaints_17june19Repository.Update(objtblcomplaints_17june19);
   _unitOfWork.Commit();
 }
public void Deletetblcomplaints_17june19(tblcomplaints_17june19 objtblcomplaints_17june19)
{
    _tblcomplaints_17june19Repository.Delete(objtblcomplaints_17june19);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblcomplaints_17june19Repository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblcomplaints_17june19Repository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblcomplaints_17june19Repository != null)
       {
           _tblcomplaints_17june19Repository.Dispose();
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
 ~tblcomplaints_17june19Service()
 {
     Dispose();
 }
}
}
