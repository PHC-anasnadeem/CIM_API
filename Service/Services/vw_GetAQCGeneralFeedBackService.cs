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
public class vw_GetAQCGeneralFeedBackService : Ivw_GetAQCGeneralFeedBackService
{
private readonly Ivw_GetAQCGeneralFeedBackRepository _vw_GetAQCGeneralFeedBackRepository;
private readonly IUnitofWork _unitOfWork;
public vw_GetAQCGeneralFeedBackService(Ivw_GetAQCGeneralFeedBackRepository objvw_GetAQCGeneralFeedBackRepository, IUnitofWork unitOfWork)
{
 _vw_GetAQCGeneralFeedBackRepository = objvw_GetAQCGeneralFeedBackRepository;
 _unitOfWork = unitOfWork;
}
#region Ivw_GetAQCGeneralFeedBackService Members
public IEnumerable<vw_GetAQCGeneralFeedBack> Getvw_GetAQCGeneralFeedBacks()
{
 return _vw_GetAQCGeneralFeedBackRepository.GetAll();
}
public IQueryable<vw_GetAQCGeneralFeedBack> Getvw_GetAQCGeneralFeedBacks(Expression<Func<vw_GetAQCGeneralFeedBack, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _vw_GetAQCGeneralFeedBackRepository.GetMany(where);
}
public vw_GetAQCGeneralFeedBack Getvw_GetAQCGeneralFeedBackById(int id)
{
 return _vw_GetAQCGeneralFeedBackRepository.GetById(id);
}
public void Insertvw_GetAQCGeneralFeedBack(vw_GetAQCGeneralFeedBack objvw_GetAQCGeneralFeedBack)
{
_vw_GetAQCGeneralFeedBackRepository.Add(objvw_GetAQCGeneralFeedBack);
_unitOfWork.Commit();
}
public void InsertBulkvw_GetAQCGeneralFeedBack(IEnumerable<vw_GetAQCGeneralFeedBack> objvw_GetAQCGeneralFeedBack)
{
foreach (var item in objvw_GetAQCGeneralFeedBack)
{
 _vw_GetAQCGeneralFeedBackRepository.Add(item);
}
_unitOfWork.Commit();
}
public void Updatevw_GetAQCGeneralFeedBack(vw_GetAQCGeneralFeedBack objvw_GetAQCGeneralFeedBack)
{
   _vw_GetAQCGeneralFeedBackRepository.Update(objvw_GetAQCGeneralFeedBack);
   _unitOfWork.Commit();
 }
public void Deletevw_GetAQCGeneralFeedBack(vw_GetAQCGeneralFeedBack objvw_GetAQCGeneralFeedBack)
{
    _vw_GetAQCGeneralFeedBackRepository.Delete(objvw_GetAQCGeneralFeedBack);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _vw_GetAQCGeneralFeedBackRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _vw_GetAQCGeneralFeedBackRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_vw_GetAQCGeneralFeedBackRepository != null)
       {
           _vw_GetAQCGeneralFeedBackRepository.Dispose();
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
 ~vw_GetAQCGeneralFeedBackService()
 {
     Dispose();
 }
}
}
