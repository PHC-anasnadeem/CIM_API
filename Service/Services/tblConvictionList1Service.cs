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
public class tblConvictionList1Service : ItblConvictionList1Service
{
private readonly ItblConvictionList1Repository _tblConvictionList1Repository;
private readonly IUnitofWork _unitOfWork;
public tblConvictionList1Service(ItblConvictionList1Repository objtblConvictionList1Repository, IUnitofWork unitOfWork)
{
 _tblConvictionList1Repository = objtblConvictionList1Repository;
 _unitOfWork = unitOfWork;
}
#region ItblConvictionList1Service Members
public IEnumerable<tblConvictionList1> GettblConvictionList1s()
{
 return _tblConvictionList1Repository.GetAll();
}
public IQueryable<tblConvictionList1> GettblConvictionList1s(Expression<Func<tblConvictionList1, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblConvictionList1Repository.GetMany(where);
}
public tblConvictionList1 GettblConvictionList1ById(int id)
{
 return _tblConvictionList1Repository.GetById(id);
}
public void InserttblConvictionList1(tblConvictionList1 objtblConvictionList1)
{
_tblConvictionList1Repository.Add(objtblConvictionList1);
_unitOfWork.Commit();
}
public void InsertBulktblConvictionList1(IEnumerable<tblConvictionList1> objtblConvictionList1)
{
foreach (var item in objtblConvictionList1)
{
 _tblConvictionList1Repository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblConvictionList1(tblConvictionList1 objtblConvictionList1)
{
   _tblConvictionList1Repository.Update(objtblConvictionList1);
   _unitOfWork.Commit();
 }
public void DeletetblConvictionList1(tblConvictionList1 objtblConvictionList1)
{
    _tblConvictionList1Repository.Delete(objtblConvictionList1);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblConvictionList1Repository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblConvictionList1Repository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblConvictionList1Repository != null)
       {
           _tblConvictionList1Repository.Dispose();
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
 ~tblConvictionList1Service()
 {
     Dispose();
 }
}
}
