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
public class tblAQCGeneralFeedBackService : ItblAQCGeneralFeedBackService
{
private readonly ItblAQCGeneralFeedBackRepository _tblAQCGeneralFeedBackRepository;
private readonly IUnitofWork _unitOfWork;
public tblAQCGeneralFeedBackService(ItblAQCGeneralFeedBackRepository objtblAQCGeneralFeedBackRepository, IUnitofWork unitOfWork)
{
 _tblAQCGeneralFeedBackRepository = objtblAQCGeneralFeedBackRepository;
 _unitOfWork = unitOfWork;
}
#region ItblAQCGeneralFeedBackService Members
public IEnumerable<tblAQCGeneralFeedBack> GettblAQCGeneralFeedBacks()
{
 return _tblAQCGeneralFeedBackRepository.GetAll();
}
public IQueryable<tblAQCGeneralFeedBack> GettblAQCGeneralFeedBacks(Expression<Func<tblAQCGeneralFeedBack, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblAQCGeneralFeedBackRepository.GetMany(where);
}
public tblAQCGeneralFeedBack GettblAQCGeneralFeedBackById(int id)
{
 return _tblAQCGeneralFeedBackRepository.GetById(id);
}
public void InserttblAQCGeneralFeedBack(tblAQCGeneralFeedBack objtblAQCGeneralFeedBack)
{
_tblAQCGeneralFeedBackRepository.Add(objtblAQCGeneralFeedBack);
_unitOfWork.Commit();
}
public void InsertBulktblAQCGeneralFeedBack(IEnumerable<tblAQCGeneralFeedBack> objtblAQCGeneralFeedBack)
{
foreach (var item in objtblAQCGeneralFeedBack)
{
 _tblAQCGeneralFeedBackRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblAQCGeneralFeedBack(tblAQCGeneralFeedBack objtblAQCGeneralFeedBack)
{
   _tblAQCGeneralFeedBackRepository.Update(objtblAQCGeneralFeedBack);
   _unitOfWork.Commit();
 }
public void DeletetblAQCGeneralFeedBack(tblAQCGeneralFeedBack objtblAQCGeneralFeedBack)
{
    _tblAQCGeneralFeedBackRepository.Delete(objtblAQCGeneralFeedBack);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblAQCGeneralFeedBackRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblAQCGeneralFeedBackRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblAQCGeneralFeedBackRepository != null)
       {
           _tblAQCGeneralFeedBackRepository.Dispose();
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
 ~tblAQCGeneralFeedBackService()
 {
     Dispose();
 }
}
}
