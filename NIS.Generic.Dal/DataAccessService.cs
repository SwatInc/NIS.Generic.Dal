using Dapper;
using Microsoft.Data.SqlClient;
using Newtonsoft.Json;
using System.Data;

namespace NIS.Generic.Dal;


public class DataAccessService : IDataAccessService
{
  internal readonly SqlDataAccessHelper Helper;

  public DataAccessService()
  {
    Helper = new SqlDataAccessHelper();
  }

  /// <summary>
  /// Executes a stored procedure asynchronously without returning any result sets.
  /// </summary>
  /// <typeparam name="T">The type of the parameters object.</typeparam>
  /// <param name="storedProcedure">The name of the stored procedure to execute.</param>
  /// <param name="parameters">The parameters to pass to the stored procedure.</param>
  /// <returns>Returns the number of affected rows.</returns>
  public async Task<int> ExecuteNonQueryAsync<T>(string storedProcedure, T parameters)
  {
    using IDbConnection connection = new SqlConnection(Helper.GetConnectionString());
    return await connection.ExecuteAsync(storedProcedure, parameters, commandType: CommandType.StoredProcedure);
  }

  public async Task<List<T>> LoadDataAsync<T>(string storedProcedure)
  {
    IEnumerable<T> results = new List<T>();
    using (IDbConnection connection = new SqlConnection(Helper.GetConnectionString()))
    {
      results = await connection.QueryAsync<T>(storedProcedure, CommandType.StoredProcedure);
    }

    return results.ToList();
  }

  public List<T> LoadDataSynchronously<T>(string storedProcedure)
  {
    IEnumerable<T> results = new List<T>();
    using (IDbConnection connection = new SqlConnection(Helper.GetConnectionString()))
    {
      results = connection.Query<T>(storedProcedure, CommandType.StoredProcedure);
    }

    return results.ToList();
  }

  /// <summary>
  /// Loads a list of data from database with specific type with provided query and datasource name
  /// </summary>
  /// <typeparam name="T">Return type</typeparam>
  /// <param name="query">SQL query</param>
  /// <param name="dataSource">data source</param>
  /// <returns></returns>
  public async Task<List<T>> LoadDataWithQueryAsync<T>(string query, string dataSource)
  {
    IEnumerable<T> results = new List<T>();
    using (IDbConnection connection = new SqlConnection(Helper.GetConnectionString(dataSource)))
    {
      results = await connection.QueryAsync<T>(query, CommandType.Text);
    }

    return results.ToList();
  }

  public async Task<List<T>> LoadDataWithQueryAndParametersAsync<T, TU>(string query, TU parameters, string connectionName = "CD4Data")
  {
    IEnumerable<T> results = new List<T>();
    using (IDbConnection connection = new SqlConnection(Helper.GetConnectionString(connectionName)))
    {
      results = await connection.QueryAsync<T>(query, parameters);
    }

    return results.ToList();
  }

  public async Task<T?> ExecuteQueryWithParametersAsync<T, TU>(string query, TU parameters, string connectionName = "CD4Data")
  {
    T? output;
    using (IDbConnection connection = new SqlConnection(Helper.GetConnectionString(connectionName)))
    {
      output = await connection.QueryFirstOrDefaultAsync<T>(query, parameters);
    }

    return output;
  }

#pragma warning disable CS1998 // Async method lacks 'await' operators and will run synchronously
  public async Task<List<T>> LoadDataWithParameterAsync<T, TU>
#pragma warning restore CS1998 // Async method lacks 'await' operators and will run synchronously
      (string storedProcedure, TU parameter)
  {
    using (IDbConnection connection = new SqlConnection(Helper.GetConnectionString()))
    {
      return connection.QueryAsync<T>
          (storedProcedure, parameter, commandType: CommandType.StoredProcedure).Result.ToList();
    }
  }

