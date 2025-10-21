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
public class tblHCSP_RRCertIssuedDetailService : ItblHCSP_RRCertIssuedDetailService
{
private readonly ItblHCSP_RRCertIssuedDetailRepository _tblHCSP_RRCertIssuedDetailRepository;
private readonly IUnitofWork _unitOfWork;
public tblHCSP_RRCertIssuedDetailService(ItblHCSP_RRCertIssuedDetailRepository objtblHCSP_RRCertIssuedDetailRepository, IUnitofWork unitOfWork)
{
 _tblHCSP_RRCertIssuedDetailRepository = objtblHCSP_RRCertIssuedDetailRepository;
 _unitOfWork = unitOfWork;
}
#region ItblHCSP_RRCertIssuedDetailService Members
public IEnumerable<tblHCSP_RRCertIssuedDetail> GettblHCSP_RRCertIssuedDetails()
{
 return _tblHCSP_RRCertIssuedDetailRepository.GetAll();
}
public IQueryable<tblHCSP_RRCertIssuedDetail> GettblHCSP_RRCertIssuedDetails(Expression<Func<tblHCSP_RRCertIssuedDetail, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblHCSP_RRCertIssuedDetailRepository.GetMany(where);
}
public tblHCSP_RRCertIssuedDetail GettblHCSP_RRCertIssuedDetailById(int id)
{
 return _tblHCSP_RRCertIssuedDetailRepository.GetById(id);
}
public void InserttblHCSP_RRCertIssuedDetail(tblHCSP_RRCertIssuedDetail objtblHCSP_RRCertIssuedDetail)
{
_tblHCSP_RRCertIssuedDetailRepository.Add(objtblHCSP_RRCertIssuedDetail);
_unitOfWork.Commit();
}
public void InsertBulktblHCSP_RRCertIssuedDetail(IEnumerable<tblHCSP_RRCertIssuedDetail> objtblHCSP_RRCertIssuedDetail)
{
foreach (var item in objtblHCSP_RRCertIssuedDetail)
{
 _tblHCSP_RRCertIssuedDetailRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblHCSP_RRCertIssuedDetail(tblHCSP_RRCertIssuedDetail objtblHCSP_RRCertIssuedDetail)
{
   _tblHCSP_RRCertIssuedDetailRepository.Update(objtblHCSP_RRCertIssuedDetail);
   _unitOfWork.Commit();
 }
public void DeletetblHCSP_RRCertIssuedDetail(tblHCSP_RRCertIssuedDetail objtblHCSP_RRCertIssuedDetail)
{
    _tblHCSP_RRCertIssuedDetailRepository.Delete(objtblHCSP_RRCertIssuedDetail);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblHCSP_RRCertIssuedDetailRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblHCSP_RRCertIssuedDetailRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblHCSP_RRCertIssuedDetailRepository != null)
       {
           _tblHCSP_RRCertIssuedDetailRepository.Dispose();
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
 ~tblHCSP_RRCertIssuedDetailService()
 {
     Dispose();
 }
}
}
