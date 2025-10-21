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
public class tblComplaintScanDocService : ItblComplaintScanDocService
{
private readonly ItblComplaintScanDocRepository _tblComplaintScanDocRepository;
private readonly IUnitofWork _unitOfWork;
public tblComplaintScanDocService(ItblComplaintScanDocRepository objtblComplaintScanDocRepository, IUnitofWork unitOfWork)
{
 _tblComplaintScanDocRepository = objtblComplaintScanDocRepository;
 _unitOfWork = unitOfWork;
}
#region ItblComplaintScanDocService Members
public IEnumerable<tblComplaintScanDoc> GettblComplaintScanDocs()
{
 return _tblComplaintScanDocRepository.GetAll();
}
public IQueryable<tblComplaintScanDoc> GettblComplaintScanDocs(Expression<Func<tblComplaintScanDoc, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblComplaintScanDocRepository.GetMany(where);
}
public tblComplaintScanDoc GettblComplaintScanDocById(int id)
{
 return _tblComplaintScanDocRepository.GetById(id);
}
public void InserttblComplaintScanDoc(tblComplaintScanDoc objtblComplaintScanDoc)
{
_tblComplaintScanDocRepository.Add(objtblComplaintScanDoc);
_unitOfWork.Commit();
}
public void InsertBulktblComplaintScanDoc(IEnumerable<tblComplaintScanDoc> objtblComplaintScanDoc)
{
foreach (var item in objtblComplaintScanDoc)
{
 _tblComplaintScanDocRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblComplaintScanDoc(tblComplaintScanDoc objtblComplaintScanDoc)
{
   _tblComplaintScanDocRepository.Update(objtblComplaintScanDoc);
   _unitOfWork.Commit();
 }
public void DeletetblComplaintScanDoc(tblComplaintScanDoc objtblComplaintScanDoc)
{
    _tblComplaintScanDocRepository.Delete(objtblComplaintScanDoc);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblComplaintScanDocRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblComplaintScanDocRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblComplaintScanDocRepository != null)
       {
           _tblComplaintScanDocRepository.Dispose();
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
 ~tblComplaintScanDocService()
 {
     Dispose();
 }
}
}
