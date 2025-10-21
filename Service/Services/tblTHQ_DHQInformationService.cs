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
public class tblTHQ_DHQInformationService : ItblTHQ_DHQInformationService
{
private readonly ItblTHQ_DHQInformationRepository _tblTHQ_DHQInformationRepository;
private readonly IUnitofWork _unitOfWork;
public tblTHQ_DHQInformationService(ItblTHQ_DHQInformationRepository objtblTHQ_DHQInformationRepository, IUnitofWork unitOfWork)
{
 _tblTHQ_DHQInformationRepository = objtblTHQ_DHQInformationRepository;
 _unitOfWork = unitOfWork;
}
#region ItblTHQ_DHQInformationService Members
public IEnumerable<tblTHQ_DHQInformation> GettblTHQ_DHQInformations()
{
 return _tblTHQ_DHQInformationRepository.GetAll();
}
public IQueryable<tblTHQ_DHQInformation> GettblTHQ_DHQInformations(Expression<Func<tblTHQ_DHQInformation, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblTHQ_DHQInformationRepository.GetMany(where);
}
public tblTHQ_DHQInformation GettblTHQ_DHQInformationById(int id)
{
 return _tblTHQ_DHQInformationRepository.GetById(id);
}
public void InserttblTHQ_DHQInformation(tblTHQ_DHQInformation objtblTHQ_DHQInformation)
{
_tblTHQ_DHQInformationRepository.Add(objtblTHQ_DHQInformation);
_unitOfWork.Commit();
}
public void InsertBulktblTHQ_DHQInformation(IEnumerable<tblTHQ_DHQInformation> objtblTHQ_DHQInformation)
{
foreach (var item in objtblTHQ_DHQInformation)
{
 _tblTHQ_DHQInformationRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblTHQ_DHQInformation(tblTHQ_DHQInformation objtblTHQ_DHQInformation)
{
   _tblTHQ_DHQInformationRepository.Update(objtblTHQ_DHQInformation);
   _unitOfWork.Commit();
 }
public void DeletetblTHQ_DHQInformation(tblTHQ_DHQInformation objtblTHQ_DHQInformation)
{
    _tblTHQ_DHQInformationRepository.Delete(objtblTHQ_DHQInformation);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblTHQ_DHQInformationRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblTHQ_DHQInformationRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblTHQ_DHQInformationRepository != null)
       {
           _tblTHQ_DHQInformationRepository.Dispose();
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
 ~tblTHQ_DHQInformationService()
 {
     Dispose();
 }
}
}
