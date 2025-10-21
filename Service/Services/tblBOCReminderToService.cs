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
public class tblBOCReminderToService : ItblBOCReminderToService
{
private readonly ItblBOCReminderToRepository _tblBOCReminderToRepository;
private readonly IUnitofWork _unitOfWork;
public tblBOCReminderToService(ItblBOCReminderToRepository objtblBOCReminderToRepository, IUnitofWork unitOfWork)
{
 _tblBOCReminderToRepository = objtblBOCReminderToRepository;
 _unitOfWork = unitOfWork;
}
#region ItblBOCReminderToService Members
public IEnumerable<tblBOCReminderTo> GettblBOCReminderTos()
{
 return _tblBOCReminderToRepository.GetAll();
}
public IQueryable<tblBOCReminderTo> GettblBOCReminderTos(Expression<Func<tblBOCReminderTo, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblBOCReminderToRepository.GetMany(where);
}
public tblBOCReminderTo GettblBOCReminderToById(int id)
{
 return _tblBOCReminderToRepository.GetById(id);
}
public void InserttblBOCReminderTo(tblBOCReminderTo objtblBOCReminderTo)
{
_tblBOCReminderToRepository.Add(objtblBOCReminderTo);
_unitOfWork.Commit();
}
public void InsertBulktblBOCReminderTo(IEnumerable<tblBOCReminderTo> objtblBOCReminderTo)
{
foreach (var item in objtblBOCReminderTo)
{
 _tblBOCReminderToRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblBOCReminderTo(tblBOCReminderTo objtblBOCReminderTo)
{
   _tblBOCReminderToRepository.Update(objtblBOCReminderTo);
   _unitOfWork.Commit();
 }
public void DeletetblBOCReminderTo(tblBOCReminderTo objtblBOCReminderTo)
{
    _tblBOCReminderToRepository.Delete(objtblBOCReminderTo);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblBOCReminderToRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblBOCReminderToRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblBOCReminderToRepository != null)
       {
           _tblBOCReminderToRepository.Dispose();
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
 ~tblBOCReminderToService()
 {
     Dispose();
 }
}
}
