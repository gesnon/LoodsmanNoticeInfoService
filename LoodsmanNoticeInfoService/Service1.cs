using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Linq;
using System.ServiceProcess;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace LoodsmanNoticeInfoService
{
    public partial class Service1 : ServiceBase
    {        

        private CancellationTokenSource _cts;
        private Task _workerTask;
        private readonly TimeSpan _interval = TimeSpan.FromSeconds(2);
        //FileService _fileService = new FileService();

        public Service1()
        {
            InitializeComponent();
        }

        protected override void OnStart(string[] args)
        {
            _cts = new CancellationTokenSource();            
            _workerTask = Task.Run(() => RunPeriodicAsync(_cts.Token));
        }
        private async Task RunPeriodicAsync(CancellationToken token)
        {
            while (!token.IsCancellationRequested)
            {
                try
                {
                    // Ваша основная логика службы
                    await DoWorkAsync(token);

                    // Ожидание следующего тика (аналог WaitForNextTickAsync)
                    await Task.Delay(_interval, token);
                }
                catch (OperationCanceledException)
                {
                    // Нормальное завершение при остановке службы
                    break;
                }
                catch (Exception ex)
                {
                    // Обязательно логируем ошибки, чтобы цикл не упал
                    // LogError(ex);

                    // Небольшая пауза перед повтором при сбое
                    await Task.Delay(TimeSpan.FromSeconds(1), token);
                }
            }
        }
        private async Task DoWorkAsync(CancellationToken token)
        {
            // Имитация полезной работы
            //await Task.Delay(1000, token);

            List<string> allFiles = new List<string>();
            //await _fileService.GetAllFiles(allFiles);

            if (allFiles.Count != 0)
            {
                //Test
            }
        }
        protected override void OnStop()
        { // Сигнализируем задаче о необходимости остановиться
            _cts?.Cancel();

            try
            {
                // Даем службе до 5 секунд на корректное завершение текущей итерации
                _workerTask?.Wait(TimeSpan.FromSeconds(1));
            }
            catch (AggregateException)
            {
                // Игнорируем исключения отмены задачи
            }
            finally
            {
                _cts?.Dispose();
            }
        }
    }
}
