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
public class tblRegistration_ServicesProvidedDetail_TransanctionService : ItblRegistration_ServicesProvidedDetail_TransanctionService
{
private readonly ItblRegistration_ServicesProvidedDetail_TransanctionRepository _tblRegistration_ServicesProvidedDetail_TransanctionRepository;
private readonly IUnitofWork _unitOfWork;
public tblRegistration_ServicesProvidedDetail_TransanctionService(ItblRegistration_ServicesProvidedDetail_TransanctionRepository objtblRegistration_ServicesProvidedDetail_TransanctionRepository, IUnitofWork unitOfWork)
{
 _tblRegistration_ServicesProvidedDetail_TransanctionRepository = objtblRegistration_ServicesProvidedDetail_TransanctionRepository;
 _unitOfWork = unitOfWork;
}
#region ItblRegistration_ServicesProvidedDetail_TransanctionService Members
public IEnumerable<tblRegistration_ServicesProvidedDetail_Transanction> GettblRegistration_ServicesProvidedDetail_Transanctions()
{
 return _tblRegistration_ServicesProvidedDetail_TransanctionRepository.GetAll();
}
public IQueryable<tblRegistration_ServicesProvidedDetail_Transanction> GettblRegistration_ServicesProvidedDetail_Transanctions(Expression<Func<tblRegistration_ServicesProvidedDetail_Transanction, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblRegistration_ServicesProvidedDetail_TransanctionRepository.GetMany(where);
}
public tblRegistration_ServicesProvidedDetail_Transanction GettblRegistration_ServicesProvidedDetail_TransanctionById(int id)
{
 return _tblRegistration_ServicesProvidedDetail_TransanctionRepository.GetById(id);
}
public void InserttblRegistration_ServicesProvidedDetail_Transanction(tblRegistration_ServicesProvidedDetail_Transanction objtblRegistration_ServicesProvidedDetail_Transanction)
{
_tblRegistration_ServicesProvidedDetail_TransanctionRepository.Add(objtblRegistration_ServicesProvidedDetail_Transanction);
_unitOfWork.Commit();
}
public void InsertBulktblRegistration_ServicesProvidedDetail_Transanction(IEnumerable<tblRegistration_ServicesProvidedDetail_Transanction> objtblRegistration_ServicesProvidedDetail_Transanction)
{
foreach (var item in objtblRegistration_ServicesProvidedDetail_Transanction)
{
 _tblRegistration_ServicesProvidedDetail_TransanctionRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblRegistration_ServicesProvidedDetail_Transanction(tblRegistration_ServicesProvidedDetail_Transanction objtblRegistration_ServicesProvidedDetail_Transanction)
{
   _tblRegistration_ServicesProvidedDetail_TransanctionRepository.Update(objtblRegistration_ServicesProvidedDetail_Transanction);
   _unitOfWork.Commit();
 }
public void DeletetblRegistration_ServicesProvidedDetail_Transanction(tblRegistration_ServicesProvidedDetail_Transanction objtblRegistration_ServicesProvidedDetail_Transanction)
{
    _tblRegistration_ServicesProvidedDetail_TransanctionRepository.Delete(objtblRegistration_ServicesProvidedDetail_Transanction);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblRegistration_ServicesProvidedDetail_TransanctionRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblRegistration_ServicesProvidedDetail_TransanctionRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblRegistration_ServicesProvidedDetail_TransanctionRepository != null)
       {
           _tblRegistration_ServicesProvidedDetail_TransanctionRepository.Dispose();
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
 ~tblRegistration_ServicesProvidedDetail_TransanctionService()
 {
     Dispose();
 }
}
}
