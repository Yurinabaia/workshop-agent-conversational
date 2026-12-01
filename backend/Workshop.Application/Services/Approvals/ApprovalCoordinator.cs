using System.Collections.Concurrent;

namespace Workshop.Application.Services.Approvals
{
  public sealed record ApprovalDecision(string Decisao, string? Motivo);

  /// <summary>
  /// Human in the loop: segura a execução da ferramenta "solicitarAprovacao" até uma pessoa decidir
  /// (Aprovar/Reprovar no painel do Angular) ou o tempo esgotar. A chave é o id da chamada da ferramenta
  /// (o mesmo toolCallId que o AG-UI envia ao navegador). Como o aguardo e a decisão podem chegar em
  /// qualquer ordem, os dois lados usam o mesmo TaskCompletionSource (GetOrAdd).
  /// Estado em memória: serve para a demonstração; em produção use fila/banco (ver slides sobre long-running).
  /// </summary>
  public static class ApprovalCoordinator
  {
    public static TimeSpan Timeout { get; set; } = TimeSpan.FromMinutes(2);
    private const int MaxPending = 1000;

    private static readonly ConcurrentDictionary<string, TaskCompletionSource<ApprovalDecision>> Pending = new();

    public static async Task<ApprovalDecision> WaitAsync(string key, CancellationToken cancellationToken)
    {
      var tcs = Get(key);
      try
      {
        using var cts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        cts.CancelAfter(Timeout);
        using var reg = cts.Token.Register(() =>
        {
          if (cancellationToken.IsCancellationRequested) tcs.TrySetCanceled(cancellationToken);
          else tcs.TrySetResult(new ApprovalDecision("expirado", "Ninguém respondeu a tempo."));
        });
        return await tcs.Task;
      }
      finally
      {
        // Mantém a entrada (já concluída) por alguns minutos: uma segunda decisão para a mesma
        // chamada continua sendo recusada (409) em vez de criar uma pendência nova.
        _ = Task.Delay(TimeSpan.FromMinutes(5), CancellationToken.None).ContinueWith(t => Pending.TryRemove(key, out var removed));
      }
    }

    /// <summary>Registra a decisão. Retorna false se já havia sido decidida ou se há pendências demais.</summary>
    public static bool Decide(string key, bool aprovado, string? motivo)
    {
      if (!Pending.ContainsKey(key) && Pending.Count >= MaxPending) return false;
      return Get(key).TrySetResult(new ApprovalDecision(aprovado ? "aprovado" : "reprovado", string.IsNullOrWhiteSpace(motivo) ? null : motivo.Trim()));
    }

    private static TaskCompletionSource<ApprovalDecision> Get(string key) =>
      Pending.GetOrAdd(key, _ => new TaskCompletionSource<ApprovalDecision>(TaskCreationOptions.RunContinuationsAsynchronously));
  }
}