  /// <summary>
  /// NOTE: T should be the first type of data set returned by the query / procedure
  /// NOTE: U should be the second type of data set returned by the query / procedure
  /// MEANS that the generic classes should be passed in the order that is expected to be returned by the query.
  /// </summary>
  /// <typeparam name="T"></typeparam>
  /// <typeparam name="U"></typeparam>
  /// <param name="storedProcedure"></param>
  /// <returns>returns a class with List<T> AND List<U> as public properties</returns>
  public async Task<GenericTwoListModel> LoadStaticDataTwoSetsAsync<T, TU>
      (string storedProcedure)
  {
    var genericTwoList = new GenericTwoListModel();
    var returnData = genericTwoList.GetLists<T, TU>();

    List<T>? listT = null;
    List<TU>? listU = null;

    using (IDbConnection connection = new SqlConnection(Helper.GetConnectionString()))
    {
      using (var lists = await connection.QueryMultipleAsync(storedProcedure, CommandType.StoredProcedure))
      {
        listT = lists.Read<T>().ToList();
        listU = lists.Read<TU>().ToList();
      }
    }

    returnData.T1 = listT;
    returnData.U1 = listU;
    return returnData;
  }

  public async Task<GenericThreeListModel<T, TU, TV>> ExecuteAndLoadDataThreeSetsAsync<T, TU, TV, TW>(string storedProcedure, TW parameters)
  {
    var returnData = new GenericThreeListModel<T, TU, TV>();

    using (IDbConnection connection = new SqlConnection(Helper.GetConnectionString()))
    {
      using (var lists = await connection.QueryMultipleAsync(storedProcedure, parameters, commandType: CommandType.StoredProcedure))
      {
        returnData.DataSetA = lists.Read<T>().ToList();
        returnData.DataSetB = lists.Read<TU>().ToList();
        returnData.DataSetC = lists.Read<TV>().ToList();
      }
    }

    return returnData;
  }

  public async Task<GenericFourListModel<T, TU, TV, TW>> ExecuteAndLoadDataFourSetsAsync<T, TU, TV, TW, TX>(string storedProcedure, TX parameters)
  {
    var returnData = new GenericFourListModel<T, TU, TV, TW>();

    using (IDbConnection connection = new SqlConnection(Helper.GetConnectionString()))
    {
      using (var lists = await connection.QueryMultipleAsync(storedProcedure, parameters, commandType: CommandType.StoredProcedure))
      {
        returnData.DataSetA = lists.Read<T>().ToList();
        returnData.DataSetB = lists.Read<TU>().ToList();
        returnData.DataSetC = lists.Read<TV>().ToList();
        returnData.DataSetD = lists.Read<TW>().ToList();
      }
    }

    return returnData;
  }

  /// <summary>
  /// Executes query and get multiple objects with model, list , stored procedure and paramters
  /// </summary>
  /// <typeparam name="T">The type of model instance to be returned</typeparam>
  /// <typeparam name="U">The type of list instance to be returned</typeparam>
  /// <typeparam name="V">parameter type</typeparam>
  /// <param name="storedProcedure">The stored procedure name</param>
  /// <param name="parameters">instance of parameters</param>
  /// <returns></returns>
  public async Task<GenericModelAndListModel> QueryMultiple_GetModelAndListWithParameterAsync<T, TU, TV>
      (string storedProcedure, TV parameters) where T : new()
  {
    var genericModelAndListList = new GenericModelAndListModel();
    var returnData = genericModelAndListList.GetNewModel<T, TU>();

    var instanceT = default(T);
    List<TU>? listU = null;

    using (IDbConnection connection = new SqlConnection(Helper.GetConnectionString()))
    {
      using (var lists = await connection.QueryMultipleAsync(storedProcedure, parameters, commandType: CommandType.StoredProcedure))
      {
        instanceT = lists.Read<T>().FirstOrDefault();
        listU = lists.Read<TU>().ToList();
      }
    }

    returnData.T1 = instanceT;
    returnData.U1 = listU;
    return returnData;
  }

