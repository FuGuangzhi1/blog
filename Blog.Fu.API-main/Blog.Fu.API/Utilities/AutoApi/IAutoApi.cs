namespace Blog.Fu.API.Utilities.AutoApi;
/// <summary>
/// Dynamic interface marking
/// </summary>
public interface IAutoApi
{
    /// <summary>
    /// Add a success message
    /// </summary>
    protected const string ADD_SUCCESS_TIP = "添加成功";
    /// <summary>
    /// The English version of the success message is added
    /// </summary>
    protected const string ADD_SUCCESS_TIP_ENGLISH = "Successfully added";
    /// <summary>
    /// Delete a success message
    /// </summary>
    protected const string DELETE_SUCCESS_TIP = "删除成功";
    /// <summary>
    /// The English version of the success message is deleted
    /// </summary>
    protected const string DELETE_SUCCESS_TIP_ENGLISH = "Successfully delete";
    /// <summary>
    /// Delete a failed message
    /// </summary>
    protected const string DELETE_FAILED_TIP = "已删除";
    /// <summary>
    /// The English version of the failed message is deleted
    /// </summary>
    protected const string DELETE_FAILED_TIP_ENGLISH = "Data deleted";
    /// <summary>
    /// Update a success message
    /// </summary>
    protected const string UPDATE_SUCCESS_TIP = "修改成功";
    /// <summary>
    /// The English version of the success message is updated
    /// </summary>
    protected const string UPDATE_SUCCESS_TIP_ENGLISH = "Modify successfully";
    /// <summary>
    /// Update a Failed message
    /// </summary>
    protected const string UPDATE_FAILED_TIP = "修改失败，数据不存在，亲刷新试试";
    /// <summary>
    /// The English version of the Failed message is updated
    /// </summary>
    protected const string UPDATE_FAILED_TIP_ENGLISH = "Modify failed, data does not exist, pro refresh try";
    /// <summary>
    /// Query a success message
    /// </summary>
    protected const string SELECT_SUCCESS_TIP = "数据获取成功";
    /// <summary>
    /// The English version of the success message is query
    /// </summary>
    protected const string SELECT_SUCCESS_TIP_ENGLISH = "Data is obtained successfully";
    /// <summary>
    /// The result of adding the request succeeded
    /// </summary>
    /// <param name="id">Primary key</param>
    /// <returns><see cref="AJAXResult"/></returns>
    protected static IActionResult AddSuccessTip(Guid id)
    {
        return Success(message: ADD_SUCCESS_TIP, data: new { id });
    }

    /// <summary>
    /// Succeeded in adding requests in batches
    /// </summary>
    /// <param name="ids">Primary key list</param>
    /// <returns><see cref="AJAXResult"/></returns>
    protected static IActionResult AddSuccessTip(IEnumerable<Guid> ids)
    {
        return Success(message: ADD_SUCCESS_TIP, data: new { ids });
    }

    /// <summary>
    /// Deleting the request succeeded
    /// </summary>
    /// <param name="id">Primary key</param>
    /// <returns><see cref="AJAXResult"/></returns>
    protected static IActionResult DeleteSuccessTip(Guid id)
    {
        return Success(message: DELETE_SUCCESS_TIP, data: new { id });
    }

    /// <summary>
    /// Deleting requests in batches succeeded. Procedure
    /// </summary>
    /// <param name="ids">Primary key</param>
    /// <returns><see cref="AJAXResult"/></returns>
    protected static IActionResult DeleteSuccessTip(IEnumerable<Guid> ids)
    {
        return Success(message: DELETE_SUCCESS_TIP, data: new { ids });
    }

    /// <summary>
    /// Deleting requests in batches succeeded. Procedure
    /// </summary>
    /// <param name="ids">Primary key list</param>
    /// <returns><see cref="AJAXResult"/></returns>
    protected static IActionResult DeleteSuccessTip(IEnumerable<Guid?> ids)
    {
        return Success(message: DELETE_SUCCESS_TIP, data: new { ids });
    }

    /// <summary>
    /// Failed to delete the request. process
    /// </summary>
    /// <param name="id">Primary key</param>
    /// <returns><see cref="AJAXResult"/></returns>
    protected static IActionResult DeleteFailedTip(Guid id)
    {
        return Warning(message: DELETE_FAILED_TIP, data: new { id });
    }

    /// <summary>
    /// Failed to delete requests in batches. Procedure process
    /// </summary>
    /// <param name="ids">Primary key</param>
    /// <returns><see cref="AJAXResult"/></returns>
    protected static IActionResult DeleteFailedTip(IEnumerable<Guid> ids)
    {
        return Warning(message: DELETE_FAILED_TIP, data: new { ids });
    }

    /// <summary>
    /// Modifying the request succeeded.
    /// </summary>
    /// <param name="id">Primary key</param>
    /// <returns><see cref="AJAXResult"/></returns>
    protected static IActionResult EditSuccessTip(Guid? id)
    {
        return Success(message: UPDATE_SUCCESS_TIP, data: new { id });
    }

    /// <summary>
    /// Modifying requests in batches succeeded. Procedure
    /// </summary>
    /// <param name="ids">Primary key list</param>
    /// <returns><see cref="AJAXResult"/></returns>
    protected static IActionResult EditSuccessTip(IEnumerable<Guid> ids)
    {
        return Success(message: UPDATE_SUCCESS_TIP, data: new { ids });
    }

    /// <summary>
    /// Modifying the request failed.
    /// </summary>
    /// <param name="id">Primary key</param>
    /// <returns><see cref="AJAXResult"/></returns>
    protected static IActionResult EditFailedTip(Guid id)
    {
        return Success(message: UPDATE_FAILED_TIP, data: new { id });
    }

    /// <summary>
    /// Modifying requests in batches failed. Procedure
    /// </summary>
    /// <param name="ids">Primary key list</param>
    /// <returns><see cref="AJAXResult"/></returns>
    protected static IActionResult EditFailedTip(IEnumerable<Guid> ids)
    {
        return Success(message: UPDATE_FAILED_TIP, data: new { ids });
    }

    /// <summary>
    /// Data was obtained successfully
    /// </summary>
    /// <returns><see cref="AJAXResult"/></returns>
    protected static IActionResult QuerySuccessTip(dynamic? data, long count)
    {
        return Success(data: data, total: count, message: SELECT_SUCCESS_TIP);
    }
}

