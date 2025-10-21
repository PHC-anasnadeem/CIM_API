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
public class tblMobileTeamService : ItblMobileTeamService
{
private readonly ItblMobileTeamRepository _tblMobileTeamRepository;
private readonly IUnitofWork _unitOfWork;
public tblMobileTeamService(ItblMobileTeamRepository objtblMobileTeamRepository, IUnitofWork unitOfWork)
{
 _tblMobileTeamRepository = objtblMobileTeamRepository;
 _unitOfWork = unitOfWork;
}
#region ItblMobileTeamService Members
public IEnumerable<tblMobileTeam> GettblMobileTeams()
{
 return _tblMobileTeamRepository.GetAll();
}
public IQueryable<tblMobileTeam> GettblMobileTeams(Expression<Func<tblMobileTeam, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblMobileTeamRepository.GetMany(where);
}
public tblMobileTeam GettblMobileTeamById(int id)
{
 return _tblMobileTeamRepository.GetById(id);
}
public void InserttblMobileTeam(tblMobileTeam objtblMobileTeam)
{
_tblMobileTeamRepository.Add(objtblMobileTeam);
_unitOfWork.Commit();
}
public void InsertBulktblMobileTeam(IEnumerable<tblMobileTeam> objtblMobileTeam)
{
foreach (var item in objtblMobileTeam)
{
 _tblMobileTeamRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblMobileTeam(tblMobileTeam objtblMobileTeam)
{
   _tblMobileTeamRepository.Update(objtblMobileTeam);
   _unitOfWork.Commit();
 }
public void DeletetblMobileTeam(tblMobileTeam objtblMobileTeam)
{
    _tblMobileTeamRepository.Delete(objtblMobileTeam);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblMobileTeamRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblMobileTeamRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblMobileTeamRepository != null)
       {
           _tblMobileTeamRepository.Dispose();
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
 ~tblMobileTeamService()
 {
     Dispose();
 }
}
}
