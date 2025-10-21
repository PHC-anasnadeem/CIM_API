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
public class tblRegistration_ServicesProvided_TransanctionService : ItblRegistration_ServicesProvided_TransanctionService
{
private readonly ItblRegistration_ServicesProvided_TransanctionRepository _tblRegistration_ServicesProvided_TransanctionRepository;
private readonly IUnitofWork _unitOfWork;
public tblRegistration_ServicesProvided_TransanctionService(ItblRegistration_ServicesProvided_TransanctionRepository objtblRegistration_ServicesProvided_TransanctionRepository, IUnitofWork unitOfWork)
{
 _tblRegistration_ServicesProvided_TransanctionRepository = objtblRegistration_ServicesProvided_TransanctionRepository;
 _unitOfWork = unitOfWork;
}
#region ItblRegistration_ServicesProvided_TransanctionService Members
public IEnumerable<tblRegistration_ServicesProvided_Transanction> GettblRegistration_ServicesProvided_Transanctions()
{
 return _tblRegistration_ServicesProvided_TransanctionRepository.GetAll();
}
public IQueryable<tblRegistration_ServicesProvided_Transanction> GettblRegistration_ServicesProvided_Transanctions(Expression<Func<tblRegistration_ServicesProvided_Transanction, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblRegistration_ServicesProvided_TransanctionRepository.GetMany(where);
}
public tblRegistration_ServicesProvided_Transanction GettblRegistration_ServicesProvided_TransanctionById(int id)
{
 return _tblRegistration_ServicesProvided_TransanctionRepository.GetById(id);
}
public void InserttblRegistration_ServicesProvided_Transanction(tblRegistration_ServicesProvided_Transanction objtblRegistration_ServicesProvided_Transanction)
{
_tblRegistration_ServicesProvided_TransanctionRepository.Add(objtblRegistration_ServicesProvided_Transanction);
_unitOfWork.Commit();
}
public void InsertBulktblRegistration_ServicesProvided_Transanction(IEnumerable<tblRegistration_ServicesProvided_Transanction> objtblRegistration_ServicesProvided_Transanction)
{
foreach (var item in objtblRegistration_ServicesProvided_Transanction)
{
 _tblRegistration_ServicesProvided_TransanctionRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblRegistration_ServicesProvided_Transanction(tblRegistration_ServicesProvided_Transanction objtblRegistration_ServicesProvided_Transanction)
{
   _tblRegistration_ServicesProvided_TransanctionRepository.Update(objtblRegistration_ServicesProvided_Transanction);
   _unitOfWork.Commit();
 }
public void DeletetblRegistration_ServicesProvided_Transanction(tblRegistration_ServicesProvided_Transanction objtblRegistration_ServicesProvided_Transanction)
{
    _tblRegistration_ServicesProvided_TransanctionRepository.Delete(objtblRegistration_ServicesProvided_Transanction);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblRegistration_ServicesProvided_TransanctionRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblRegistration_ServicesProvided_TransanctionRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblRegistration_ServicesProvided_TransanctionRepository != null)
       {
           _tblRegistration_ServicesProvided_TransanctionRepository.Dispose();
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
 ~tblRegistration_ServicesProvided_TransanctionService()
 {
     Dispose();
 }
}
}
