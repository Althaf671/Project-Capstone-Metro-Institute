

using System.Reflection;

namespace Handcraft.Api.Infrastructures.Identity;

internal static class AppPermissions
{
    public const string ClaimType = "permission";

    public static class Dashboard
    {
        public const string Read = "dashboard.read";
        public const string Export = "dashboard.export";
    }

    public static class Billing
    {
        public const string ReadOverview = "billing.read_overview";
        public const string ReadDetail = "billing.read_detail";
        public const string Export = "billing.export";
    }

    public static class Setting
    {
        public const string ReadAllProfile = "setting.read_all_profile";
        public const string EditAllProfile = "setting.edit_all_profile";
        public const string ReadMyProfile = "setting.read_my_profile";
        public const string EditMyProfile = "setting.edit_my_profile";

        public const string ReadMyLoginAndSecurity = "setting.read_my_login_and_security";
        public const string EditMyLoginAndSecurity = "setting.edit_my_login_and_security";

        public const string EditGlobalNotification = "setting.edit_global_notification";

        public const string ReadLogActivity = "setting.read_log_activity";
        public const string ExportLogActivity = "setting.export_log_activity";
    }

    public static class PreOrders
    {
        public const string ReadOverview = "pre_orders.read_overview";
        public const string ReadDetail = "pre_orders.read_detail";
        public const string Create = "pre_orders.create";
        public const string Edit = "pre_orders.edit";
        public const string Export = "pre_orders.export";
        public const string Delete = "pre_orders.delete";
    }

    public static class Ticketing
    {
        public const string ReadOverview = "ticketing.read_overview";
        public const string ReadDetail = "ticketing.read_detail";
        public const string Create = "ticketing.create";
        public const string Edit = "ticketing.edit";
        public const string Export = "ticketing.export";
        public const string Delete = "ticketing.delete";
    }

    public static IReadOnlySet<string> All { get; } = typeof(AppPermissions)
        .GetNestedTypes(BindingFlags.Public)
        .SelectMany(t => t.GetFields(BindingFlags.Public | BindingFlags.Static))
        .Where(f => f.IsLiteral && f.FieldType == typeof(string))
        .Select(f => (string)f.GetRawConstantValue()!)
        .ToHashSet();
}