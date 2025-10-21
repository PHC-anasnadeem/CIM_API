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
public class tblComplaint_ConvictionTypeDetailService : ItblComplaint_ConvictionTypeDetailService
{
private readonly ItblComplaint_ConvictionTypeDetailRepository _tblComplaint_ConvictionTypeDetailRepository;
private readonly IUnitofWork _unitOfWork;
public tblComplaint_ConvictionTypeDetailService(ItblComplaint_ConvictionTypeDetailRepository objtblComplaint_ConvictionTypeDetailRepository, IUnitofWork unitOfWork)
{
 _tblComplaint_ConvictionTypeDetailRepository = objtblComplaint_ConvictionTypeDetailRepository;
 _unitOfWork = unitOfWork;
}
#region ItblComplaint_ConvictionTypeDetailService Members
public IEnumerable<tblComplaint_ConvictionTypeDetail> GettblComplaint_ConvictionTypeDetails()
{
 return _tblComplaint_ConvictionTypeDetailRepository.GetAll();
}
public IQueryable<tblComplaint_ConvictionTypeDetail> GettblComplaint_ConvictionTypeDetails(Expression<Func<tblComplaint_ConvictionTypeDetail, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblComplaint_ConvictionTypeDetailRepository.GetMany(where);
}
public tblComplaint_ConvictionTypeDetail GettblComplaint_ConvictionTypeDetailById(int id)
{
 return _tblComplaint_ConvictionTypeDetailRepository.GetById(id);
}
public void InserttblComplaint_ConvictionTypeDetail(tblComplaint_ConvictionTypeDetail objtblComplaint_ConvictionTypeDetail)
{
_tblComplaint_ConvictionTypeDetailRepository.Add(objtblComplaint_ConvictionTypeDetail);
_unitOfWork.Commit();
}
public void InsertBulktblComplaint_ConvictionTypeDetail(IEnumerable<tblComplaint_ConvictionTypeDetail> objtblComplaint_ConvictionTypeDetail)
{
foreach (var item in objtblComplaint_ConvictionTypeDetail)
{
 _tblComplaint_ConvictionTypeDetailRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblComplaint_ConvictionTypeDetail(tblComplaint_ConvictionTypeDetail objtblComplaint_ConvictionTypeDetail)
{
   _tblComplaint_ConvictionTypeDetailRepository.Update(objtblComplaint_ConvictionTypeDetail);
   _unitOfWork.Commit();
 }
public void DeletetblComplaint_ConvictionTypeDetail(tblComplaint_ConvictionTypeDetail objtblComplaint_ConvictionTypeDetail)
{
    _tblComplaint_ConvictionTypeDetailRepository.Delete(objtblComplaint_ConvictionTypeDetail);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblComplaint_ConvictionTypeDetailRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblComplaint_ConvictionTypeDetailRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblComplaint_ConvictionTypeDetailRepository != null)
       {
           _tblComplaint_ConvictionTypeDetailRepository.Dispose();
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
 ~tblComplaint_ConvictionTypeDetailService()
 {
     Dispose();
 }
}
}
