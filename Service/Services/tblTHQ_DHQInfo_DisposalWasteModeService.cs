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
public class tblTHQ_DHQInfo_DisposalWasteModeService : ItblTHQ_DHQInfo_DisposalWasteModeService
{
private readonly ItblTHQ_DHQInfo_DisposalWasteModeRepository _tblTHQ_DHQInfo_DisposalWasteModeRepository;
private readonly IUnitofWork _unitOfWork;
public tblTHQ_DHQInfo_DisposalWasteModeService(ItblTHQ_DHQInfo_DisposalWasteModeRepository objtblTHQ_DHQInfo_DisposalWasteModeRepository, IUnitofWork unitOfWork)
{
 _tblTHQ_DHQInfo_DisposalWasteModeRepository = objtblTHQ_DHQInfo_DisposalWasteModeRepository;
 _unitOfWork = unitOfWork;
}
#region ItblTHQ_DHQInfo_DisposalWasteModeService Members
public IEnumerable<tblTHQ_DHQInfo_DisposalWasteMode> GettblTHQ_DHQInfo_DisposalWasteModes()
{
 return _tblTHQ_DHQInfo_DisposalWasteModeRepository.GetAll();
}
public IQueryable<tblTHQ_DHQInfo_DisposalWasteMode> GettblTHQ_DHQInfo_DisposalWasteModes(Expression<Func<tblTHQ_DHQInfo_DisposalWasteMode, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblTHQ_DHQInfo_DisposalWasteModeRepository.GetMany(where);
}
public tblTHQ_DHQInfo_DisposalWasteMode GettblTHQ_DHQInfo_DisposalWasteModeById(int id)
{
 return _tblTHQ_DHQInfo_DisposalWasteModeRepository.GetById(id);
}
public void InserttblTHQ_DHQInfo_DisposalWasteMode(tblTHQ_DHQInfo_DisposalWasteMode objtblTHQ_DHQInfo_DisposalWasteMode)
{
_tblTHQ_DHQInfo_DisposalWasteModeRepository.Add(objtblTHQ_DHQInfo_DisposalWasteMode);
_unitOfWork.Commit();
}
public void InsertBulktblTHQ_DHQInfo_DisposalWasteMode(IEnumerable<tblTHQ_DHQInfo_DisposalWasteMode> objtblTHQ_DHQInfo_DisposalWasteMode)
{
foreach (var item in objtblTHQ_DHQInfo_DisposalWasteMode)
{
 _tblTHQ_DHQInfo_DisposalWasteModeRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblTHQ_DHQInfo_DisposalWasteMode(tblTHQ_DHQInfo_DisposalWasteMode objtblTHQ_DHQInfo_DisposalWasteMode)
{
   _tblTHQ_DHQInfo_DisposalWasteModeRepository.Update(objtblTHQ_DHQInfo_DisposalWasteMode);
   _unitOfWork.Commit();
 }
public void DeletetblTHQ_DHQInfo_DisposalWasteMode(tblTHQ_DHQInfo_DisposalWasteMode objtblTHQ_DHQInfo_DisposalWasteMode)
{
    _tblTHQ_DHQInfo_DisposalWasteModeRepository.Delete(objtblTHQ_DHQInfo_DisposalWasteMode);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblTHQ_DHQInfo_DisposalWasteModeRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblTHQ_DHQInfo_DisposalWasteModeRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblTHQ_DHQInfo_DisposalWasteModeRepository != null)
       {
           _tblTHQ_DHQInfo_DisposalWasteModeRepository.Dispose();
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
 ~tblTHQ_DHQInfo_DisposalWasteModeService()
 {
     Dispose();
 }
}
}
