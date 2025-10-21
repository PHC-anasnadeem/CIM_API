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
public class tblHCSP_Database_Transaction_19March2021Service : ItblHCSP_Database_Transaction_19March2021Service
{
private readonly ItblHCSP_Database_Transaction_19March2021Repository _tblHCSP_Database_Transaction_19March2021Repository;
private readonly IUnitofWork _unitOfWork;
public tblHCSP_Database_Transaction_19March2021Service(ItblHCSP_Database_Transaction_19March2021Repository objtblHCSP_Database_Transaction_19March2021Repository, IUnitofWork unitOfWork)
{
 _tblHCSP_Database_Transaction_19March2021Repository = objtblHCSP_Database_Transaction_19March2021Repository;
 _unitOfWork = unitOfWork;
}
#region ItblHCSP_Database_Transaction_19March2021Service Members
public IEnumerable<tblHCSP_Database_Transaction_19March2021> GettblHCSP_Database_Transaction_19March2021s()
{
 return _tblHCSP_Database_Transaction_19March2021Repository.GetAll();
}
public IQueryable<tblHCSP_Database_Transaction_19March2021> GettblHCSP_Database_Transaction_19March2021s(Expression<Func<tblHCSP_Database_Transaction_19March2021, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblHCSP_Database_Transaction_19March2021Repository.GetMany(where);
}
public tblHCSP_Database_Transaction_19March2021 GettblHCSP_Database_Transaction_19March2021ById(int id)
{
 return _tblHCSP_Database_Transaction_19March2021Repository.GetById(id);
}
public void InserttblHCSP_Database_Transaction_19March2021(tblHCSP_Database_Transaction_19March2021 objtblHCSP_Database_Transaction_19March2021)
{
_tblHCSP_Database_Transaction_19March2021Repository.Add(objtblHCSP_Database_Transaction_19March2021);
_unitOfWork.Commit();
}
public void InsertBulktblHCSP_Database_Transaction_19March2021(IEnumerable<tblHCSP_Database_Transaction_19March2021> objtblHCSP_Database_Transaction_19March2021)
{
foreach (var item in objtblHCSP_Database_Transaction_19March2021)
{
 _tblHCSP_Database_Transaction_19March2021Repository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblHCSP_Database_Transaction_19March2021(tblHCSP_Database_Transaction_19March2021 objtblHCSP_Database_Transaction_19March2021)
{
   _tblHCSP_Database_Transaction_19March2021Repository.Update(objtblHCSP_Database_Transaction_19March2021);
   _unitOfWork.Commit();
 }
public void DeletetblHCSP_Database_Transaction_19March2021(tblHCSP_Database_Transaction_19March2021 objtblHCSP_Database_Transaction_19March2021)
{
    _tblHCSP_Database_Transaction_19March2021Repository.Delete(objtblHCSP_Database_Transaction_19March2021);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblHCSP_Database_Transaction_19March2021Repository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblHCSP_Database_Transaction_19March2021Repository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblHCSP_Database_Transaction_19March2021Repository != null)
       {
           _tblHCSP_Database_Transaction_19March2021Repository.Dispose();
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
 ~tblHCSP_Database_Transaction_19March2021Service()
 {
     Dispose();
 }
}
}
