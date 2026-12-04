using NLog;
using OpenTracing;
using OpenTracing.Util;

namespace Contoso.Collateral.Logging
{
    public static class TracingLogger
    {
        private static readonly Logger Log = LogManager.GetCurrentClassLogger();

        public static void Info(string message)
        {
            ISpan span = GlobalTracer.Instance.ActiveSpan;
            Log.Info("{Message} trace={TraceId}", message, span?.Context.TraceId);
        }
    }
}
