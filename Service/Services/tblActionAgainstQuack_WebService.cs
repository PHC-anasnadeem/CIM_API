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
public class tblActionAgainstQuack_WebService : ItblActionAgainstQuack_WebService
{
private readonly ItblActionAgainstQuack_WebRepository _tblActionAgainstQuack_WebRepository;
private readonly IUnitofWork _unitOfWork;
public tblActionAgainstQuack_WebService(ItblActionAgainstQuack_WebRepository objtblActionAgainstQuack_WebRepository, IUnitofWork unitOfWork)
{
 _tblActionAgainstQuack_WebRepository = objtblActionAgainstQuack_WebRepository;
 _unitOfWork = unitOfWork;
}
#region ItblActionAgainstQuack_WebService Members
public IEnumerable<tblActionAgainstQuack_Web> GettblActionAgainstQuack_Webs()
{
 return _tblActionAgainstQuack_WebRepository.GetAll();
}
public IQueryable<tblActionAgainstQuack_Web> GettblActionAgainstQuack_Webs(Expression<Func<tblActionAgainstQuack_Web, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblActionAgainstQuack_WebRepository.GetMany(where);
}
public tblActionAgainstQuack_Web GettblActionAgainstQuack_WebById(int id)
{
 return _tblActionAgainstQuack_WebRepository.GetById(id);
}
public void InserttblActionAgainstQuack_Web(tblActionAgainstQuack_Web objtblActionAgainstQuack_Web)
{
_tblActionAgainstQuack_WebRepository.Add(objtblActionAgainstQuack_Web);
_unitOfWork.Commit();
}
public void InsertBulktblActionAgainstQuack_Web(IEnumerable<tblActionAgainstQuack_Web> objtblActionAgainstQuack_Web)
{
foreach (var item in objtblActionAgainstQuack_Web)
{
 _tblActionAgainstQuack_WebRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblActionAgainstQuack_Web(tblActionAgainstQuack_Web objtblActionAgainstQuack_Web)
{
   _tblActionAgainstQuack_WebRepository.Update(objtblActionAgainstQuack_Web);
   _unitOfWork.Commit();
 }
public void DeletetblActionAgainstQuack_Web(tblActionAgainstQuack_Web objtblActionAgainstQuack_Web)
{
    _tblActionAgainstQuack_WebRepository.Delete(objtblActionAgainstQuack_Web);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblActionAgainstQuack_WebRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblActionAgainstQuack_WebRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblActionAgainstQuack_WebRepository != null)
       {
           _tblActionAgainstQuack_WebRepository.Dispose();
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
 ~tblActionAgainstQuack_WebService()
 {
     Dispose();
 }
}
}
