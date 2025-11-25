using System;

[assembly: WebActivatorEx.PreApplicationStartMethod(
    typeof(KCC.Update_Promo_End_Date.Portal.App_Start.StartEventLogEngine), "PreStart")]

namespace KCC.Update_Promo_End_Date.Portal.App_Start
{
    public static class StartEventLogEngine
    {
        public static void PreStart()
        {
            //AppDomain.CurrentDomain.FirstChanceException += (s, eventArgs) =>
            //{
            //    MIS.Core.EventLogEngine.Event.Log(s, eventArgs, System.Diagnostics.EventLogEntryType.Error);
            //};

            //AppDomain.CurrentDomain.UnhandledException += (s, eventArgs) =>
            //{
            //    MIS.Core.EventLogEngine.Event.Log(s, eventArgs, System.Diagnostics.EventLogEntryType.Error);
            //};
        }
    }
}