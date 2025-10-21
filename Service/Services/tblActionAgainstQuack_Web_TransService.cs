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
public class tblActionAgainstQuack_Web_TransService : ItblActionAgainstQuack_Web_TransService
{
private readonly ItblActionAgainstQuack_Web_TransRepository _tblActionAgainstQuack_Web_TransRepository;
private readonly IUnitofWork _unitOfWork;
public tblActionAgainstQuack_Web_TransService(ItblActionAgainstQuack_Web_TransRepository objtblActionAgainstQuack_Web_TransRepository, IUnitofWork unitOfWork)
{
 _tblActionAgainstQuack_Web_TransRepository = objtblActionAgainstQuack_Web_TransRepository;
 _unitOfWork = unitOfWork;
}
#region ItblActionAgainstQuack_Web_TransService Members
public IEnumerable<tblActionAgainstQuack_Web_Trans> GettblActionAgainstQuack_Web_Transs()
{
 return _tblActionAgainstQuack_Web_TransRepository.GetAll();
}
public IQueryable<tblActionAgainstQuack_Web_Trans> GettblActionAgainstQuack_Web_Transs(Expression<Func<tblActionAgainstQuack_Web_Trans, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblActionAgainstQuack_Web_TransRepository.GetMany(where);
}
public tblActionAgainstQuack_Web_Trans GettblActionAgainstQuack_Web_TransById(int id)
{
 return _tblActionAgainstQuack_Web_TransRepository.GetById(id);
}
public void InserttblActionAgainstQuack_Web_Trans(tblActionAgainstQuack_Web_Trans objtblActionAgainstQuack_Web_Trans)
{
_tblActionAgainstQuack_Web_TransRepository.Add(objtblActionAgainstQuack_Web_Trans);
_unitOfWork.Commit();
}
public void InsertBulktblActionAgainstQuack_Web_Trans(IEnumerable<tblActionAgainstQuack_Web_Trans> objtblActionAgainstQuack_Web_Trans)
{
foreach (var item in objtblActionAgainstQuack_Web_Trans)
{
 _tblActionAgainstQuack_Web_TransRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblActionAgainstQuack_Web_Trans(tblActionAgainstQuack_Web_Trans objtblActionAgainstQuack_Web_Trans)
{
   _tblActionAgainstQuack_Web_TransRepository.Update(objtblActionAgainstQuack_Web_Trans);
   _unitOfWork.Commit();
 }
public void DeletetblActionAgainstQuack_Web_Trans(tblActionAgainstQuack_Web_Trans objtblActionAgainstQuack_Web_Trans)
{
    _tblActionAgainstQuack_Web_TransRepository.Delete(objtblActionAgainstQuack_Web_Trans);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblActionAgainstQuack_Web_TransRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblActionAgainstQuack_Web_TransRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblActionAgainstQuack_Web_TransRepository != null)
       {
           _tblActionAgainstQuack_Web_TransRepository.Dispose();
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
 ~tblActionAgainstQuack_Web_TransService()
 {
     Dispose();
 }
}
}
