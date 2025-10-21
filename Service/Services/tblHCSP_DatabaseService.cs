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
public class tblHCSP_DatabaseService : ItblHCSP_DatabaseService
{
private readonly ItblHCSP_DatabaseRepository _tblHCSP_DatabaseRepository;
private readonly IUnitofWork _unitOfWork;
public tblHCSP_DatabaseService(ItblHCSP_DatabaseRepository objtblHCSP_DatabaseRepository, IUnitofWork unitOfWork)
{
 _tblHCSP_DatabaseRepository = objtblHCSP_DatabaseRepository;
 _unitOfWork = unitOfWork;
}
#region ItblHCSP_DatabaseService Members
public IEnumerable<tblHCSP_Database> GettblHCSP_Databases()
{
 return _tblHCSP_DatabaseRepository.GetAll();
}
public IQueryable<tblHCSP_Database> GettblHCSP_Databases(Expression<Func<tblHCSP_Database, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblHCSP_DatabaseRepository.GetMany(where);
}
public tblHCSP_Database GettblHCSP_DatabaseById(int id)
{
 return _tblHCSP_DatabaseRepository.GetById(id);
}
public void InserttblHCSP_Database(tblHCSP_Database objtblHCSP_Database)
{
_tblHCSP_DatabaseRepository.Add(objtblHCSP_Database);
_unitOfWork.Commit();
}
public void InsertBulktblHCSP_Database(IEnumerable<tblHCSP_Database> objtblHCSP_Database)
{
foreach (var item in objtblHCSP_Database)
{
 _tblHCSP_DatabaseRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblHCSP_Database(tblHCSP_Database objtblHCSP_Database)
{
   _tblHCSP_DatabaseRepository.Update(objtblHCSP_Database);
   _unitOfWork.Commit();
 }
public void DeletetblHCSP_Database(tblHCSP_Database objtblHCSP_Database)
{
    _tblHCSP_DatabaseRepository.Delete(objtblHCSP_Database);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblHCSP_DatabaseRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblHCSP_DatabaseRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblHCSP_DatabaseRepository != null)
       {
           _tblHCSP_DatabaseRepository.Dispose();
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
 ~tblHCSP_DatabaseService()
 {
     Dispose();
 }
}
}
