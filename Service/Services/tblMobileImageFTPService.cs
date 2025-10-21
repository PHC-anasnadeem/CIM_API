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
public class tblMobileImageFTPService : ItblMobileImageFTPService
{
private readonly ItblMobileImageFTPRepository _tblMobileImageFTPRepository;
private readonly IUnitofWork _unitOfWork;
public tblMobileImageFTPService(ItblMobileImageFTPRepository objtblMobileImageFTPRepository, IUnitofWork unitOfWork)
{
 _tblMobileImageFTPRepository = objtblMobileImageFTPRepository;
 _unitOfWork = unitOfWork;
}
#region ItblMobileImageFTPService Members
public IEnumerable<tblMobileImageFTP> GettblMobileImageFTPs()
{
 return _tblMobileImageFTPRepository.GetAll();
}
public IQueryable<tblMobileImageFTP> GettblMobileImageFTPs(Expression<Func<tblMobileImageFTP, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblMobileImageFTPRepository.GetMany(where);
}
public tblMobileImageFTP GettblMobileImageFTPById(int id)
{
 return _tblMobileImageFTPRepository.GetById(id);
}
public void InserttblMobileImageFTP(tblMobileImageFTP objtblMobileImageFTP)
{
_tblMobileImageFTPRepository.Add(objtblMobileImageFTP);
_unitOfWork.Commit();
}
public void InsertBulktblMobileImageFTP(IEnumerable<tblMobileImageFTP> objtblMobileImageFTP)
{
foreach (var item in objtblMobileImageFTP)
{
 _tblMobileImageFTPRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblMobileImageFTP(tblMobileImageFTP objtblMobileImageFTP)
{
   _tblMobileImageFTPRepository.Update(objtblMobileImageFTP);
   _unitOfWork.Commit();
 }
public void DeletetblMobileImageFTP(tblMobileImageFTP objtblMobileImageFTP)
{
    _tblMobileImageFTPRepository.Delete(objtblMobileImageFTP);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblMobileImageFTPRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblMobileImageFTPRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblMobileImageFTPRepository != null)
       {
           _tblMobileImageFTPRepository.Dispose();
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
 ~tblMobileImageFTPService()
 {
     Dispose();
 }
}
}
