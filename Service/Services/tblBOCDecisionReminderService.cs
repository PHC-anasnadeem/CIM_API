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
public class tblBOCDecisionReminderService : ItblBOCDecisionReminderService
{
private readonly ItblBOCDecisionReminderRepository _tblBOCDecisionReminderRepository;
private readonly IUnitofWork _unitOfWork;
public tblBOCDecisionReminderService(ItblBOCDecisionReminderRepository objtblBOCDecisionReminderRepository, IUnitofWork unitOfWork)
{
 _tblBOCDecisionReminderRepository = objtblBOCDecisionReminderRepository;
 _unitOfWork = unitOfWork;
}
#region ItblBOCDecisionReminderService Members
public IEnumerable<tblBOCDecisionReminder> GettblBOCDecisionReminders()
{
 return _tblBOCDecisionReminderRepository.GetAll();
}
public IQueryable<tblBOCDecisionReminder> GettblBOCDecisionReminders(Expression<Func<tblBOCDecisionReminder, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblBOCDecisionReminderRepository.GetMany(where);
}
public tblBOCDecisionReminder GettblBOCDecisionReminderById(int id)
{
 return _tblBOCDecisionReminderRepository.GetById(id);
}
public void InserttblBOCDecisionReminder(tblBOCDecisionReminder objtblBOCDecisionReminder)
{
_tblBOCDecisionReminderRepository.Add(objtblBOCDecisionReminder);
_unitOfWork.Commit();
}
public void InsertBulktblBOCDecisionReminder(IEnumerable<tblBOCDecisionReminder> objtblBOCDecisionReminder)
{
foreach (var item in objtblBOCDecisionReminder)
{
 _tblBOCDecisionReminderRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblBOCDecisionReminder(tblBOCDecisionReminder objtblBOCDecisionReminder)
{
   _tblBOCDecisionReminderRepository.Update(objtblBOCDecisionReminder);
   _unitOfWork.Commit();
 }
public void DeletetblBOCDecisionReminder(tblBOCDecisionReminder objtblBOCDecisionReminder)
{
    _tblBOCDecisionReminderRepository.Delete(objtblBOCDecisionReminder);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblBOCDecisionReminderRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblBOCDecisionReminderRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblBOCDecisionReminderRepository != null)
       {
           _tblBOCDecisionReminderRepository.Dispose();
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
 ~tblBOCDecisionReminderService()
 {
     Dispose();
 }
}
}
