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
public class tblPublic_Type_FacilitatorService : ItblPublic_Type_FacilitatorService
{
private readonly ItblPublic_Type_FacilitatorRepository _tblPublic_Type_FacilitatorRepository;
private readonly IUnitofWork _unitOfWork;
public tblPublic_Type_FacilitatorService(ItblPublic_Type_FacilitatorRepository objtblPublic_Type_FacilitatorRepository, IUnitofWork unitOfWork)
{
 _tblPublic_Type_FacilitatorRepository = objtblPublic_Type_FacilitatorRepository;
 _unitOfWork = unitOfWork;
}
#region ItblPublic_Type_FacilitatorService Members
public IEnumerable<tblPublic_Type_Facilitator> GettblPublic_Type_Facilitators()
{
 return _tblPublic_Type_FacilitatorRepository.GetAll();
}
public IQueryable<tblPublic_Type_Facilitator> GettblPublic_Type_Facilitators(Expression<Func<tblPublic_Type_Facilitator, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblPublic_Type_FacilitatorRepository.GetMany(where);
}
public tblPublic_Type_Facilitator GettblPublic_Type_FacilitatorById(int id)
{
 return _tblPublic_Type_FacilitatorRepository.GetById(id);
}
public void InserttblPublic_Type_Facilitator(tblPublic_Type_Facilitator objtblPublic_Type_Facilitator)
{
_tblPublic_Type_FacilitatorRepository.Add(objtblPublic_Type_Facilitator);
_unitOfWork.Commit();
}
public void InsertBulktblPublic_Type_Facilitator(IEnumerable<tblPublic_Type_Facilitator> objtblPublic_Type_Facilitator)
{
foreach (var item in objtblPublic_Type_Facilitator)
{
 _tblPublic_Type_FacilitatorRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblPublic_Type_Facilitator(tblPublic_Type_Facilitator objtblPublic_Type_Facilitator)
{
   _tblPublic_Type_FacilitatorRepository.Update(objtblPublic_Type_Facilitator);
   _unitOfWork.Commit();
 }
public void DeletetblPublic_Type_Facilitator(tblPublic_Type_Facilitator objtblPublic_Type_Facilitator)
{
    _tblPublic_Type_FacilitatorRepository.Delete(objtblPublic_Type_Facilitator);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblPublic_Type_FacilitatorRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblPublic_Type_FacilitatorRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblPublic_Type_FacilitatorRepository != null)
       {
           _tblPublic_Type_FacilitatorRepository.Dispose();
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
 ~tblPublic_Type_FacilitatorService()
 {
     Dispose();
 }
}
}
