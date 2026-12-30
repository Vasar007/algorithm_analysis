using System;
using System.Diagnostics;
using System.Threading;
using System.Threading.Tasks;
using Acolyte.Assertions;

namespace AlgorithmAnalysis.Common.Processes
{
    public sealed class ProcessHolder : IDisposable
    {
        private readonly Process _process;
        private readonly Task<string>? _standardError;

        private bool _disposed;


        private ProcessHolder(
            Process process)
        {
            _process = process.ThrowIfNull(nameof(process));

            if (_process.StartInfo.RedirectStandardError)
            {
                _standardError = _process.StandardError.ReadToEndAsync();
            }
        }

        public static ProcessHolder Start(
            ProcessLaunchContext launchContext)
        {
            launchContext.ThrowIfNull(nameof(launchContext));

            return new ProcessHolder(StartProgram(launchContext));
        }

        #region IDisposable Implementation

        public void Dispose()
        {
            if (_disposed) return;

            // TODO: process should be killed if desktop application will be terminated.
            Kill();
            _process.Dispose();

            _disposed = true;
        }

        #endregion

        public void WaitForExit()
        {
            if (_process.HasExited) return;

            _process.WaitForExit();
        }

        public bool WaitForExit(TimeSpan delay)
        {
            if (_process.HasExited) return true;

            var miliseconds = (int)delay.TotalMilliseconds;
            return _process.WaitForExit(miliseconds);
        }

        public Task WaitForExitAsync()
        {
            if (_process.HasExited) return Task.CompletedTask;

            return _process.WaitForExitAsync();
        }

        public async Task<bool> WaitForExitAsync(TimeSpan delay)
        {
            if (_process.HasExited) return true;

            try
            {
                using var cts = new CancellationTokenSource(delay);
                await _process.WaitForExitAsync(cts.Token);
                return true;
            }
            catch (TaskCanceledException)
            {
                return _process.HasExited;
            }
        }

        public void Kill()
        {
            if (_process.HasExited) return;

            _process.Kill();
        }

        public void CheckExecutionStatus()
        {
            if (_standardError is null) return;

            WaitForExit();
            ThrowIfFailed(_standardError.GetAwaiter().GetResult());
        }

        public async Task CheckExecutionStatusAsync()
        {
            if (_standardError is null) return;

            await WaitForExitAsync();
            ThrowIfFailed(await _standardError);
        }

        private void ThrowIfFailed(string error)
        {
            if (_process.ExitCode != (int)ExitCode.EXIT_SUCCESS)
            {
                throw new ApplicationException($"Exception occurred in analysis module: {error}");
            }
        }

        private static Process StartProgram(ProcessLaunchContext launchContext)
        {
            ProcessStartInfo starterInfo = launchContext.CreateStartInfo();

            return Process.Start(starterInfo);
        }
    }
}