  public async Task<dynamic> QueryMultiple_WithProvidedReturnTypes_NoParameters(string storedProcedure, TypesModel listTypes, dynamic simpleTypes)
  {
    var dynamicResults = new List<dynamic>();

    foreach (var item in listTypes.GenericModelsList)
    {
      if (item is not null)
      {
        var instance = Activator.CreateInstance(item);
        if (instance is not null)
        {
          dynamicResults.Add(instance);
        }
      }
    }

    using (IDbConnection connection = new SqlConnection(Helper.GetConnectionString()))
    {
      using (var lists = await connection.QueryMultipleAsync(storedProcedure, commandType: CommandType.StoredProcedure))
      {
        var counter = 0;
        foreach (var item in simpleTypes)
        {
          var t = item.GetType();
          dynamicResults[counter] = lists.Read(t);
          counter += 1;
        }
      }
    }

    return dynamicResults;

  }

  public async Task<T?> SelectInsertOrUpdateAsync<T, TU>(string storedProcedure, TU parameters)
  {
    using (IDbConnection connection = new SqlConnection(Helper.GetConnectionString()))
    {
      var s = await connection.QueryFirstOrDefaultAsync<T>
          (storedProcedure, parameters, commandType: CommandType.StoredProcedure);
      return s;
    }

  }

}

public class SqlDataAccessHelper
{
  public string GetConnectionString(string name = "CD4Data")
  {
    return ReadConnectionString(name);
  }

  private string ReadConnectionString(string name)
  {
    var configJson = Environment.GetEnvironmentVariable("CD4_CONFIG", EnvironmentVariableTarget.Machine);

    if(string.IsNullOrWhiteSpace(configJson)) { throw new Exception(""); }
    var config = JsonConvert.DeserializeObject<Config>(configJson) ?? throw new Exception("Cannot read config");

    var configData = config.ConnectionName.Where(x => x.Name == name).FirstOrDefault();
    return configData is null ? throw new Exception($"Cannot find the specified connection [{name}]") : configData.ConnectionString;
  }
}

public class Config
{
  [JsonProperty("ConnectionName")]
  public List<ConnectionName> ConnectionName { get; set; } = [];
}

public class ConnectionName
{
  [JsonProperty("Name")]
  public required string Name { get; set; }

  [JsonProperty("ConnectionString")]
  public required string ConnectionString { get; set; }

  [JsonProperty("Provider")]
  public required string Provider { get; set; }
}

public class GenericModelAndListModel
{
  public GenericModelAndListModel GetNewModel<T, TU>() where T : new()
  {
    T1 = new T();
    U1 = new List<TU>();

    return this;
  }

  public dynamic? T1 { get; set; }
  public dynamic? U1 { get; set; }
}


/// <summary>
/// Represents a model containing three distinct sets of data. Used with to map data from a stored procedure returning three data sets
/// </summary>
/// <typeparam name="T">Type of the first data set.</typeparam>
/// <typeparam name="TU">Type of the second data set.</typeparam>
/// <typeparam name="TV">Type of the third data set.</typeparam>
public class GenericThreeListModel<T, TU, TV>
{
  public GenericThreeListModel()
  {
    DataSetA = [];
    DataSetB = [];
    DataSetC = [];
  }
  public List<T> DataSetA { get; set; }
  public List<TU> DataSetB { get; set; }
  public List<TV> DataSetC { get; set; }
}

public class GenericFourListModel<T, TU, TV, TW>
{
  public GenericFourListModel()
  {
    DataSetA = [];
    DataSetB = [];
    DataSetC = [];
    DataSetD = [];
  }
  public List<T> DataSetA { get; set; }
  public List<TU> DataSetB { get; set; }
  public List<TV> DataSetC { get; set; }
  public List<TW> DataSetD { get; set; }
}


public class GenericTwoListModel
{
  public GenericTwoListModel GetLists<T, TU>()
  {
    T1 = new List<T>();
    U1 = new List<TU>();

    return this;
  }

  public dynamic? T1 { get; set; }
  public dynamic? U1 { get; set; }
}

public class TypesModel
{
  public TypesModel()
  {
    GenericModelsList = [];
  }
  public List<Type> GenericModelsList { get; set; }
}
