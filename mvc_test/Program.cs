
using SqlSugar;
using FNMES.Utility.Core;
using FNMES.Utility.Files;
using System.Data;
using Microsoft.Data.SqlClient;
using OfficeOpenXml;
using System;
using FNMES.Entity.Param;
using FNMES.Utility.PLC;
using ServiceStack;
using System.Threading;
using System.Diagnostics;
using System.Threading;


SemaphoreSlim semaphore = new SemaphoreSlim(1, 1);
await test();
Console.WriteLine("done");
async Task test()
{
    Task task1 = Task.Run(() => CriticalSection("Task 1"));
    Task task2 = Task.Run(() => CriticalSection("Task 2"));
    await Task.Delay(1000);
    var s = Stopwatch.StartNew();
    await Task.WhenAll(task1, task2);
    Console.WriteLine("when all done:" + s.ElapsedMilliseconds);
}
async Task CriticalSection(string taskName)
{
    int i = semaphore.CurrentCount;
    await semaphore.WaitAsync();
    try
    {
        Console.WriteLine($"{taskName} 进入临界区.");
        await Task.Delay(2000);
        Console.WriteLine($"{taskName} 离开临界区.");
    }
    finally
    {
        semaphore.Release(); // 确保释放信号量  
    }
}