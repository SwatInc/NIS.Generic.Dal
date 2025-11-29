using Microsoft.AspNetCore.Mvc;

namespace NIS.Generic.Dal.Controllers;

[ApiController]
[Route("api/[controller]")]
public class DataAccessController : ControllerBase
{
  private readonly IDataAccessService _dataAccessService;
  private readonly ILogger<DataAccessController> _logger;

  public DataAccessController(IDataAccessService dataAccessService, ILogger<DataAccessController> logger)
  {
    _dataAccessService = dataAccessService;
    _logger = logger;
  }

  /// <summary>
  /// Executes a stored procedure asynchronously without returning any result sets.
  /// </summary>
  [HttpPost("execute-non-query")]
  [ProducesResponseType(typeof(int), StatusCodes.Status200OK)]
  [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
  [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
  public async Task<IActionResult> ExecuteNonQueryAsync([FromBody] ExecuteNonQueryRequest request)
  {
    try
    {
      _logger.LogInformation("Executing non-query stored procedure: {StoredProcedure}", request.StoredProcedure);
      var result = await _dataAccessService.ExecuteNonQueryAsync(request.StoredProcedure, request.Parameters);
      _logger.LogInformation("Successfully executed non-query stored procedure: {StoredProcedure}, Rows affected: {RowsAffected}", request.StoredProcedure, result);
      return Ok(result);
    }
    catch (Exception ex)
    {
      _logger.LogError(ex, "Error executing non-query stored procedure: {StoredProcedure}", request.StoredProcedure);
      return Problem(
        detail: ex.Message,
        statusCode: StatusCodes.Status500InternalServerError,
        title: "Error executing non-query"
      );
    }
  }

  /// <summary>
  /// Loads data asynchronously from a stored procedure.
  /// </summary>
  [HttpPost("load-data")]
  [ProducesResponseType(typeof(List<object>), StatusCodes.Status200OK)]
  [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
  [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
  public async Task<IActionResult> LoadDataAsync([FromBody] LoadDataRequest request)
  {
    try
    {
      _logger.LogInformation("Loading data from stored procedure: {StoredProcedure}", request.StoredProcedure);
      var result = await _dataAccessService.LoadDataAsync<dynamic>(request.StoredProcedure);
      _logger.LogInformation("Successfully loaded {Count} records from stored procedure: {StoredProcedure}", result.Count, request.StoredProcedure);
      return Ok(result);
    }
    catch (Exception ex)
    {
      _logger.LogError(ex, "Error loading data from stored procedure: {StoredProcedure}", request.StoredProcedure);
      return Problem(
        detail: ex.Message,
        statusCode: StatusCodes.Status500InternalServerError,
        title: "Error loading data"
      );
    }
  }

  /// <summary>
  /// Loads data synchronously from a stored procedure.
  /// </summary>
  [HttpPost("load-data-sync")]
  [ProducesResponseType(typeof(List<object>), StatusCodes.Status200OK)]
  [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
  [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
  public IActionResult LoadDataSynchronously([FromBody] LoadDataRequest request)
  {
    try
    {
      _logger.LogInformation("Loading data synchronously from stored procedure: {StoredProcedure}", request.StoredProcedure);
      var result = _dataAccessService.LoadDataSynchronously<dynamic>(request.StoredProcedure);
      _logger.LogInformation("Successfully loaded {Count} records synchronously from stored procedure: {StoredProcedure}", result.Count, request.StoredProcedure);
      return Ok(result);
    }
    catch (Exception ex)
    {
      _logger.LogError(ex, "Error loading data synchronously from stored procedure: {StoredProcedure}", request.StoredProcedure);
      return Problem(
        detail: ex.Message,
        statusCode: StatusCodes.Status500InternalServerError,
        title: "Error loading data synchronously"
      );
    }
  }

  /// <summary>
  /// Loads data with query and data source.
  /// </summary>
  [HttpPost("load-data-with-query")]
  [ProducesResponseType(typeof(List<object>), StatusCodes.Status200OK)]
  [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
  [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
  public async Task<IActionResult> LoadDataWithQueryAsync([FromBody] LoadDataWithQueryRequest request)
  {
    try
    {
      _logger.LogInformation("Loading data with query from data source: {DataSource}", request.DataSource);
      var result = await _dataAccessService.LoadDataWithQueryAsync<dynamic>(request.Query, request.DataSource);
      _logger.LogInformation("Successfully loaded {Count} records with query from data source: {DataSource}", result.Count, request.DataSource);
      return Ok(result);
    }
    catch (Exception ex)
    {
      _logger.LogError(ex, "Error loading data with query from data source: {DataSource}", request.DataSource);
      return Problem(
        detail: ex.Message,
        statusCode: StatusCodes.Status500InternalServerError,
        title: "Error loading data with query"
      );
    }
  }

  /// <summary>
  /// Loads data with query and parameters.
  /// </summary>
  [HttpPost("load-data-with-query-parameters")]
  [ProducesResponseType(typeof(List<object>), StatusCodes.Status200OK)]
  [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
  [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
  public async Task<IActionResult> LoadDataWithQueryAndParametersAsync([FromBody] LoadDataWithQueryAndParametersRequest request)
  {
    try
    {
      _logger.LogInformation("Loading data with query and parameters from connection: {ConnectionName}", request.ConnectionName);
      var result = await _dataAccessService.LoadDataWithQueryAndParametersAsync<dynamic, Dictionary<string, object?>>(request.Query, request.Parameters, request.ConnectionName);
      _logger.LogInformation("Successfully loaded {Count} records with query and parameters from connection: {ConnectionName}", result.Count, request.ConnectionName);
      return Ok(result);
    }
    catch (Exception ex)
    {
      _logger.LogError(ex, "Error loading data with query and parameters from connection: {ConnectionName}", request.ConnectionName);
      return Problem(
        detail: ex.Message,
        statusCode: StatusCodes.Status500InternalServerError,
        title: "Error loading data with query and parameters"
      );
    }
  }

  /// <summary>
  /// Executes query with parameters.
  /// </summary>
  [HttpPost("execute-query-with-parameters")]
  [ProducesResponseType(typeof(object), StatusCodes.Status200OK)]
  [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
  [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
  public async Task<IActionResult> ExecuteQueryWithParametersAsync([FromBody] ExecuteQueryWithParametersRequest request)
  {
    try
    {
      _logger.LogInformation("Executing query with parameters from connection: {ConnectionName}", request.ConnectionName);
      var result = await _dataAccessService.ExecuteQueryWithParametersAsync<dynamic, Dictionary<string, object?>>(request.Query, request.Parameters, request.ConnectionName);
      _logger.LogInformation("Successfully executed query with parameters from connection: {ConnectionName}", request.ConnectionName);
      return Ok(result);
    }
    catch (Exception ex)
    {
      _logger.LogError(ex, "Error executing query with parameters from connection: {ConnectionName}", request.ConnectionName);
      return Problem(
        detail: ex.Message,
        statusCode: StatusCodes.Status500InternalServerError,
        title: "Error executing query with parameters"
      );
    }
  }

  /// <summary>
  /// Loads data with parameters.
  /// </summary>
  [HttpPost("load-data-with-parameter")]
  [ProducesResponseType(typeof(List<object>), StatusCodes.Status200OK)]
  [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
  [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
  public async Task<IActionResult> LoadDataWithParameterAsync([FromBody] LoadDataWithParameterRequest request)
  {
    try
    {
      _logger.LogInformation("Loading data with parameter from stored procedure: {StoredProcedure}", request.StoredProcedure);
      var result = await _dataAccessService.LoadDataWithParameterAsync<dynamic, Dictionary<string, object?>>(request.StoredProcedure, request.Parameter);
      _logger.LogInformation("Successfully loaded {Count} records with parameter from stored procedure: {StoredProcedure}", result.Count, request.StoredProcedure);
      return Ok(result);
    }
    catch (Exception ex)
    {
      _logger.LogError(ex, "Error loading data with parameter from stored procedure: {StoredProcedure}", request.StoredProcedure);
      return Problem(
        detail: ex.Message,
        statusCode: StatusCodes.Status500InternalServerError,
        title: "Error loading data with parameter"
      );
    }
  }

  /// <summary>
  /// Loads two data sets from a stored procedure.
  /// </summary>
  [HttpPost("load-two-sets")]
  [ProducesResponseType(typeof(GenericTwoListModel), StatusCodes.Status200OK)]
  [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
  [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
  public async Task<IActionResult> LoadStaticDataTwoSetsAsync([FromBody] LoadDataRequest request)
  {
    try
    {
      _logger.LogInformation("Loading two data sets from stored procedure: {StoredProcedure}", request.StoredProcedure);
      var result = await _dataAccessService.LoadStaticDataTwoSetsAsync<dynamic, dynamic>(request.StoredProcedure);
      _logger.LogInformation("Successfully loaded two data sets from stored procedure: {StoredProcedure}", request.StoredProcedure);
      return Ok(result);
    }
    catch (Exception ex)
    {
      _logger.LogError(ex, "Error loading two data sets from stored procedure: {StoredProcedure}", request.StoredProcedure);
      return Problem(
        detail: ex.Message,
        statusCode: StatusCodes.Status500InternalServerError,
        title: "Error loading two data sets"
      );
    }
  }

  /// <summary>
  /// Executes and loads three data sets.
  /// </summary>
  [HttpPost("load-three-sets")]
  [ProducesResponseType(typeof(GenericThreeListModel<object, object, object>), StatusCodes.Status200OK)]
  [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
  [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
  public async Task<IActionResult> ExecuteAndLoadDataThreeSetsAsync([FromBody] ExecuteAndLoadDataRequest request)
  {
    try
    {
      _logger.LogInformation("Loading three data sets from stored procedure: {StoredProcedure}", request.StoredProcedure);
      var result = await _dataAccessService.ExecuteAndLoadDataThreeSetsAsync<dynamic, dynamic, dynamic, Dictionary<string, object?>>(request.StoredProcedure, request.Parameters);
      _logger.LogInformation("Successfully loaded three data sets from stored procedure: {StoredProcedure}", request.StoredProcedure);
      return Ok(result);
    }
    catch (Exception ex)
    {
      _logger.LogError(ex, "Error loading three data sets from stored procedure: {StoredProcedure}", request.StoredProcedure);
      return Problem(
        detail: ex.Message,
        statusCode: StatusCodes.Status500InternalServerError,
        title: "Error loading three data sets"
      );
    }
  }

  /// <summary>
  /// Executes and loads four data sets.
  /// </summary>
  [HttpPost("load-four-sets")]
  [ProducesResponseType(typeof(GenericFourListModel<object, object, object, object>), StatusCodes.Status200OK)]
  [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
  [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
  public async Task<IActionResult> ExecuteAndLoadDataFourSetsAsync([FromBody] ExecuteAndLoadDataRequest request)
  {
    try
    {
      _logger.LogInformation("Loading four data sets from stored procedure: {StoredProcedure}", request.StoredProcedure);
      var result = await _dataAccessService.ExecuteAndLoadDataFourSetsAsync<dynamic, dynamic, dynamic, dynamic, Dictionary<string, object?>>(request.StoredProcedure, request.Parameters);
      _logger.LogInformation("Successfully loaded four data sets from stored procedure: {StoredProcedure}", request.StoredProcedure);
      return Ok(result);
    }
    catch (Exception ex)
    {
      _logger.LogError(ex, "Error loading four data sets from stored procedure: {StoredProcedure}", request.StoredProcedure);
      return Problem(
        detail: ex.Message,
        statusCode: StatusCodes.Status500InternalServerError,
        title: "Error loading four data sets"
      );
    }
  }

  /// <summary>
  /// Queries multiple result sets returning a model and list.
  /// </summary>
  [HttpPost("query-multiple-model-and-list")]
  [ProducesResponseType(typeof(GenericModelAndListModel), StatusCodes.Status200OK)]
  [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
  [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
  public async Task<IActionResult> QueryMultipleGetModelAndListWithParameterAsync([FromBody] ExecuteAndLoadDataRequest request)
  {
    try
    {
      _logger.LogInformation("Querying multiple result sets for model and list from stored procedure: {StoredProcedure}", request.StoredProcedure);
      var result = await _dataAccessService.QueryMultiple_GetModelAndListWithParameterAsync<dynamic, dynamic, Dictionary<string, object?>>(request.StoredProcedure, request.Parameters);
      _logger.LogInformation("Successfully queried multiple result sets from stored procedure: {StoredProcedure}", request.StoredProcedure);
      return Ok(result);
    }
    catch (Exception ex)
    {
      _logger.LogError(ex, "Error querying multiple result sets from stored procedure: {StoredProcedure}", request.StoredProcedure);
      return Problem(
        detail: ex.Message,
        statusCode: StatusCodes.Status500InternalServerError,
        title: "Error querying multiple result sets"
      );
    }
  }

  /// <summary>
  /// Queries multiple result sets with provided return types and no parameters.
  /// </summary>
  [HttpPost("query-multiple-with-types")]
  [ProducesResponseType(typeof(object), StatusCodes.Status200OK)]
  [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
  [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
  public async Task<IActionResult> QueryMultipleWithProvidedReturnTypesNoParameters([FromBody] QueryMultipleWithTypesRequest request)
  {
    try
    {
      _logger.LogInformation("Querying multiple result sets with provided types from stored procedure: {StoredProcedure}", request.StoredProcedure);
      var result = await _dataAccessService.QueryMultiple_WithProvidedReturnTypes_NoParameters(request.StoredProcedure, request.ListTypes, request.SimpleTypes);
      _logger.LogInformation("Successfully queried multiple result sets with types from stored procedure: {StoredProcedure}", request.StoredProcedure);
      return Ok(result);
    }
    catch (Exception ex)
    {
      _logger.LogError(ex, "Error querying multiple result sets with types from stored procedure: {StoredProcedure}", request.StoredProcedure);
      return Problem(
        detail: ex.Message,
        statusCode: StatusCodes.Status500InternalServerError,
        title: "Error querying multiple result sets with types"
      );
    }
  }

  /// <summary>
  /// Executes select, insert, or update operations.
  /// </summary>
  [HttpPost("select-insert-update")]
  [ProducesResponseType(typeof(object), StatusCodes.Status200OK)]
  [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
  [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
  public async Task<IActionResult> SelectInsertOrUpdateAsync([FromBody] ExecuteAndLoadDataRequest request)
  {
    try
    {
      _logger.LogInformation("Executing select/insert/update from stored procedure: {StoredProcedure}", request.StoredProcedure);
      var result = await _dataAccessService.SelectInsertOrUpdateAsync<dynamic, Dictionary<string, object?>>(request.StoredProcedure, request.Parameters);
      _logger.LogInformation("Successfully executed select/insert/update from stored procedure: {StoredProcedure}", request.StoredProcedure);
      return Ok(result);
    }
    catch (Exception ex)
    {
      _logger.LogError(ex, "Error executing select/insert/update from stored procedure: {StoredProcedure}", request.StoredProcedure);
      return Problem(
        detail: ex.Message,
        statusCode: StatusCodes.Status500InternalServerError,
        title: "Error executing select/insert/update"
      );
    }
  }
}

// Request models
public record ExecuteNonQueryRequest(string StoredProcedure, Dictionary<string, object?>? Parameters);
public record LoadDataRequest(string StoredProcedure);
public record LoadDataWithQueryRequest(string Query, string DataSource);
public record LoadDataWithQueryAndParametersRequest(string Query, Dictionary<string, object?>? Parameters, string ConnectionName = "CD4Data");
public record ExecuteQueryWithParametersRequest(string Query, Dictionary<string, object?>? Parameters, string ConnectionName = "CD4Data");
public record LoadDataWithParameterRequest(string StoredProcedure, Dictionary<string, object?>? Parameter);
public record ExecuteAndLoadDataRequest(string StoredProcedure, Dictionary<string, object?>? Parameters);
public record QueryMultipleWithTypesRequest(string StoredProcedure, TypesModel ListTypes, dynamic SimpleTypes);
