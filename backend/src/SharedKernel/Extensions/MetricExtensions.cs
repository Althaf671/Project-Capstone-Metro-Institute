

using System.Globalization;
using Handcraft.Api.SharedKernel.Enums;
using Handcraft.Api.SharedKernel.Helpers;
using Handcraft.Api.SharedKernel.Models.Views;

namespace Handcraft.Api.SharedKernel.Extensions;

public static class MetricExtension
{
    private static readonly CultureInfo Idn = CultureInfo.GetCultureInfo("id-ID");

    public static MetricTrend ToTrend(this MetricResponse metric) =>
        metric.TrendValue > 0 ? MetricTrend.Positive : MetricTrend.Nutral;

    public static string ToTrendText(this MetricResponse metric) =>
        metric.TrendValue.ToString("N0", Idn);

    public static string ToTrendRupiahText(this MetricResponse metric) =>
        NumberFormatter.RupiahCompact(metric.TrendValue);
}