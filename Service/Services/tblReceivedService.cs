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
public class tblReceivedService : ItblReceivedService
{
private readonly ItblReceivedRepository _tblReceivedRepository;
private readonly IUnitofWork _unitOfWork;
public tblReceivedService(ItblReceivedRepository objtblReceivedRepository, IUnitofWork unitOfWork)
{
 _tblReceivedRepository = objtblReceivedRepository;
 _unitOfWork = unitOfWork;
}
#region ItblReceivedService Members
public IEnumerable<tblReceived> GettblReceiveds()
{
 return _tblReceivedRepository.GetAll();
}
public IQueryable<tblReceived> GettblReceiveds(Expression<Func<tblReceived, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblReceivedRepository.GetMany(where);
}
public tblReceived GettblReceivedById(int id)
{
 return _tblReceivedRepository.GetById(id);
}
public void InserttblReceived(tblReceived objtblReceived)
{
_tblReceivedRepository.Add(objtblReceived);
_unitOfWork.Commit();
}
public void InsertBulktblReceived(IEnumerable<tblReceived> objtblReceived)
{
foreach (var item in objtblReceived)
{
 _tblReceivedRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblReceived(tblReceived objtblReceived)
{
   _tblReceivedRepository.Update(objtblReceived);
   _unitOfWork.Commit();
 }
public void DeletetblReceived(tblReceived objtblReceived)
{
    _tblReceivedRepository.Delete(objtblReceived);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblReceivedRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblReceivedRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblReceivedRepository != null)
       {
           _tblReceivedRepository.Dispose();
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
 ~tblReceivedService()
 {
     Dispose();
 }
}
}
