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
public class tblHcsp_TrainingDetailService : ItblHcsp_TrainingDetailService
{
private readonly ItblHcsp_TrainingDetailRepository _tblHcsp_TrainingDetailRepository;
private readonly IUnitofWork _unitOfWork;
public tblHcsp_TrainingDetailService(ItblHcsp_TrainingDetailRepository objtblHcsp_TrainingDetailRepository, IUnitofWork unitOfWork)
{
 _tblHcsp_TrainingDetailRepository = objtblHcsp_TrainingDetailRepository;
 _unitOfWork = unitOfWork;
}
#region ItblHcsp_TrainingDetailService Members
public IEnumerable<tblHcsp_TrainingDetail> GettblHcsp_TrainingDetails()
{
 return _tblHcsp_TrainingDetailRepository.GetAll();
}
public IQueryable<tblHcsp_TrainingDetail> GettblHcsp_TrainingDetails(Expression<Func<tblHcsp_TrainingDetail, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblHcsp_TrainingDetailRepository.GetMany(where);
}
public tblHcsp_TrainingDetail GettblHcsp_TrainingDetailById(int id)
{
 return _tblHcsp_TrainingDetailRepository.GetById(id);
}
public void InserttblHcsp_TrainingDetail(tblHcsp_TrainingDetail objtblHcsp_TrainingDetail)
{
_tblHcsp_TrainingDetailRepository.Add(objtblHcsp_TrainingDetail);
_unitOfWork.Commit();
}
public void InsertBulktblHcsp_TrainingDetail(IEnumerable<tblHcsp_TrainingDetail> objtblHcsp_TrainingDetail)
{
foreach (var item in objtblHcsp_TrainingDetail)
{
 _tblHcsp_TrainingDetailRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblHcsp_TrainingDetail(tblHcsp_TrainingDetail objtblHcsp_TrainingDetail)
{
   _tblHcsp_TrainingDetailRepository.Update(objtblHcsp_TrainingDetail);
   _unitOfWork.Commit();
 }
public void DeletetblHcsp_TrainingDetail(tblHcsp_TrainingDetail objtblHcsp_TrainingDetail)
{
    _tblHcsp_TrainingDetailRepository.Delete(objtblHcsp_TrainingDetail);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblHcsp_TrainingDetailRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblHcsp_TrainingDetailRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblHcsp_TrainingDetailRepository != null)
       {
           _tblHcsp_TrainingDetailRepository.Dispose();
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
 ~tblHcsp_TrainingDetailService()
 {
     Dispose();
 }
}
}
