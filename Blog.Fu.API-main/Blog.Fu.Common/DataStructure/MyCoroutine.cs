using Blog.Fu.Common.Helper.Excel.Extensions;

namespace Blog.Fu.Common.DataStructure;
/// <summary>
/// 协程容器接口
/// </summary>
public interface ICoroutineContainer
{
    /// <summary>
    /// 注册协程单元
    /// </summary>
    /// <param name="unit">协程单元</param>
    void Register(Func<IEnumerator<Task>> func);
    /// <summary>
    /// 注册协程单元
    /// </summary>
    /// <param name="unit">协程单元</param>
    void Register(params Func<IEnumerator<Task>>[] funcs);
    /// <summary>
    /// 执行
    /// </summary>
    void Run();
}

/// <summary>
/// 协程容器的基本实现
/// </summary>
/// <remarks>
/// 构造函数
/// </remarks>
/// <param name="errorHandle">错误处理</param>
public class CoroutineContainerBase(Action<Func<IEnumerator<Task>>, Exception> errorHandle) : ICoroutineContainer
{
    /// <summary>
    /// 存储协程单元的列表
    /// </summary>
    private readonly List<UnitItem> _units = new();
    /// <summary>
    /// 存储新注册的协程单元，与协程单元列表分开，实现注册与执行互不影响
    /// </summary>
    private readonly List<UnitItem> _addUnits = new();
    /// <summary>
    /// 错误处理
    /// </summary>
    private readonly Action<Func<IEnumerator<Task>>, Exception> _errorHandle = errorHandle;

    public void Register(Func<IEnumerator<Task>> func)
    {
        lock (_addUnits)
        {
            _addUnits.Add(new UnitItem() { Unit = func, UnitResult = null });
        }

    }

    public void Register(params Func<IEnumerator<Task>>[] funcs)
    {
        lock (_addUnits)
        {
            funcs.ForEach(func => _addUnits.Add(new UnitItem() { Unit = func, UnitResult = null }));

        }

    }
    public void Run()
    {
        //开启一个单独任务执行
        _ = Task.Run(() =>
        {
            //循环处理协程单元
            while (true)
            {
                //将新注册的协程单元加入到列表中
                lock (_addUnits)
                {
                    foreach (UnitItem addItem in _addUnits)
                    {
                        _units.Add(addItem);
                    }
                    _addUnits.Clear();
                }

                //依次处理协程单元
                foreach (UnitItem item in _units)
                {
                    if (item.UnitResult == null)
                    {
                        IEnumerator<Task> result = item.Unit();

                        //运行到下一个断点
                        try
                        {
                            _ = result.MoveNext();
                        }
                        catch (Exception ex)
                        {
                            _errorHandle(item.Unit, ex);

                            _ = _units.Remove(item);

                            break;
                        }

                        item.UnitResult = result;
                    }
                    else
                    {
                        //检查等待是否已经完成，如果已经完成则继续运行
                        if (item.UnitResult.Current.IsCanceled || item.UnitResult.Current.IsCompleted || item.UnitResult.Current.IsFaulted)
                        {
                            bool nextResult = true;
                            try
                            {
                                nextResult = item.UnitResult.MoveNext();
                            }
                            catch (Exception ex)
                            {
                                _errorHandle(item.Unit, ex);
                                _ = _units.Remove(item);

                                break;
                            }
                            if (!nextResult)
                            {
                                _ = _units.Remove(item);

                                break;
                            }
                        }
                    }
                }

            }
        });

    }


    /// <summary>
    /// 协程单元存储格式
    /// </summary>
    private class UnitItem
    {
        /// <summary>
        /// 协程单元
        /// </summary>
        public required Func<IEnumerator<Task>> Unit { get; set; } = default!;
        /// <summary>
        /// 协程单元使用的迭代器
        /// </summary>
        public required IEnumerator<Task>? UnitResult { get; set; } = default!;
    }
}


