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
public class tblBHUInformationService : ItblBHUInformationService
{
private readonly ItblBHUInformationRepository _tblBHUInformationRepository;
private readonly IUnitofWork _unitOfWork;
public tblBHUInformationService(ItblBHUInformationRepository objtblBHUInformationRepository, IUnitofWork unitOfWork)
{
 _tblBHUInformationRepository = objtblBHUInformationRepository;
 _unitOfWork = unitOfWork;
}
#region ItblBHUInformationService Members
public IEnumerable<tblBHUInformation> GettblBHUInformations()
{
 return _tblBHUInformationRepository.GetAll();
}
public IQueryable<tblBHUInformation> GettblBHUInformations(Expression<Func<tblBHUInformation, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblBHUInformationRepository.GetMany(where);
}
public tblBHUInformation GettblBHUInformationById(int id)
{
 return _tblBHUInformationRepository.GetById(id);
}
public void InserttblBHUInformation(tblBHUInformation objtblBHUInformation)
{
_tblBHUInformationRepository.Add(objtblBHUInformation);
_unitOfWork.Commit();
}
public void InsertBulktblBHUInformation(IEnumerable<tblBHUInformation> objtblBHUInformation)
{
foreach (var item in objtblBHUInformation)
{
 _tblBHUInformationRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblBHUInformation(tblBHUInformation objtblBHUInformation)
{
   _tblBHUInformationRepository.Update(objtblBHUInformation);
   _unitOfWork.Commit();
 }
public void DeletetblBHUInformation(tblBHUInformation objtblBHUInformation)
{
    _tblBHUInformationRepository.Delete(objtblBHUInformation);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblBHUInformationRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblBHUInformationRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblBHUInformationRepository != null)
       {
           _tblBHUInformationRepository.Dispose();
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
 ~tblBHUInformationService()
 {
     Dispose();
 }
}
}
