namespace Importer.Models;

public record MetricsEntry(
    long Rps,
    double? AvgLatencyMs,
    double? P50LatencyMs,
    double? P99LatencyMs,
    double? P999LatencyMs,
    double? CpuPct,
    double? CpuPerReqUs,
    long? MemoryBytes,
    int Connections,
    int Threads,
    double? DurationMs,
    int Pipeline,
    double? BandwidthBytesPerSec,
    double? InputBwBytesPerSec,
    int Reconnects,
    int Status2xx,
    int Status3xx,
    int Status4xx,
    int Status5xx,
    // Fixed-rate profiles only (8gbit, latency, connections); null elsewhere.
    double? TargetRate,
    double? RateRatio,
    long? ConnectionsOpen,
    long? WindowConnectErrors,
    // CON-1M and CON-1M-TLS: how many connections the ramp held (its last step that passed).
    long? ConnectionsReached,
    // uneven-con only: the first window, with every connection busy. The row's own rps, CPU
    // and latency are the second window's, once the connections of all but two of the
    // server's CPUs went quiet; skew_ratio is the second rps over the first.
    long? EvenRps,
    double? EvenCpuPct,
    double? EvenCpuPerReqUs,
    double? EvenP99LatencyMs,
    double? SkewRatio
);
