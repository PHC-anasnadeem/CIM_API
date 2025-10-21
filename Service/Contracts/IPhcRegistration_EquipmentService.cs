using System;
using System.Collections.Generic;
using DataAccess.BLL;
using System.Collections;
using Microsoft.Data.SqlClient;
using System.Data;
using System.Linq.Expressions;
using System.Linq;
namespace Service.Contracts
{
public interface IPhcRegistration_EquipmentService : IDisposable
{
 IEnumerable<PhcRegistration_Equipment> GetPhcRegistration_Equipments();
IQueryable<PhcRegistration_Equipment> GetPhcRegistration_Equipments(Expression<Func<PhcRegistration_Equipment, bool>> where);
PhcRegistration_Equipment GetPhcRegistration_EquipmentById(int id);
void InsertPhcRegistration_Equipment(PhcRegistration_Equipment objPhcRegistration_Equipment);
void InsertBulkPhcRegistration_Equipment(IEnumerable<PhcRegistration_Equipment> objPhcRegistration_Equipment);
void UpdatePhcRegistration_Equipment(PhcRegistration_Equipment objPhcRegistration_Equipment);
void DeletePhcRegistration_Equipment(PhcRegistration_Equipment objPhcRegistration_Equipment);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
