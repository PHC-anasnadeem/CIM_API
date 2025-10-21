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
public class tblBOCReminderCommunicationMediaService : ItblBOCReminderCommunicationMediaService
{
private readonly ItblBOCReminderCommunicationMediaRepository _tblBOCReminderCommunicationMediaRepository;
private readonly IUnitofWork _unitOfWork;
public tblBOCReminderCommunicationMediaService(ItblBOCReminderCommunicationMediaRepository objtblBOCReminderCommunicationMediaRepository, IUnitofWork unitOfWork)
{
 _tblBOCReminderCommunicationMediaRepository = objtblBOCReminderCommunicationMediaRepository;
 _unitOfWork = unitOfWork;
}
#region ItblBOCReminderCommunicationMediaService Members
public IEnumerable<tblBOCReminderCommunicationMedia> GettblBOCReminderCommunicationMedias()
{
 return _tblBOCReminderCommunicationMediaRepository.GetAll();
}
public IQueryable<tblBOCReminderCommunicationMedia> GettblBOCReminderCommunicationMedias(Expression<Func<tblBOCReminderCommunicationMedia, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblBOCReminderCommunicationMediaRepository.GetMany(where);
}
public tblBOCReminderCommunicationMedia GettblBOCReminderCommunicationMediaById(int id)
{
 return _tblBOCReminderCommunicationMediaRepository.GetById(id);
}
public void InserttblBOCReminderCommunicationMedia(tblBOCReminderCommunicationMedia objtblBOCReminderCommunicationMedia)
{
_tblBOCReminderCommunicationMediaRepository.Add(objtblBOCReminderCommunicationMedia);
_unitOfWork.Commit();
}
public void InsertBulktblBOCReminderCommunicationMedia(IEnumerable<tblBOCReminderCommunicationMedia> objtblBOCReminderCommunicationMedia)
{
foreach (var item in objtblBOCReminderCommunicationMedia)
{
 _tblBOCReminderCommunicationMediaRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblBOCReminderCommunicationMedia(tblBOCReminderCommunicationMedia objtblBOCReminderCommunicationMedia)
{
   _tblBOCReminderCommunicationMediaRepository.Update(objtblBOCReminderCommunicationMedia);
   _unitOfWork.Commit();
 }
public void DeletetblBOCReminderCommunicationMedia(tblBOCReminderCommunicationMedia objtblBOCReminderCommunicationMedia)
{
    _tblBOCReminderCommunicationMediaRepository.Delete(objtblBOCReminderCommunicationMedia);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblBOCReminderCommunicationMediaRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblBOCReminderCommunicationMediaRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblBOCReminderCommunicationMediaRepository != null)
       {
           _tblBOCReminderCommunicationMediaRepository.Dispose();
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
 ~tblBOCReminderCommunicationMediaService()
 {
     Dispose();
 }
}
}
