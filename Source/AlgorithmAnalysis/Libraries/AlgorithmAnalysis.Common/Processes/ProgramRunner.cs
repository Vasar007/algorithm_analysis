using System;
using System.Threading.Tasks;
using Acolyte.Assertions;

namespace AlgorithmAnalysis.Common.Processes
{
    public sealed class ProgramRunner : IDisposable
    {
        private readonly ProcessHolder _processHolder;

        private bool _disposed;


        public ProgramRunner(
            ProcessHolder processHolder)
        {
            _processHolder = processHolder.ThrowIfNull(nameof(processHolder));
        }

        public static ProgramRunner RunProgram(
            ProcessLaunchContext launchContext)
        {
            var processHolder = ProcessHolder.Start(launchContext);

            return new ProgramRunner(processHolder);
        }

        public void Wait()
        {
            _processHolder.WaitForExit();
            _processHolder.CheckExecutionStatus();
        }

        public void Wait(TimeSpan delay)
        {
            if (_processHolder.WaitForExit(delay))
            {
                _processHolder.CheckExecutionStatus();
            }
        }

        public async Task WaitAsync()
        {
            await _processHolder.WaitForExitAsync();
            await _processHolder.CheckExecutionStatusAsync();
        }

        public async Task WaitAsync(TimeSpan delay)
        {
            if (await _processHolder.WaitForExitAsync(delay))
            {
                await _processHolder.CheckExecutionStatusAsync();
            }
        }

        #region IDisposable Implementation

        public void Dispose()
        {
            if (_disposed) return;

            _processHolder.Dispose();

            _disposed = true;
        }

        #endregion
    }
}
