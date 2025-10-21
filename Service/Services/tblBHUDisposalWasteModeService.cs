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
public class tblBHUDisposalWasteModeService : ItblBHUDisposalWasteModeService
{
private readonly ItblBHUDisposalWasteModeRepository _tblBHUDisposalWasteModeRepository;
private readonly IUnitofWork _unitOfWork;
public tblBHUDisposalWasteModeService(ItblBHUDisposalWasteModeRepository objtblBHUDisposalWasteModeRepository, IUnitofWork unitOfWork)
{
 _tblBHUDisposalWasteModeRepository = objtblBHUDisposalWasteModeRepository;
 _unitOfWork = unitOfWork;
}
#region ItblBHUDisposalWasteModeService Members
public IEnumerable<tblBHUDisposalWasteMode> GettblBHUDisposalWasteModes()
{
 return _tblBHUDisposalWasteModeRepository.GetAll();
}
public IQueryable<tblBHUDisposalWasteMode> GettblBHUDisposalWasteModes(Expression<Func<tblBHUDisposalWasteMode, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblBHUDisposalWasteModeRepository.GetMany(where);
}
public tblBHUDisposalWasteMode GettblBHUDisposalWasteModeById(int id)
{
 return _tblBHUDisposalWasteModeRepository.GetById(id);
}
public void InserttblBHUDisposalWasteMode(tblBHUDisposalWasteMode objtblBHUDisposalWasteMode)
{
_tblBHUDisposalWasteModeRepository.Add(objtblBHUDisposalWasteMode);
_unitOfWork.Commit();
}
public void InsertBulktblBHUDisposalWasteMode(IEnumerable<tblBHUDisposalWasteMode> objtblBHUDisposalWasteMode)
{
foreach (var item in objtblBHUDisposalWasteMode)
{
 _tblBHUDisposalWasteModeRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblBHUDisposalWasteMode(tblBHUDisposalWasteMode objtblBHUDisposalWasteMode)
{
   _tblBHUDisposalWasteModeRepository.Update(objtblBHUDisposalWasteMode);
   _unitOfWork.Commit();
 }
public void DeletetblBHUDisposalWasteMode(tblBHUDisposalWasteMode objtblBHUDisposalWasteMode)
{
    _tblBHUDisposalWasteModeRepository.Delete(objtblBHUDisposalWasteMode);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblBHUDisposalWasteModeRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblBHUDisposalWasteModeRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblBHUDisposalWasteModeRepository != null)
       {
           _tblBHUDisposalWasteModeRepository.Dispose();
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
 ~tblBHUDisposalWasteModeService()
 {
     Dispose();
 }
}
}
