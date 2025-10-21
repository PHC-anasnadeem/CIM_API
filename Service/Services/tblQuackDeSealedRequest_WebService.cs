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
public class tblQuackDeSealedRequest_WebService : ItblQuackDeSealedRequest_WebService
{
private readonly ItblQuackDeSealedRequest_WebRepository _tblQuackDeSealedRequest_WebRepository;
private readonly IUnitofWork _unitOfWork;
public tblQuackDeSealedRequest_WebService(ItblQuackDeSealedRequest_WebRepository objtblQuackDeSealedRequest_WebRepository, IUnitofWork unitOfWork)
{
 _tblQuackDeSealedRequest_WebRepository = objtblQuackDeSealedRequest_WebRepository;
 _unitOfWork = unitOfWork;
}
#region ItblQuackDeSealedRequest_WebService Members
public IEnumerable<tblQuackDeSealedRequest_Web> GettblQuackDeSealedRequest_Webs()
{
 return _tblQuackDeSealedRequest_WebRepository.GetAll();
}
public IQueryable<tblQuackDeSealedRequest_Web> GettblQuackDeSealedRequest_Webs(Expression<Func<tblQuackDeSealedRequest_Web, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblQuackDeSealedRequest_WebRepository.GetMany(where);
}
public tblQuackDeSealedRequest_Web GettblQuackDeSealedRequest_WebById(int id)
{
 return _tblQuackDeSealedRequest_WebRepository.GetById(id);
}
public void InserttblQuackDeSealedRequest_Web(tblQuackDeSealedRequest_Web objtblQuackDeSealedRequest_Web)
{
_tblQuackDeSealedRequest_WebRepository.Add(objtblQuackDeSealedRequest_Web);
_unitOfWork.Commit();
}
public void InsertBulktblQuackDeSealedRequest_Web(IEnumerable<tblQuackDeSealedRequest_Web> objtblQuackDeSealedRequest_Web)
{
foreach (var item in objtblQuackDeSealedRequest_Web)
{
 _tblQuackDeSealedRequest_WebRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblQuackDeSealedRequest_Web(tblQuackDeSealedRequest_Web objtblQuackDeSealedRequest_Web)
{
   _tblQuackDeSealedRequest_WebRepository.Update(objtblQuackDeSealedRequest_Web);
   _unitOfWork.Commit();
 }
public void DeletetblQuackDeSealedRequest_Web(tblQuackDeSealedRequest_Web objtblQuackDeSealedRequest_Web)
{
    _tblQuackDeSealedRequest_WebRepository.Delete(objtblQuackDeSealedRequest_Web);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblQuackDeSealedRequest_WebRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblQuackDeSealedRequest_WebRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblQuackDeSealedRequest_WebRepository != null)
       {
           _tblQuackDeSealedRequest_WebRepository.Dispose();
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
 ~tblQuackDeSealedRequest_WebService()
 {
     Dispose();
 }
}
}
