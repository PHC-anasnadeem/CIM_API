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
public class tblStaffDetail_TransanctionService : ItblStaffDetail_TransanctionService
{
private readonly ItblStaffDetail_TransanctionRepository _tblStaffDetail_TransanctionRepository;
private readonly IUnitofWork _unitOfWork;
public tblStaffDetail_TransanctionService(ItblStaffDetail_TransanctionRepository objtblStaffDetail_TransanctionRepository, IUnitofWork unitOfWork)
{
 _tblStaffDetail_TransanctionRepository = objtblStaffDetail_TransanctionRepository;
 _unitOfWork = unitOfWork;
}
#region ItblStaffDetail_TransanctionService Members
public IEnumerable<tblStaffDetail_Transanction> GettblStaffDetail_Transanctions()
{
 return _tblStaffDetail_TransanctionRepository.GetAll();
}
public IQueryable<tblStaffDetail_Transanction> GettblStaffDetail_Transanctions(Expression<Func<tblStaffDetail_Transanction, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblStaffDetail_TransanctionRepository.GetMany(where);
}
public tblStaffDetail_Transanction GettblStaffDetail_TransanctionById(int id)
{
 return _tblStaffDetail_TransanctionRepository.GetById(id);
}
public void InserttblStaffDetail_Transanction(tblStaffDetail_Transanction objtblStaffDetail_Transanction)
{
_tblStaffDetail_TransanctionRepository.Add(objtblStaffDetail_Transanction);
_unitOfWork.Commit();
}
public void InsertBulktblStaffDetail_Transanction(IEnumerable<tblStaffDetail_Transanction> objtblStaffDetail_Transanction)
{
foreach (var item in objtblStaffDetail_Transanction)
{
 _tblStaffDetail_TransanctionRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblStaffDetail_Transanction(tblStaffDetail_Transanction objtblStaffDetail_Transanction)
{
   _tblStaffDetail_TransanctionRepository.Update(objtblStaffDetail_Transanction);
   _unitOfWork.Commit();
 }
public void DeletetblStaffDetail_Transanction(tblStaffDetail_Transanction objtblStaffDetail_Transanction)
{
    _tblStaffDetail_TransanctionRepository.Delete(objtblStaffDetail_Transanction);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblStaffDetail_TransanctionRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblStaffDetail_TransanctionRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblStaffDetail_TransanctionRepository != null)
       {
           _tblStaffDetail_TransanctionRepository.Dispose();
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
 ~tblStaffDetail_TransanctionService()
 {
     Dispose();
 }
}
}
