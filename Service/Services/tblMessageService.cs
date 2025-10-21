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
public class tblMessageService : ItblMessageService
{
private readonly ItblMessageRepository _tblMessageRepository;
private readonly IUnitofWork _unitOfWork;
public tblMessageService(ItblMessageRepository objtblMessageRepository, IUnitofWork unitOfWork)
{
 _tblMessageRepository = objtblMessageRepository;
 _unitOfWork = unitOfWork;
}
#region ItblMessageService Members
public IEnumerable<tblMessage> GettblMessages()
{
 return _tblMessageRepository.GetAll();
}
public IQueryable<tblMessage> GettblMessages(Expression<Func<tblMessage, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblMessageRepository.GetMany(where);
}
public tblMessage GettblMessageById(int id)
{
 return _tblMessageRepository.GetById(id);
}
public void InserttblMessage(tblMessage objtblMessage)
{
_tblMessageRepository.Add(objtblMessage);
_unitOfWork.Commit();
}
public void InsertBulktblMessage(IEnumerable<tblMessage> objtblMessage)
{
foreach (var item in objtblMessage)
{
 _tblMessageRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblMessage(tblMessage objtblMessage)
{
   _tblMessageRepository.Update(objtblMessage);
   _unitOfWork.Commit();
 }
public void DeletetblMessage(tblMessage objtblMessage)
{
    _tblMessageRepository.Delete(objtblMessage);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblMessageRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblMessageRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblMessageRepository != null)
       {
           _tblMessageRepository.Dispose();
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
 ~tblMessageService()
 {
     Dispose();
 }
}
}
