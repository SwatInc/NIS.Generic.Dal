
namespace NIS.Generic.Dal;

public interface IDataAccessService
{
  Task<GenericFourListModel<T, TU, TV, TW>> ExecuteAndLoadDataFourSetsAsync<T, TU, TV, TW, TX>(string storedProcedure, TX parameters);
  Task<GenericThreeListModel<T, TU, TV>> ExecuteAndLoadDataThreeSetsAsync<T, TU, TV, TW>(string storedProcedure, TW parameters);
  Task<int> ExecuteNonQueryAsync<T>(string storedProcedure, T parameters);
  Task<T?> ExecuteQueryWithParametersAsync<T, TU>(string query, TU parameters, string connectionName = "CD4Data");
  Task<List<T>> LoadDataAsync<T>(string storedProcedure);
  List<T> LoadDataSynchronously<T>(string storedProcedure);
  Task<List<T>> LoadDataWithParameterAsync<T, TU>(string storedProcedure, TU parameter);
  Task<List<T>> LoadDataWithQueryAndParametersAsync<T, TU>(string query, TU parameters, string connectionName = "CD4Data");
  Task<List<T>> LoadDataWithQueryAsync<T>(string query, string dataSource);
  Task<GenericTwoListModel> LoadStaticDataTwoSetsAsync<T, TU>(string storedProcedure);
  Task<GenericModelAndListModel> QueryMultiple_GetModelAndListWithParameterAsync<T, TU, TV>(string storedProcedure, TV parameters) where T : new();
  Task<dynamic> QueryMultiple_WithProvidedReturnTypes_NoParameters(string storedProcedure, TypesModel listTypes, dynamic simpleTypes);
  Task<T?> SelectInsertOrUpdateAsync<T, TU>(string storedProcedure, TU parameters);
}